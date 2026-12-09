using System;
using Airborne.Player;
using BeauUtil.Debugger;
using FieldDay;
using FieldDay.Scripting;
using FieldDay.Systems;

namespace Airborne.Schedule {
    public sealed class TimeFlowSystem : SystemComponent {
        public override unsafe void RegisterSystems(ref SystemRegistrationTable ecs) {
            ecs.Register(&Execute,
                new SysUpdate(GameLoopPhase.Update, 200),
                new SysPermissions()
                    .ReadWriteShared<TimeState>()
                    .ReadShared<TimeScheduler>()
                );
            ecs.Register(&UpdateFlowState,
                new SysUpdate(GameLoopPhase.Update, 199),
                new SysPermissions()
                    .ReadWriteShared<TimeState>()
            );
            ecs.Register(&UpdatePlayerTimeControls,
                new SysUpdate(GameLoopPhase.Update, 16),
                new SysPermissions()
                    .ReadShared<InputState>()
            );
        }

        static private void Execute(float dt) {
            Find.State(out TimeState state, out TimeScheduler time);

            if (state.Phase < TimePhase.Investigation || state.Phase > TimePhase.Mitigation) {
                return;
            }

            // Cap deltaTime at 1 second
            dt = Math.Min(dt, 1);

            float secondsPerHour;
            if (state.Phase == TimePhase.Mitigation) {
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
        
        static private void UpdateFlowState(float dt) {
            Find.State(out TimeState state);
            
            if (state.FlowMode == TimeFlowMode.Stopped || state.FlowMode == TimeFlowMode.Rewinding) {
                return;
            }
            if (state.Phase == TimePhase.Ended || state.Phase == TimePhase.Ready) {
                return;
            }
            
            TimeFlowMode mode = TimeFlowMode.Playing;
            if (state.PauseFlags != 0) {
                mode = TimeFlowMode.Paused;
            } else if (state.FastForwardMode != 0) {
                mode = TimeFlowMode.FastForward;
            }
            
            state.FlowMode = mode;
        }

        static private void UpdatePlayerTimeControls(float dt) {
            Find.State(out InputState input);

            var panel = Find.Panel<TimelinePanel>();
            if (!panel) {
                return;
            }

            // todo: we probably want some sort of PlayerUtility.CanPlayerPause() at a later point
            if (input.ActionKeys.ConsumePress(ActionKeys.PauseTime)) {
                TimelineUtility.TogglePausePlay(panel);
            }
            if (input.ActionKeys.ConsumePress(ActionKeys.FastForwardTime)) {
                TimelineUtility.ToggleFastForward(panel);
            }
        }
    }
}