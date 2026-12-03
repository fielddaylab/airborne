using System;
using BeauUtil.Debugger;
using FieldDay.SharedState;

namespace Airborne.Schedule {
    public class ScrubbableTimeState : SharedStateComponent {
        [NonSerialized] public int CurrentHourIndex;
        [NonSerialized] public float CurrentMinuteAccumulator;
        
        [NonSerialized] public TimeFlowMode FlowMode;
        [NonSerialized] public ScrubTimePauseFlags PauseFlags;
    }
    
    // different pause flags: player, end of loop, scrubbing
    [Flags]
    public enum ScrubTimePauseFlags {
        Player = 0x01,
        Scrubbing = 0x02,
        EndLoop = 0x04,
        Popup = 0x08,
        SystemPopup = 0x10,
    }
    
    static public partial class ScrubbableTimeUtility {
        /// <summary>
        /// Queues a loop reset.
        /// </summary>
        static public void QueueLoopReset(ScrubbableTimeState state) {
            // todo: what happens when the scrubbable time gets to the end?
        }

        /// <summary>
        /// Queues the load of an hour.
        /// </summary>
        static public void QueueHourLoad(ScrubbableTimeState state, TimeScheduler time, int hourToLoad) {
            Assert.NotNullOrDestroyed(state);
            Assert.NotNullOrDestroyed(time);
            Assert.True(hourToLoad >= 0 && hourToLoad <= time.HourCount, "Hour {0} out of range");

            if (hourToLoad >= time.HourCount) {
                QueueLoopEnd(state, time);
                return;
            }

            if (state.CurrentHourIndex != hourToLoad) {
                state.CurrentHourIndex = hourToLoad;
                state.CurrentMinuteAccumulator = 0;
                //state.QueuedActions = TimeActionFlags.LoadHour;
            }
            
            // todo: tell listeners to update their states now!
        }

        /// <summary>
        /// Queues the completion of a loop.
        /// </summary>
        static public void QueueLoopEnd(ScrubbableTimeState state, TimeScheduler time) {
            // todo: what happens now? (does time just stop?)
            Assert.NotNullOrDestroyed(state);
            Assert.NotNullOrDestroyed(time);
            //Assert.True(state.QueuedActions == 0);

            //state.QueuedActions = TimeActionFlags.FinishLoop;

            state.CurrentHourIndex = time.HourCount;
            state.CurrentMinuteAccumulator = 0;
            state.FlowMode = TimeFlowMode.Stopped;
        }

        /// <summary>
        /// Pauses the progression of time.
        /// </summary>
        static public void Pause(ScrubbableTimeState state, ScrubTimePauseFlags flag) {
            Assert.NotNullOrDestroyed(state);

            Assert.True((state.PauseFlags & flag) != flag, "Pause flag '{0}' applied multiple times", flag);
            state.PauseFlags |= flag;
        }

        /// <summary>
        /// Pauses the progression of time.
        /// </summary>
        static public bool TryPause(ScrubbableTimeState state, ScrubTimePauseFlags flag) {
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
        static public void Resume(ScrubbableTimeState state, ScrubTimePauseFlags flag) {
            Assert.NotNullOrDestroyed(state);

            Assert.True((state.PauseFlags & flag) != 0, "Pause flag '{0}' cleared multiple times", flag);
            state.PauseFlags &= ~flag;
        }

        /// <summary>
        /// Resumes the progression of time.
        /// </summary>
        static public bool TryResume(ScrubbableTimeState state, ScrubTimePauseFlags flag) {
            Assert.NotNullOrDestroyed(state);

            if ((state.PauseFlags & flag) != 0) {
                state.PauseFlags &= ~flag;
                return true;
            }
            return false;
        }
    }
}