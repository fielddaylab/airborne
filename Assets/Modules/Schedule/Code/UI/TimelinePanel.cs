using System;
using System.Collections.Generic;
using BeauUtil;
using FieldDay;
using FieldDay.Scenes;
using FieldDay.UI;
using FieldDay.UI.Widgets;
using ScriptableBake;
using UnityEngine;

namespace Airborne.Schedule {
    public sealed class TimelinePanel : SharedPanel, IBaked, IScenePreload, ISceneLateInitialize {
        public TimelineFill TimelineFill;
        [HideInInspector] public TimelineChunk[] TimelineChunks;
        
        [Space]
        public GuiButton PauseButton;
        public GuiButton PlayButton;
        public GuiButton FastForwardButton; // toggle?
        
        [NonSerialized] public int HourCount;
        [NonSerialized] public int LastKnownHour = -1;
        [NonSerialized] public float LastKnownMinute = -1F;
        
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
            FastForwardButton.OnToggleChanged.Register(FastForwardTimeListener);
            return null;
        }
        
        public void LateInitialize() {
            Find.State(out TimeScheduler time);
            HourCount = time.HourCount;
        }

        private void PauseTimeListener() {
            TimelineUtility.PauseTime(this);
        }

        private void PlayTimeListener() {
            TimelineUtility.PlayTime(this);
        }

        private void FastForwardTimeListener(GuiButton.ToggleEvent evt) {
            TimelineUtility.ToggleFastForward(evt);
        }
    }
    
    public static partial class TimelineUtility {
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

        public static void TogglePausePlay(TimelinePanel timelinePanel) {
            Find.State(out TimeState state);
            if (state.PauseFlags.HasFlag(TimePauseFlags.Player)) {
                PlayTime(timelinePanel);
            }
            else {
                PauseTime(timelinePanel);
            }
        }
        
        public static void PauseTime(TimelinePanel timelinePanel) {
            Find.State(out TimeState state);
            state.PauseFlags |= TimePauseFlags.Player;
            
            timelinePanel.PauseButton.gameObject.SetActive(false);
            timelinePanel.PlayButton.gameObject.SetActive(true);
        }
        
        public static void PlayTime(TimelinePanel timelinePanel) {
            Find.State(out TimeState state);
            state.PauseFlags &= ~TimePauseFlags.Player;
            
            timelinePanel.PauseButton.gameObject.SetActive(true);
            timelinePanel.PlayButton.gameObject.SetActive(false);
        }
        
        public static void ToggleFastForward(GuiButton.ToggleEvent evt) {
            Find.State(out TimeState state);
            
            if (evt.State) {
                state.FastForwardMode = TimeFFMode.Toggle;
            } else {
                state.FastForwardMode = TimeFFMode.None;
            }
        }
        
        public static void ToggleFastForward(TimelinePanel timelinePanel) {
            timelinePanel.FastForwardButton.SetToggleState(
                !timelinePanel.FastForwardButton.GetToggleState());
        }
    }
}