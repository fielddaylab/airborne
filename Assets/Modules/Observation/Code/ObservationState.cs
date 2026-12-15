using System;
using Airborne.Building;
using Airborne.Inventory;
using Airborne.Schedule;
using BeauUtil;
using BeauUtil.Debugger;
using FieldDay;
using FieldDay.SharedState;

namespace Airborne.Observation {
    public class ObservationState : SharedStateComponent {
        [NonSerialized] public ObservationView ActiveView;
        
        public void UpdateViewCallback(int hourIndex) {
            Assert.NotNullOrDestroyed(ActiveView, "No ActiveView found!");
            ObservationUtility.UpdateFeatureObservationView(this, hourIndex);
            
            NotebookUtility.TryRevealFeatureVTS(hourIndex);
            ObservationUtility.UpdateFeatureToggle(this, hourIndex);
        }
    }
    
    public static partial class ObservationUtility {
        public static void OpenFeatureObservation(ObservationState obState, ObservationView view) {
            obState.ActiveView = view;

            Find.State(out ScrubbableTimeState scrubState, out TimeState state);
            var panel = Find.Panel<TimelinePanel>();
            
            Find.State(out Notebook notebook, out BuildingManifest buildingMan);
            Find.State(out ActorScheduler scheduler, out InventoryState inventory);
            Find.State(out ManualObservationState mobState, out BuildingState buildState);
            
            NotebookUtility.OpenPage(notebook, buildingMan, scheduler, state, buildState, view.PageCategory, view.DataId);
            NotebookUtility.TryRevealFeatureVTS(scrubState.CurrentHourIndex);
            
            // update has seen now (if we haven't yet seen)
            if (!inventory.FeaturesObserved[view.FeatureIndex]) {
                inventory.FeaturesObserved[view.FeatureIndex] = true;
            }
            
            EnableManualFeatureLogging(mobState);
            
            UpdateFeatureToggle(obState, scrubState.CurrentHourIndex);
            UpdateFeatureObservationView(obState, scrubState.CurrentHourIndex);
            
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
            
            Find.State(out ManualObservationState mobState);
            DisableManualLogging(mobState);
            
            // todo: close current notebook state (or go to previous notebook state ?)
            
            scrubState.OnHourChange.Deregister(obState.UpdateViewCallback);
            
            Assert.NotNullOrDestroyed(obState.ActiveView, "No ActiveView found!");
            obState.ActiveView.CloseView();
        }
        
        public static void UpdateFeatureObservationView(ObservationState obState, int timeBlock) {
            Find.State(out ActorScheduler scheduler);
            
            if (ScheduleUtility.GetFeatureEnabled(scheduler.DefaultFeatureTimelines[obState.ActiveView.FeatureIndex], timeBlock)) {
                obState.ActiveView.SetEnabledView();
            }
            else {
                obState.ActiveView.SetDisabledView();
            }
        }
    }
}