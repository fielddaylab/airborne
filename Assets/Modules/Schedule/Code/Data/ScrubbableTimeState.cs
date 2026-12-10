using System;
using Airborne.Building;
using BeauUtil;
using BeauUtil.Debugger;
using FieldDay;
using FieldDay.SharedState;
using UnityEngine;

namespace Airborne.Schedule {
    public class ScrubbableTimeState : SharedStateComponent {
        public readonly CastableEvent<int> OnHourChange = new CastableEvent<int>();
        
        [NonSerialized] public bool Scrubbing = false;
        
        [NonSerialized] public int CurrentHourIndex;
        [NonSerialized] public float CurrentMinuteAccumulator;
        
        [NonSerialized] public TimeFlowMode FlowMode;
        [NonSerialized] public ScrubInputFlags ScrubInputFlags;
        [NonSerialized] public ScrubTimePauseFlags PauseFlags;
        [NonSerialized] public ScrubActionFlags QueuedActions;
        
        [NonSerialized] public float KeyScrubDirection = 1; // 1 or -1

        [ContextMenu("StartScrub")]
        public void DebugScrubStart() {
            Find.State(out TimeState state);
            var panel = Find.Panel<TimelinePanel>();
            
            state.PauseFlags |= TimePauseFlags.CaseFiles;
            TimeUtility.StartScrubbing(state, this, panel);
        }
        
        [ContextMenu("EndScrub")]
        public void DebugScrubEnd() {
            Find.State(out TimeState state);
            var panel = Find.Panel<TimelinePanel>();
            
            state.PauseFlags &= ~TimePauseFlags.CaseFiles;
            TimeUtility.EndScrubbing(state, this, panel);
        }
    }
    
    // different pause flags: player, end of loop, scrubbing
    [Flags]
    public enum ScrubTimePauseFlags {
        Player = 0x01,
        EndLoop = 0x08
    }
    
    [Flags]
    public enum ScrubInputFlags {
        KeyScrubbing = 0x01,
        GrabScrubbing = 0x02
    }
    
    [Flags]
    public enum ScrubActionFlags : ushort {
        LoadHour = 0x01
    }
    
    static public partial class TimeUtility {
        public static void StartScrubbing(TimeState timeState, ScrubbableTimeState scrubbableTimeState, TimelinePanel timelinePanel) {
            scrubbableTimeState.CurrentHourIndex = timeState.CurrentHourIndex;
            scrubbableTimeState.CurrentMinuteAccumulator = timeState.CurrentMinuteAccumulator;
            
            if (timeState.PauseFlags.HasFlag(TimePauseFlags.Player)) {
                scrubbableTimeState.PauseFlags = ScrubTimePauseFlags.Player;
            }
            else {
                scrubbableTimeState.PauseFlags = default;
            }
            
            scrubbableTimeState.Scrubbing = true;
            timelinePanel.ScrubbingUI.SetActive(true);
        }

        public static void EndScrubbing(TimeState timeState, ScrubbableTimeState scrubbableTimeState, TimelinePanel timelinePanel) {
            // resume live time
            
            if (scrubbableTimeState.PauseFlags.HasFlag(ScrubTimePauseFlags.Player)) {
                timeState.PauseFlags |= TimePauseFlags.Player;
            }
            
            scrubbableTimeState.Scrubbing = false;
            timelinePanel.ScrubbingUI.SetActive(false);
        }
    }
}