using System.Collections;
using System.Collections.Generic;
using Airborne.Schedule;
using FieldDay;
using FieldDay.Debugging;
using FieldDay.Systems;
using UnityEngine;

namespace Airborne.Schedule {
    public class TimelinePanelUpdateSystem : SystemComponent {
        public override unsafe void RegisterSystems(ref SystemRegistrationTable ecs) {
            ecs.Register(&Update, new SysUpdate(GameLoopPhase.UnscaledLateUpdate, 0), 
                new SysPermissions()
                    .ReadShared<TimeState>()
                    .ReadWriteShared<MapVisualsState>()
                    .ReadShared<ScrubbableTimeState>()
                    .ReadShared<TimeScheduler>()
                    .ReadShared<FilesUi>());
        }
        
        static private void Update(float dt) {
            Find.State(out TimeState state, out ScrubbableTimeState scrubState);
            var panel = Find.Panel<TimelinePanel>();
            
            if (state.FlowMode == TimeFlowMode.Rewinding) {
                return;
            }

            if (scrubState.Scrubbing) {
                if (scrubState.CurrentHourIndex != panel.LastKnownHour) {
                    TimelineUtility.UpdateHighlightedHour(panel, scrubState.CurrentHourIndex);

                    var mapVisuals = Find.State<MapVisualsState>();
                    mapVisuals.VisualsNeedUpdate = true;
                }
                if (scrubState.CurrentMinuteAccumulator != panel.LastKnownMinute) {
                    TimelineUtility.SetTimelineMinutes(panel, scrubState.CurrentMinuteAccumulator);
                }
            }
            else {
                if (state.CurrentHourIndex != panel.LastKnownHour) {
                    TimelineUtility.UpdateHighlightedHour(panel, state.CurrentHourIndex);
                }
                if (state.CurrentMinuteAccumulator != panel.LastKnownMinute) {
                    TimelineUtility.SetTimelineMinutes(panel, state.CurrentMinuteAccumulator);
                }
            }

            if (state.LoopCount != panel.LastKnownLoopCount) {
                TimelineUtility.SetLoopCount(panel, state.LoopCount);
            }

            Find.State(out FilesUi filesUi);
            bool showEndOfLoop = state.Phase == TimePhase.Ended && !filesUi.IsOpen;
            if (showEndOfLoop != panel.EndOfLoopButtonGroup.activeSelf) {
                panel.EndOfLoopButtonGroup.SetActive(showEndOfLoop);
                panel.TimeControlButtonGroup.SetActive(!showEndOfLoop);
            }
        }
    }
}
