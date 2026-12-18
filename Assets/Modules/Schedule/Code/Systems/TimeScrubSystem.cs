using System;
using Airborne.Player;
using BeauUtil.Debugger;
using FieldDay;
using FieldDay.Scripting;
using FieldDay.Systems;
using UnityEngine;
using FieldDay.Collections;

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
            
            ecs.Register(&UpdatePlayerTimeControls,
                new SysUpdate(GameLoopPhase.FixedUpdate, 12),
                new SysPermissions()
                    .ReadWriteShared<ScrubbableTimeState>()
                    .ReadShared<InputState>()
            );
            
            ecs.Register(&HandleScrubbableCallbacks,
                new SysUpdate(GameLoopPhase.Update, 501),
                new SysPermissions()
                    .ReadWriteShared<ScrubbableTimeState>()
            );
        }
        
        static private void AdvanceScrubTime(float dt) {
            Find.State(out ScrubbableTimeState scrubState, out TimeScheduler time);

            if (!scrubState.Scrubbing) {
                return;
            }

            if ((scrubState.ScrubInputFlags & ScrubInputFlags.GrabScrubbing) != 0) {
                // update grab pos
                var panel = Find.Panel<TimelinePanel>();
                var rect = panel.TimelineFill.MaxWidthRect;
                var camera = Game.Gui.PrimaryCamera;

                RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, Input.mousePosition, camera, out Vector2 localPoint);

                float percentage = Mathf.InverseLerp(rect.rect.xMin, rect.rect.xMax, localPoint.x);
                percentage = Mathf.Clamp01(percentage);
                TimelineUtility.GetTimeFromPercentage(panel, percentage, out var hour, out var minute);
                
                if (hour != scrubState.CurrentHourIndex) {
                    scrubState.QueuedActions |= ScrubActionFlags.LoadHour;
                    scrubState.CurrentHourIndex = hour;
                }
                scrubState.CurrentMinuteAccumulator = minute;
                
                return;
            }

            // Cap deltaTime at 1 second
            dt = Math.Min(dt, 1);

            float secondsPerHour = TimeState.Config.ScrubSecondsPerHour;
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
            
            if ((scrubState.ScrubInputFlags & ScrubInputFlags.KeyScrubbing) != 0) {
                timeScale = TimeState.Config.ScrubMultiplier * scrubState.KeyScrubDirection;
            }

            if (timeScale > 0 && (scrubState.CurrentHourIndex == time.HourCount - 1 && scrubState.CurrentMinuteAccumulator >= 60)) {
                // loop finished, does anything happen?
                return;
            }

            float currentMinutes = scrubState.CurrentMinuteAccumulator; 

            if (timeScale != 0) {
                currentMinutes += advanceMinutes * timeScale;

                Assert.True(currentMinutes < 120); // if this advances too far at once we're in trouble

                int hoursToAdvance = (int) (currentMinutes / 60f);
                currentMinutes -= hoursToAdvance * 60;

                scrubState.CurrentMinuteAccumulator = Mathf.Clamp(currentMinutes, 0F, 60F);

                if (hoursToAdvance > 0) {
                    scrubState.CurrentHourIndex += hoursToAdvance;
                    if (scrubState.CurrentHourIndex >= time.HourCount) {
                        scrubState.CurrentHourIndex = time.HourCount - 1;
                        scrubState.CurrentMinuteAccumulator = 60;
                        // loop finished, does anything happen?
                    } else {
                        scrubState.QueuedActions |= ScrubActionFlags.LoadHour;
                    }
                }
                else if (scrubState.CurrentMinuteAccumulator == 0F 
                         && timeScale < 0F 
                         && scrubState.CurrentHourIndex > 0) {
                    scrubState.CurrentHourIndex--;
                    scrubState.CurrentMinuteAccumulator = 60F;
                    scrubState.QueuedActions |= ScrubActionFlags.LoadHour;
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
        
        static private void UpdatePlayerTimeControls(float dt) {
            Find.State(out InputState input, out ScrubbableTimeState scrubState);
            
            if (!scrubState.Scrubbing) {
                return;
            }

            var panel = Find.Panel<TimelinePanel>();

            // update mouse state
            if (panel.ScrubGrabbed && (scrubState.ScrubInputFlags & ScrubInputFlags.GrabScrubbing) == 0) {
                scrubState.ScrubInputFlags |= ScrubInputFlags.GrabScrubbing;
            }
            else if (!panel.ScrubGrabbed && (scrubState.ScrubInputFlags & ScrubInputFlags.GrabScrubbing) != 0) {
                scrubState.ScrubInputFlags &= ~ScrubInputFlags.GrabScrubbing;
            }
            
            // update key state
            if ((input.NavKeys.IsDown(NavigationKeys.Left) || input.NavKeys.IsDown(NavigationKeys.Right))
                     && (scrubState.ScrubInputFlags & ScrubInputFlags.KeyScrubbing) == 0) {
                scrubState.ScrubInputFlags |= ScrubInputFlags.KeyScrubbing;
            }
            else if (!input.NavKeys.IsDown(NavigationKeys.Left) 
                     && !input.NavKeys.IsDown(NavigationKeys.Right)
                     && (scrubState.ScrubInputFlags & ScrubInputFlags.KeyScrubbing) != 0) {
                scrubState.ScrubInputFlags &= ~ScrubInputFlags.KeyScrubbing;
            }
            
            scrubState.KeyScrubDirection = input.NavAnalogRaw.x;
        }
        
        static private void HandleScrubbableCallbacks(float dt) {
            Find.State(out ScrubbableTimeState scrubState);
            
            if (scrubState.QueuedActions == 0) {
                return;
            }
            
            if (FlagSet.Consume(ref scrubState.QueuedActions, ScrubActionFlags.LoadHour)) {
                Log.Msg("[TimeScrub] Loading preview hour {0}...", scrubState.CurrentHourIndex);
                scrubState.OnHourChange.Invoke(scrubState.CurrentHourIndex);
            }
        }
    }
}