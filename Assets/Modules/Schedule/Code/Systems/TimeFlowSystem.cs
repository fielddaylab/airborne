using System;
using BeauUtil.Debugger;
using FieldDay;
using FieldDay.Scripting;
using FieldDay.Systems;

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
            );

            ecs.Register(&AdvanceTime,
                new SysUpdate(GameLoopPhase.Update, 200),
                new SysPermissions()
                    .ReadWriteShared<TimeState>()
                    .ReadShared<TimeScheduler>()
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
        }
    }
}