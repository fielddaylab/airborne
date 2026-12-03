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

            Find.State(out ScrubbableTimeState scrubTime);
            SetObservationEnabledState(view, featureIndex, scrubTime.CurrentHourIndex);
            // todo: enable scrubbable timeline UI
            // todo: enable vertical timeline UI relevant to observed object
            // todo: how does this view update with time? (register to an event?)
            obState.ActiveView.OpenView();
        }
        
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