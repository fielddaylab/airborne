using System;
using Airborne.Player;
using BeauUtil.Debugger;
using FieldDay;
using FieldDay.Scripting;
using FieldDay.Systems;
using UnityEngine;

namespace Airborne.Schedule {
    public sealed class TimeScrubSystem : SystemComponent {
        public override unsafe void RegisterSystems(ref SystemRegistrationTable ecs) {
            ecs.Register(&UpdateFlowState,
                new SysUpdate(GameLoopPhase.Update, 201),
                new SysPermissions()
                    .ReadShared<TimeState>()
                    .ReadWriteShared<ScrubbableTimeState>()
            );

            ecs.Register(&AdvanceScrubTime,
                new SysUpdate(GameLoopPhase.Update, 202),
                new SysPermissions()
                    .ReadWriteShared<ScrubbableTimeState>()
                    .ReadShared<TimeScheduler>()
            );
        }
        
        static private void AdvanceScrubTime(float dt) {
            Find.State(out ScrubbableTimeState scrubState, out TimeScheduler time);

            if (!scrubState.Scrubbing) {
                return;
            }

            if ((scrubState.PauseFlags & ScrubTimePauseFlags.Scrubbing) != 0) {
                return;
            }

            // Cap deltaTime at 1 second
            dt = Math.Min(dt, 1);

            float secondsPerHour = TimeState.Config.InvestigationSecondsPerHour;
            TimeFlowMode mode = scrubState.FlowMode;

            float advanceMinutes = (dt * 60) / secondsPerHour;
            float timeScale = 0;
            switch (mode) {
                case TimeFlowMode.Playing:
                    timeScale = 1;
                    break;
                case TimeFlowMode.FastForward:
                    timeScale = TimeState.Config.FastForwardTimeScale;
                    break;
            }

            if (timeScale > 0 && scrubState.CurrentHourIndex >= time.HourCount) {
                // todo: what does scrub do at loop end?
                return;
            }

            float currentMinutes = scrubState.CurrentMinuteAccumulator;

            if (timeScale > 0) {
                currentMinutes += advanceMinutes * timeScale;

                Assert.True(currentMinutes < 120); // if this advances too far at once we're in trouble

                int hoursToAdvance = (int) (currentMinutes / 60f);
                currentMinutes -= hoursToAdvance * 60;

                scrubState.CurrentMinuteAccumulator = currentMinutes;

                if (hoursToAdvance > 0) {
                    scrubState.CurrentHourIndex += hoursToAdvance;
                    if (scrubState.CurrentHourIndex >= time.HourCount) {
                        // todo: what does scrub do at loop end?
                    } else {
                        // todo: tell current UI using scrubbing to update hour
                    }
                }
            }
        }

        static private void UpdateFlowState(float dt) {
            Find.State(out ScrubbableTimeState scrubState, out TimeState state);
            
            if (scrubState.Scrubbing) {
                TimeFlowMode mode = TimeFlowMode.Playing;
                if (scrubState.PauseFlags != 0) {
                    mode = TimeFlowMode.Paused;
                }
                else if (state.FastForwardMode != 0) {
                    mode = TimeFlowMode.FastForward;
                }
                
                scrubState.FlowMode = mode;
            }
        }
    }
}