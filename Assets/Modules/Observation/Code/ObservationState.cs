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
            // will also need an identifier for the observable and how to grab on/off data from it
            
            obState.ActiveView = view;
            // todo: get current scrub time!
            SetObservationEnabledState(view, featureIndex, 0);
            // todo: enable scrubbable timeline
            // todo: enable vertical timeline of observed object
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