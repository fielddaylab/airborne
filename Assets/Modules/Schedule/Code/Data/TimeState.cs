using System;
using Airborne.Building;
using BeauRoutine;
using BeauUtil;
using BeauUtil.Debugger;
using BeauUtil.Variants;
using FieldDay;
using FieldDay.Data;
using FieldDay.Scripting;
using FieldDay.SharedState;

namespace Airborne.Schedule {
    public sealed class TimeState : SharedStateComponent, IRegistrationCallbacks {
        #region Configs

        static public class Config {
            [ConfigVar("FastForward Timescale", 1.5f, 5.0f, Category = "Timeline")] static public float FastForwardTimeScale = 3;
            [ConfigVar("FastForward Timescale (Fastest)", 1.5f, 5.0f, Category = "Timeline")] static public float FastForwardTimeScaleFastest = 3;
            [ConfigVar("FastForward Hold Duration", 1.5f, 5.0f, Category = "Timeline")] static public float FastForwardHoldDuration = 3;
            [ConfigVar("FastForward Start Hold Threshold", 0.01f, 0.5f, Category = "Timeline")] static public float FastForwardStartHoldThreshold = 0.5F;
            [ConfigVar("Seconds Per Hour (Investigation)", 3, 60, Category = "Timeline")] static public float InvestigationSecondsPerHour = 10;
            [ConfigVar("Seconds Per Hour (Mitigation)", 3, 60, Category = "Timeline")] static public float MitigationSecondsPerHour = 10;
        }

        #endregion // Configs

        [NonSerialized] public TimePhase Phase;

        [NonSerialized] public int CurrentHourIndex;
        [NonSerialized] public int LoopCount;

        [NonSerialized] public float CurrentMinuteAccumulator; // [0,60)

        [NonSerialized] public TimeFlowMode FlowMode;
        [NonSerialized] public TimePauseFlags PauseFlags;
        [NonSerialized] public TimeFFMode FastForwardMode;

        [NonSerialized] public TimeActionFlags QueuedActions;

        [NonSerialized] public VariantTable LoopScriptVariables;
        [NonSerialized] public Routine LoadRoutine;

        void IRegistrationCallbacks.OnRegister() {
            LoopScriptVariables = new VariantTable("loop", 64);
            ScriptUtility.BindTable("loop", LoopScriptVariables);
        }

        void IRegistrationCallbacks.OnDeregister() {
            LoopScriptVariables.Reset();
            LoopScriptVariables = null;

            ScriptUtility.UnbindTable("loop");
        }
    }

    public enum TimePhase {
        Ready,
        Investigation,
        Mitigation,
        Ended
    }

    public enum TimeFlowMode {
        Stopped,
        Paused,
        Playing,
        FastForward,
        Rewinding
    }
    
    public enum TimeFFMode {
        None,
        Toggle,
        Hold
    }

    [Flags]
    public enum TimePauseFlags {
        Player = 0x01,
        CaseFiles = 0x02,
        Popup = 0x04,
        SystemPopup = 0x08,
        Cutscene = 0x10,
        Transitioning = 0x20,
    }

    [Flags]
    public enum TimeActionFlags {
        LoadHour = 0x01,
        FinishLoop = 0x02,
        EvaluateInvestigation = 0x04,
        EvaluateMitigation = 0x08,
        ResetLoop = 0x10,
        Rewind = 0x20,
    }

    static public partial class TimeUtility {
        /// <summary>
        /// Queues a loop reset.
        /// </summary>
        static public void QueueLoopReset(TimeState state) {
            Assert.NotNullOrDestroyed(state);
            Assert.True(state.QueuedActions == 0);

            state.QueuedActions = 0;
            if (state.Phase != TimePhase.Ready) {
                state.LoopCount++;
                state.QueuedActions |= TimeActionFlags.Rewind;
            }

            state.Phase = TimePhase.Ready;
            state.CurrentHourIndex = 0;
            state.CurrentMinuteAccumulator = 0;
            state.FlowMode = TimeFlowMode.Stopped;
            state.QueuedActions |= TimeActionFlags.ResetLoop;
        }

        /// <summary>
        /// Queues the load of an hour.
        /// </summary>
        static public void QueueHourLoad(TimeState state, TimeScheduler time, int hourToLoad) {
            Assert.NotNullOrDestroyed(state);
            Assert.NotNullOrDestroyed(time);
            Assert.True(state.QueuedActions == 0);
            Assert.True(hourToLoad >= 0 && hourToLoad <= time.HourCount, "Hour {0} out of range");

            if (hourToLoad >= time.HourCount) {
                QueueLoopEnd(state, time);
                return;
            }

            Assert.True(state.Phase < TimePhase.Mitigation, "Cannot safely load arbitrary hours in mitigation or end phase");

            if (state.CurrentHourIndex != hourToLoad) {
                state.CurrentHourIndex = hourToLoad;
                state.CurrentMinuteAccumulator = 0;
                state.QueuedActions = TimeActionFlags.LoadHour;
            }
        }

        /// <summary>
        /// Queues the completion of a loop.
        /// </summary>
        static public void QueueLoopEnd(TimeState state, TimeScheduler time) {
            Assert.NotNullOrDestroyed(state);
            Assert.NotNullOrDestroyed(time);
            Assert.True(state.QueuedActions == 0);

            state.QueuedActions = TimeActionFlags.FinishLoop;
            if (state.Phase == TimePhase.Investigation) {
                state.QueuedActions |= TimeActionFlags.EvaluateInvestigation;
            } else {
                state.QueuedActions |= TimeActionFlags.EvaluateMitigation;
            }
            state.CurrentHourIndex = time.HourCount;
            state.CurrentMinuteAccumulator = 0;
            state.FlowMode = TimeFlowMode.Stopped;
            state.Phase = TimePhase.Ended;
        }

        /// <summary>
        /// Pauses the progression of time.
        /// </summary>
        static public void Pause(TimeState state, TimePauseFlags flag) {
            Assert.NotNullOrDestroyed(state);

            Assert.True((state.PauseFlags & flag) != flag, "Pause flag '{0}' applied multiple times", flag);
            state.PauseFlags |= flag;
        }

        /// <summary>
        /// Pauses the progression of time.
        /// </summary>
        static public bool TryPause(TimeState state, TimePauseFlags flag) {
            Assert.NotNullOrDestroyed(state);

            if ((state.PauseFlags & flag) != flag) {
                state.PauseFlags |= flag;
                return true;
            }
            return false;
        }

        /// <summary>
        /// Resumes the progression of time.
        /// </summary>
        static public void Resume(TimeState state, TimePauseFlags flag) {
            Assert.NotNullOrDestroyed(state);

            Assert.True((state.PauseFlags & flag) != 0, "Pause flag '{0}' cleared multiple times", flag);
            state.PauseFlags &= ~flag;
        }

        /// <summary>
        /// Resumes the progression of time.
        /// </summary>
        static public bool TryResume(TimeState state, TimePauseFlags flag) {
            Assert.NotNullOrDestroyed(state);

            if ((state.PauseFlags & flag) != 0) {
                state.PauseFlags &= ~flag;
                return true;
            }
            return false;
        }
    }
}