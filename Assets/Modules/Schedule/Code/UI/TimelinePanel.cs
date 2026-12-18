using System;
using System.Collections.Generic;
using BeauPools;
using BeauUtil;
using BeauUtil.Debugger;
using BeauUtil.UI;
using FieldDay;
using FieldDay.Scenes;
using FieldDay.UI;
using FieldDay.UI.Widgets;
using ScriptableBake;
using TMPro;
using UnityEngine;

namespace Airborne.Schedule {
    public sealed class TimelinePanel : SharedPanel, IBaked, IScenePreload, ISceneLateInitialize {
        public TimelineFill TimelineFill;
        [HideInInspector] public TimelineChunk[] TimelineChunks;
        public TMP_Text LoopCountLabel;

        [Space]
        public GameObject TimeControlButtonGroup;
        public GameObject EndOfLoopButtonGroup;

        [Space]
        public GuiButton PauseButton;
        public GuiButton PlayButton;
        
        [Space]
        public GuiButton FastForwardButton; // only ref'ed for visual updates
        public Color32 FastForwardOffColor;
        public Color32 FastForwardOnColor;
        
        [Space]
        public GameObject ScrubbingUI;
        public GuiButton ScrubHandle;
        [NonSerialized] public bool ScrubGrabbed = false;

        [Space]
        public GuiButton RewindButton;
        public GuiButton CaseFilesButton;
        
        [NonSerialized] public int HourCount;

        [NonSerialized] public int LastKnownHour = -1;
        [NonSerialized] public float LastKnownMinute = -1F;
        [NonSerialized] public int LastKnownLoopCount = -1;
        
#if UNITY_EDITOR
        int IBaked.Order { get { return -1001; } }

        bool IBaked.Bake(BakeFlags flags, BakeContext context) {
            TimelineChunks = GetComponentsInChildren<TimelineChunk>(true);
            
            return true;
        }
        
#endif // UNITY_EDITOR
        
        public IEnumerator<WorkSlicer.Result?> Preload() {
            PauseButton.OnClick.AddListener(PauseTimeListener);
            PlayButton.OnClick.AddListener(PlayTimeListener);
            
            ScrubHandle.OnPress.AddListener(OnScrubHandleDown);
            ScrubHandle.OnRelease.AddListener(OnScrubHandleUp);

            CaseFilesButton.OnClick.AddListener(OnCaseFilesButton);
            RewindButton.OnClick.AddListener(OnRewindButton);
            return null;
        }
        
        public void LateInitialize() {
            Find.State(out TimeScheduler time);
            HourCount = time.HourCount;

            Assert.True(HourCount == TimelineChunks.Length);

            using (PooledStringBuilder psb = PooledStringBuilder.Create()) {
                for (int i = 0; i < time.HourCount; i++) {
                    psb.Builder.Clear();
                    TimeUtility.FormatTime12(psb, TimeUtility.GetClockHour(time, i), TimeFormatFlags.IncludeMinutes);
                    TimelineChunks[i].Text.SetText(psb);
                }
            }
        }

        private void PauseTimeListener() {
            TimelineUtility.PauseTime(this);
        }

        private void PlayTimeListener() {
            TimelineUtility.PlayTime(this);
        }
        
        private void OnScrubHandleDown() {
            ScrubGrabbed = true;
        }
        
        private void OnScrubHandleUp() {
            ScrubGrabbed = false;
        }

        private void OnCaseFilesButton() {
            Find.State(out FilesUi filesState);

            filesState.IsOpen = !filesState.IsOpen;
            CaseFilesUtility.SyncVisuals(filesState);
        }

        private void OnRewindButton() {
            Find.State(out TimeState timeState);
            TimeUtility.QueueLoopReset(timeState, TimeLoopType.Investigation); // TODO: don't hardcode time loop type
        }
    }
    
    public static partial class TimelineUtility {
        public static void SetLoopCount(TimelinePanel timelinePanel, int loopCount) {
            using(PooledStringBuilder psb = PooledStringBuilder.Create()) {
                psb.Builder.Append("Loops: ").AppendNoAlloc(loopCount + 1);
                timelinePanel.LoopCountLabel.SetText(psb);
            }
            timelinePanel.LastKnownLoopCount = loopCount;
        }

        public static void SetTimelineMinutes(TimelinePanel timelinePanel, float minutes) {
            float percentage = (timelinePanel.LastKnownHour + minutes / 60F) / timelinePanel.HourCount;
            timelinePanel.LastKnownMinute = minutes;
            
            OverrideTimelinePercentage(timelinePanel, percentage);
        }
        
        public static void OverrideTimelinePercentage(TimelinePanel timelinePanel, float percentage) {
            // assumes block is correct (so we don't update them every frame)
            timelinePanel.TimelineFill.SetFill(percentage);
        }
        
        public static void UpdateHighlightedHour(TimelinePanel timelinePanel, int hourIndex) {
            if (timelinePanel.LastKnownHour >= 0 && timelinePanel.LastKnownHour < timelinePanel.HourCount) {
                timelinePanel.TimelineChunks[timelinePanel.LastKnownHour].DisableHourHighlight();
            }
            if (hourIndex >= 0 && hourIndex < timelinePanel.HourCount) {
                timelinePanel.TimelineChunks[hourIndex].EnableHourHighlight();
            }
            
            timelinePanel.LastKnownHour = hourIndex;
        }
        
        public static void GetTimeFromPercentage(TimelinePanel timelinePanel, float percentage, out int hour, out float minutes) {
            var percentPerChunk = 1F / (float)timelinePanel.TimelineChunks.Length;
            hour = 0;
            for (int _ = 0; _ < timelinePanel.TimelineChunks.Length; _++) {
                if (percentage > percentPerChunk) {
                    percentage -= percentPerChunk;
                    hour++;
                }
                else {
                    break;
                }
            }
            minutes = percentage / percentPerChunk * 60F;
        }

        public static void TogglePausePlay(TimelinePanel timelinePanel) {
            Find.State(out ScrubbableTimeState scrubState);
            if (scrubState.Scrubbing) {
                if (scrubState.PauseFlags.HasFlag(ScrubTimePauseFlags.Player)) {
                    PlayTime(timelinePanel);
                }
                else {
                    PauseTime(timelinePanel);
                }
            }
            else {
                Find.State(out TimeState state);
                if (state.PauseFlags.HasFlag(TimePauseFlags.Player)) {
                    PlayTime(timelinePanel);
                }
                else {
                    PauseTime(timelinePanel);
                }
            }
        }
        
        public static void PauseTime(TimelinePanel timelinePanel) {
            Find.State(out ScrubbableTimeState scrubState);
            if (scrubState.Scrubbing) {
                scrubState.PauseFlags |= ScrubTimePauseFlags.Player;
            }
            else {
                Find.State(out TimeState state);
                state.PauseFlags |= TimePauseFlags.Player;
            }
            
            timelinePanel.PauseButton.gameObject.SetActive(false);
            timelinePanel.PlayButton.gameObject.SetActive(true);
        }
        
        public static void PlayTime(TimelinePanel timelinePanel) {
            Find.State(out ScrubbableTimeState scrubState);
            if (scrubState.Scrubbing) {
                scrubState.PauseFlags &= ~ScrubTimePauseFlags.Player;
            }
            else {
                Find.State(out TimeState state);
                state.PauseFlags &= ~TimePauseFlags.Player;
            }
            
            timelinePanel.PauseButton.gameObject.SetActive(true);
            timelinePanel.PlayButton.gameObject.SetActive(false);
        }
        
        public static void ToggleFastForward(TimelinePanel timelinePanel, TimeFFMode newMode) {
            Find.State(out TimeState state);
            RoundedRectGraphic graphic = timelinePanel.FastForwardButton.GetComponent<RoundedRectGraphic>();

            // update state
            if (state.FastForwardMode == TimeFFMode.None) {
                state.FastForwardMode = newMode;
            }
            else if (state.FastForwardMode == newMode) {
                // hold -> hold => turn off
                // toggle -> toggle => invert
                state.FastForwardMode = TimeFFMode.None;
            }
            else if (state.FastForwardMode == TimeFFMode.Toggle && newMode == TimeFFMode.Hold) {
                // toggle can be converted to hold while toggle is active, but don't trigger a logic update
                state.FastForwardMode = TimeFFMode.Hold;
                return;
            }
            else return;    // don't allow hold -> toggle
            
            // update logic/visuals
            if (state.FastForwardMode != TimeFFMode.None) {
                if (graphic) {
                    graphic.color = timelinePanel.FastForwardOnColor;
                }
            } else {
                if (graphic) {
                    graphic.color = timelinePanel.FastForwardOffColor;
                }
            }
        }
    }
}