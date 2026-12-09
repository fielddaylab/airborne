using System;
using Airborne.Player;
using BeauUtil.Debugger;
using FieldDay;
using FieldDay.Scripting;
using FieldDay.Systems;
using UnityEngine;

namespace Airborne.Schedule {
    public sealed class TimeFlowSystem : SystemComponent {
        public override unsafe void RegisterSystems(ref SystemRegistrationTable ecs) {
            ecs.Register(&UpdateCutscenePause,
                new SysUpdate(GameLoopPhase.Update, 198),
                new SysPermissions()
                    .ReadWriteShared<TimeState>()
            );

            ecs.Register(&UpdateFlowState,
                new SysUpdate(GameLoopPhase.Update, 199),
                new SysPermissions()
                    .ReadWriteShared<TimeState>()
                    .ReadWriteShared<ScrubbableTimeState>()
            );
            
            ecs.Register(&AdvanceTime,
                new SysUpdate(GameLoopPhase.Update, 200),
                new SysPermissions()
                    .ReadWriteShared<TimeState>()
                    .ReadShared<TimeScheduler>()
            );
            ecs.Register(&AdvanceScrubTime,
                new SysUpdate(GameLoopPhase.Update, 201),
                new SysPermissions()
                    .ReadWriteShared<ScrubbableTimeState>()
                    .ReadShared<TimeScheduler>()
            );

			ecs.Register(&UpdatePlayerTimeControls,
                new SysUpdate(GameLoopPhase.Update, 16),
                new SysPermissions()
                    .ReadShared<InputState>()
            );
        }

        static private void AdvanceTime(float dt) {
            Find.State(out TimeState state, out TimeScheduler time);

            if (state.Phase != TimePhase.InLoop) {
                return;
            }

            // Cap deltaTime at 1 second
            dt = Math.Min(dt, 1);

            float secondsPerHour;
            if (state.LoopType == TimeLoopType.Mitigation) {
                secondsPerHour = TimeState.Config.MitigationSecondsPerHour;
            } else {
                secondsPerHour = TimeState.Config.InvestigationSecondsPerHour;
            }

            TimeFlowMode mode = state.FlowMode;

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

            if (timeScale > 0 && state.CurrentHourIndex >= time.HourCount) {
                TimeUtility.QueueLoopEnd(state, time);
                return;
            }

            float currentMinutes = state.CurrentMinuteAccumulator;

            if (timeScale > 0) {
                currentMinutes += advanceMinutes * timeScale;

                Assert.True(currentMinutes < 120); // if this advances too far at once we're in trouble

                int hoursToAdvance = (int) (currentMinutes / 60f);
                currentMinutes -= hoursToAdvance * 60;

                state.CurrentMinuteAccumulator = currentMinutes;

                if (hoursToAdvance > 0) {
                    state.CurrentHourIndex += hoursToAdvance;
                    if (state.CurrentHourIndex >= time.HourCount) {
                        TimeUtility.QueueLoopEnd(state, time);
                    } else {
                        state.QueuedActions |= TimeActionFlags.LoadHour;
                    }
                }
            }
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

        static private void UpdateCutscenePause(float dt) {
            Find.State(out TimeState state);

            if (ScriptUtility.CurrentCutscene.IsRunning()) {
                state.PauseFlags |= TimePauseFlags.Cutscene;
            } else {
                state.PauseFlags &= ~TimePauseFlags.Cutscene;
            }
        }
        
        static private void UpdateFlowState(float dt) {
            Find.State(out TimeState state);
            
            if (state.Phase != TimePhase.InLoop || state.FlowMode == TimeFlowMode.Stopped || state.FlowMode == TimeFlowMode.Rewinding) {
                return;
            }

            TimeFlowMode mode = TimeFlowMode.Playing;
            if (state.PauseFlags != 0 || state.LoadRoutine) {
                mode = TimeFlowMode.Paused;
            } else if (state.FastForwardMode != 0) {
                mode = TimeFlowMode.FastForward;
            }
            
            state.FlowMode = mode;
            
            // scrub state:
            Find.State(out ScrubbableTimeState scrubState);
            if (scrubState.Scrubbing) {
                mode = TimeFlowMode.Playing;
                if (scrubState.PauseFlags != 0) {
                    mode = TimeFlowMode.Paused;
                }
                else if (state.FastForwardMode != 0) {
                    mode = TimeFlowMode.FastForward;
                }
                
                scrubState.FlowMode = mode;
            }
        }

        static private void UpdatePlayerTimeControls(float dt) {
            Find.State(out InputState input);

            var panel = Find.Panel<TimelinePanel>();
            if (!panel) {
                return;
            } 

            // pause/play:
            // todo: we probably want some sort of PlayerUtility.CanPlayerPause() at a later point
            if (input.ActionKeys.ConsumePress(ActionKeys.PauseTime)) {
                TimelineUtility.TogglePausePlay(panel);
            }

            // fast forward:
            FastForwardHoldSource currentSources = FastForwardHoldSource.None;
            if (input.ActionKeys.IsDown(ActionKeys.FastForwardTime)) {
                currentSources |= FastForwardHoldSource.Key;
            }
            if (panel.FastForwardButton.IsPressed()) {
                currentSources |= FastForwardHoldSource.Mouse;
            }

            if (input.FastForwardHoldSource != FastForwardHoldSource.None) {
                if (!input.FastForwardHolding) {
                    if (currentSources != input.FastForwardHoldSource) {
                        // toggle here
                        TimelineUtility.ToggleFastForward(panel, TimeFFMode.Toggle);
                    }
                    else {
                        // test holding
                        input.FastForwardHoldTime += dt;
                        if (input.FastForwardHoldTime >= TimeState.Config.FastForwardStartHoldThreshold) {
                            input.FastForwardHolding = true;
                            TimelineUtility.ToggleFastForward(panel, TimeFFMode.Hold);
                        }
                    }
                }
                else {  // try to end hold
                    if (currentSources == FastForwardHoldSource.None) {
                        input.FastForwardHolding = false;
                        input.FastForwardHoldTime = 0F;
                        TimelineUtility.ToggleFastForward(panel, TimeFFMode.Hold);
                    }
                }
            }
            // else wait for next frame
            
            input.FastForwardHoldSource = currentSources;
        }
    }
}