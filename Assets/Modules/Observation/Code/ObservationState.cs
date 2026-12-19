using System;
using Airborne.Building;
using Airborne.Inventory;
using Airborne.Pollutants;
using Airborne.Scenario;
using Airborne.Schedule;
using BeauUtil;
using BeauUtil.Debugger;
using FieldDay;
using FieldDay.SharedState;

namespace Airborne.Observation {
    public class ObservationState : SharedStateComponent {
        [NonSerialized] public ObservationView ActiveView;
        
        public void UpdateFeatureViewCallback(int hourIndex) {
            Assert.NotNullOrDestroyed(ActiveView, "No ActiveView found!");
            ObservationUtility.UpdateFeatureObservationView(this, hourIndex);
            
            NotebookUtility.TryRevealFeatureVTS(hourIndex);
            ObservationUtility.UpdateFeatureToggle(this, hourIndex);
        }
        
        public void UpdateMeterViewCallback(int hourIndex) {
            Assert.NotNullOrDestroyed(ActiveView, "No ActiveView found!");
            ObservationUtility.UpdateMeterObservationView(this, hourIndex);
            
            NotebookUtility.TryRevealMeterVTS(hourIndex);
            ObservationUtility.UpdateMeter(this, hourIndex);
        }
    }
    
    public static partial class ObservationUtility {
        
        #region Features
        public static void OpenFeatureObservation(ObservationState obState, FeatureObservationView view) {
            obState.ActiveView = view;

            Find.State(out ScrubbableTimeState scrubState, out TimeState state);
            var panel = Find.Panel<TimelinePanel>();
            
            Find.State(out Notebook notebook, out BuildingManifest buildingMan);
            Find.State(out ActorScheduler scheduler, out InventoryState inventory);
            Find.State(out ManualObservationState mobState, out BuildingState buildState);
            Find.State(out MapVisualsLookup mapVisualLookup, out MapVisualsState mapVisualState);
            Find.State(out FilesUi filesCanvas);

            state.PauseFlags |= TimePauseFlags.Observation;
            TimeUtility.StartScrubbing(state, scrubState, panel);

            NotebookUtility.OpenPage(notebook, buildingMan, scheduler, state, buildState, inventory, scrubState, mapVisualLookup, mapVisualState, filesCanvas, view.PageCategory, view.DataId);
            NotebookUtility.TryRevealFeatureVTS(scrubState.CurrentHourIndex);
            
            // update has seen now (if we haven't yet seen)
            if (!inventory.FeaturesObserved[view.FeatureIndex]) {
                inventory.FeaturesObserved[view.FeatureIndex] = true;
            }
            
            EnableManualFeatureLogging(mobState);
            
            UpdateFeatureToggle(obState, scrubState.CurrentHourIndex);
            UpdateFeatureObservationView(obState, scrubState.CurrentHourIndex);
            
            scrubState.OnHourChange.Register(obState.UpdateFeatureViewCallback);
            
            obState.ActiveView.OpenView();
        }
        
        public static void UpdateFeatureObservationView(ObservationState obState, int timeBlock) {
            Find.State(out ActorScheduler scheduler);
            
            var featureView = obState.ActiveView as FeatureObservationView;
            Assert.NotNull(featureView, "No FeatureObservationView found!");
            
            if (ScheduleUtility.GetFeatureEnabled(scheduler.DefaultFeatureTimelines[featureView.FeatureIndex], timeBlock)) {
                featureView.SetEnabledView();
            }
            else {
                featureView.SetDisabledView();
            }
        }
        #endregion
        
        #region Meters
        public static void OpenMeterObservation(ObservationState obState, MeterObservationView view) {
            obState.ActiveView = view;

            Find.State(out ScrubbableTimeState scrubState, out TimeState state);
            var panel = Find.Panel<TimelinePanel>();
            
            Find.State(out Notebook notebook, out BuildingManifest buildingMan);
            Find.State(out ActorScheduler scheduler, out InventoryState inventory);
            Find.State(out ManualObservationState mobState, out BuildingState buildState);
            Find.State(out MapVisualsLookup mapVisualLookup, out MapVisualsState mapVisualState);
            Find.State(out FilesUi filesCanvas);

            state.PauseFlags |= TimePauseFlags.Observation;
            TimeUtility.StartScrubbing(state, scrubState, panel);

            NotebookUtility.OpenPage(notebook, buildingMan, scheduler, state, buildState, inventory, scrubState, mapVisualLookup, mapVisualState, filesCanvas, view.PageCategory, view.DataId);
            NotebookUtility.TryRevealMeterVTS(scrubState.CurrentHourIndex);
            
            // todo: update if this meter has been observed
            //if (!inventory.FeaturesObserved[view.FeatureIndex]) {
            //    inventory.FeaturesObserved[view.FeatureIndex] = true;
            //}
            
            EnableManualMeterLogging(mobState);

            var runtimeMeter = buildState.Meters[view.MeterIndex];

            Find.State(out BuildingScenario scenario);
            view.MeterLabel.SetText(scenario.CachedPollutantAssets[runtimeMeter.PollutantIndex].DisplayAbbreviation);
            
            UpdateMeter(obState, scrubState.CurrentHourIndex);
            UpdateMeterObservationView(obState, scrubState.CurrentHourIndex);
            
            scrubState.OnHourChange.Register(obState.UpdateMeterViewCallback);
            
            obState.ActiveView.OpenView();
        }
        
        public static void UpdateMeterObservationView(ObservationState obState, int timeBlock) {
            Find.State(out SimulationCache simCache, out BuildingState buildingState);
            
            var meterView = obState.ActiveView as MeterObservationView;
            Assert.NotNull(meterView, "No MeterObservationView found!");

            RuntimeMeterState meterState = buildingState.Meters[meterView.MeterIndex];

            int level = simCache.RoomConditions[meterState.RoomIndex][timeBlock][meterState.PollutantIndex];
            meterView.SetPollutantLevelView(level, meterState.PollutantIndex);
        }
        #endregion
        
        public static void CloseObservation(ObservationState obState) {
            Find.State(out ScrubbableTimeState scrubState, out TimeState state);
            var panel = Find.Panel<TimelinePanel>();
            
            state.PauseFlags &= ~TimePauseFlags.Observation;
            TimeUtility.EndScrubbing(state, scrubState, panel);
            
            Find.State(out ManualObservationState mobState);
            DisableManualLogging(mobState);
            
            NotebookUtility.OpenDefaultPage();
            NotebookUtility.SetNotebookVisibility(Find.State<Notebook>(), false, false, false);

            if (obState.ActiveView is FeatureObservationView) {
                scrubState.OnHourChange.Deregister(obState.UpdateFeatureViewCallback);
            }
            else {
                scrubState.OnHourChange.Deregister(obState.UpdateMeterViewCallback);
            }
            
            Assert.NotNullOrDestroyed(obState.ActiveView, "No ActiveView found!");
            obState.ActiveView.CloseView();
        }
    }
}