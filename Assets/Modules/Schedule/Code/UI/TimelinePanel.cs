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
    public sealed class TimelinePanel : SharedPanel, IBaked, IScenePreload {
        public TimelineFill TimelineFill;
        [HideInInspector] public TimelineChunk[] TimelineChunks;
        
        [Space]
        public GuiButton PauseButton;
        public GuiButton PlayButton;
        public GuiButton FastForwardButton; // toggle?
        
#if UNITY_EDITOR
        int IBaked.Order { get { return -1001; } }

        bool IBaked.Bake(BakeFlags flags, BakeContext context) {
            TimelineChunks = GetComponentsInChildren<TimelineChunk>(true);
            Array.Sort(TimelineChunks, (a, b) => a.Id.CompareTo(b.Id));
            for(int i = 0; i < TimelineChunks.Length; i++) {
                TimelineChunks[i].Index = i;
            }
            
            return true;
        }

        // quick and easy debugging to delete
        [ContextMenu("Test 20%")]
        public void TestLine20() {
            TimelineUtility.SetTimelineByPercentage(this, 0.2F);
        }
        
        [ContextMenu("Test 60%")]
        public void TestLine60() {
            TimelineUtility.SetTimelineByPercentage(this, 0.6F);
        }
        
        [ContextMenu("Test Block 1")]
        public void TestLineBlock1() {
            TimelineUtility.SetTimelineByBlock(this, 1);
        }
        
        [ContextMenu("Test Block 4")]
        public void TestLineBlock4() {
            TimelineUtility.SetTimelineByBlock(this, 4);
        }
        // ^
        
#endif // UNITY_EDITOR
        
        public IEnumerator<WorkSlicer.Result?> Preload() {
            // debug for now
            yield return null;
            PlayTime();
            TimelineUtility.SetTimelineByBlock(this, 0);
            
            PauseButton.OnClick.AddListener(PauseTime);
            PlayButton.OnClick.AddListener(PlayTime);
            FastForwardButton.OnClick.AddListener(ToggleFastForward);
        }
        
        public void PauseTime() {
            // todo: setup actual time stopping & restraints (only updating button states for now)
            PauseButton.gameObject.SetActive(false);
            PlayButton.gameObject.SetActive(true);
        }
        
        public void PlayTime() {
            // todo: setup actual time stopping & restraints (only updating button states for now)
            PauseButton.gameObject.SetActive(true);
            PlayButton.gameObject.SetActive(false);
        }
        
        public void ToggleFastForward() {
            // todo: setup actual time stopping & restraints (only updating button states for now)
            FastForwardButton.SetToggleState(!FastForwardButton.GetToggleState());
        }
    }
    
    public static partial class TimelineUtility {
        public static void SetTimelineByPercentage(TimelinePanel timelinePanel, float percentage) {
            // assumes block is correct (so we don't update them every frame)
            timelinePanel.TimelineFill.SetFill(percentage);
        }
        
        public static void SetTimelineByBlock(TimelinePanel timelinePanel, int hourIndex) {
            Find.State(out TimeScheduler time);
            
            for (int i = 0; i < timelinePanel.TimelineChunks.Length; i++) {
                if (i ==  hourIndex) {
                    timelinePanel.TimelineChunks[i].EnableBlockHighlight();
                }
                else {
                    timelinePanel.TimelineChunks[i].DisableBlockHighlight();
                }
            }
            
            var percent = (float)hourIndex / time.HourCount;
            if (float.IsNaN(percent)) percent = 0F;
            // mostly for debug; if time.HourCount is grabbed too early we have 0/0 (which 0 is desired anyways)
            
            SetTimelineByPercentage(timelinePanel, percent);
        }
    }
}