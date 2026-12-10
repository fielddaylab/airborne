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
                    .ReadShared<TimeScheduler>()
                    .ReadWriteShared<MapVisualsState>());
        }
        
        static private void Update(float dt) {
            Find.State(out TimeState state);
            var panel = Find.Panel<TimelinePanel>();
            
            if (state.FlowMode == TimeFlowMode.Rewinding) {
                return;
            }
            
            // todo: scrubbing
            
            if (state.CurrentHourIndex != panel.LastKnownHour) {
                TimelineUtility.UpdateHighlightedHour(panel, state.CurrentHourIndex);

                var mapVisuals = Find.State<MapVisualsState>();
                mapVisuals.VisualsNeedUpdate = true;
            }
            if (state.CurrentMinuteAccumulator != panel.LastKnownMinute) {
                TimelineUtility.SetTimelineMinutes(panel, state.CurrentMinuteAccumulator);
            }
        }
    }
}
