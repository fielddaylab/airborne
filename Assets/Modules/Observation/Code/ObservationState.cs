using System;
using Airborne.Building;
using Airborne.Schedule;
using BeauUtil;
using BeauUtil.Debugger;
using FieldDay;
using FieldDay.SharedState;

namespace Airborne.Observation {
    public class ObservationState : SharedStateComponent {
        [NonSerialized] public ObservationView ActiveView;
        
        public void UpdateViewCallback(int hourBlock) {
            Assert.NotNullOrDestroyed(ActiveView, "No ActiveView found!");
            
            ObservationUtility.UpdateObservationViewState(ActiveView, hourBlock);
        }
    }
    
    public static class ObservationUtility {
        public static void SetAndEnableObservation(ObservationState obState, ObservationView view, int featureIndex) {
            obState.ActiveView = view;
            view.FeatureIndex = featureIndex;

            Find.State(out ScrubbableTimeState scrubState, out TimeState state);
            var panel = Find.Panel<TimelinePanel>();
            
            UpdateObservationViewState(view, scrubState.CurrentHourIndex);
            state.PauseFlags |= TimePauseFlags.Observation;
            TimeUtility.StartScrubbing(state, scrubState, panel);
            
            scrubState.OnHourChange.Register(obState.UpdateViewCallback);
            
            obState.ActiveView.OpenView();
        }
        
        public static void CloseObservation(ObservationState obState) {
            Find.State(out ScrubbableTimeState scrubState, out TimeState state);
            var panel = Find.Panel<TimelinePanel>();
            
            state.PauseFlags &= ~TimePauseFlags.Observation;
            TimeUtility.EndScrubbing(state, scrubState, panel);
            
            scrubState.OnHourChange.Deregister(obState.UpdateViewCallback);
            
            Assert.NotNullOrDestroyed(obState.ActiveView, "No ActiveView found!");
            obState.ActiveView.CloseView();
        }
        
        public static void UpdateObservationViewState(ObservationView view, int timeBlock) {
            Find.State(out ActorScheduler scheduler);
            
            if (ScheduleUtility.GetFeatureEnabled(scheduler.DefaultFeatureTimelines[view.FeatureIndex], timeBlock)) {
                view.SetEnabledView();
            }
            else {
                view.SetDisabledView();
            }
        }
    }
    
    
}