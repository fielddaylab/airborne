using System;
using Airborne.Building;
using Airborne.Schedule;
using BeauUtil;
using FieldDay;
using FieldDay.SharedState;

namespace Airborne.Observation {
    public class ObservationState : SharedStateComponent {
        [NonSerialized] public ObservationView ActiveView;
    }
    
    public static class ObservationUtility {
        public static void SetAndEnableObservation(ObservationState obState, ObservationView view, int featureIndex) {
            obState.ActiveView = view;

            Find.State(out ScrubbableTimeState scrubState, out TimeState state);
            var panel = Find.Panel<TimelinePanel>();
            
            SetObservationEnabledState(view, featureIndex, scrubState.CurrentHourIndex);
            state.PauseFlags |= TimePauseFlags.Observation;
            TimeUtility.StartScrubbing(state, scrubState, panel);
            
            // todo: register to ScrubbableTimeState.OnHourChange for updating view
            
            obState.ActiveView.OpenView();
        }
        
        // todo: add close observation method -> rework open/close to be more uniform (not dependent on button)
        
        public static void SetObservationEnabledState(ObservationView view, int featureIndex, int timeBlock) {
            Find.State(out ActorScheduler scheduler);
            
            if (ScheduleUtility.GetFeatureEnabled(scheduler.DefaultFeatureTimelines[featureIndex], timeBlock)) {
                view.SetEnabledView();
            }
            else {
                view.SetDisabledView();
            }
        }
    }
    
    
}