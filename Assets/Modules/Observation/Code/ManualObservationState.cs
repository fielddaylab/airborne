using Airborne.Building;
using Airborne.Inventory;
using Airborne.Pollutants;
using Airborne.Schedule;
using BeauUtil;
using BeauUtil.Debugger;
using FieldDay;
using FieldDay.Scenes;
using FieldDay.SharedState;
using FieldDay.UI.Widgets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Airborne.Observation {
    public class ManualObservationState : SharedStateComponent, IScenePreload {
        public GuiButton FeatureToggle;
        public EnabledToggleStyle FeatureToggleStyle;

        [Space] 
        public GameObject MeterUI;
        public UIMeterDisplay Meter;
        public GuiButton MeterClearButton;
        public MeterButton[] MeterButtons;  // 4
        
        public IEnumerator<WorkSlicer.Result?> Preload() {
            FeatureToggle.OnToggleChanged.Register(OnFeatureToggle);
            for (int i = 0; i < MeterButtons.Length; i++) {
                MeterButtons[i].Init(i + 1);
            }
            MeterClearButton.OnClick.Register(() => {
                ObservationUtility.ApplyMeterLog(0);
            });
            
            return null;
        }
        
        public void OnFeatureToggle(GuiButton.ToggleEvent toggleEvent) {
            ObservationUtility.ApplyFeatureLog(toggleEvent.State);
        }
    }
    
    public static partial class ObservationUtility {
        public static void EnableManualFeatureLogging(ManualObservationState mobState) {
            
            mobState.FeatureToggle.gameObject.SetActive(true);
            // initial state updated in OpenFeatureObservation
        }
        
        public static void EnableManualMeterLogging(ManualObservationState mobState) {
            mobState.MeterUI.SetActive(true);
            // todo: tbd
        }
        
        public static void DisableManualLogging(ManualObservationState mobState) {
            mobState.FeatureToggle.gameObject.SetActive(false);
            mobState.MeterUI.SetActive(false);
        }
        
        public static void ApplyFeatureLog(bool newLog) {
            // on toggle call to update data
            Find.State(out ScrubbableTimeState scrubState, out InventoryState inventory);
            Find.State(out ObservationState obState);
            
            var featureView = obState.ActiveView as FeatureObservationView;
            Assert.NotNull(featureView, "Invalid or no view attached to this Observable!");
            
            // update data
            byte mask = (byte)(1 << scrubState.CurrentHourIndex);
            if (newLog) {
                inventory.Features[featureView.FeatureIndex].RecordedActivationStates |= mask;
            }
            else {
                inventory.Features[featureView.FeatureIndex].RecordedActivationStates &= (byte)~mask;
            }
            
            UpdateFeatureToggle(obState, scrubState.CurrentHourIndex);
            NotebookUtility.UpdateFeatureVTS(obState.ActiveView.DataId, newLog, scrubState.CurrentHourIndex);
        }
        
        public static void ApplyMeterLog(int level) {
            Find.State(out ScrubbableTimeState scrubState, out InventoryState inventory);
            Find.State(out ObservationState obState, out ManualObservationState mobState);

            var meterView = obState.ActiveView as MeterObservationView;
            Assert.NotNull(meterView, "Invalid or no view!");

            int meterIndex = meterView.MeterIndex;
            RuntimeMeterState meterState = Find.State<BuildingState>().Meters[meterIndex];

            // update data
            inventory.Rooms[meterState.RoomIndex].RoomLevels[scrubState.CurrentHourIndex][meterState.PollutantIndex] = (byte) level;

            UpdateMeter(obState, scrubState.CurrentHourIndex);
            NotebookUtility.UpdateMeterVTS(obState.ActiveView.DataId, level, scrubState.CurrentHourIndex);
        }
        
        public static void UpdateFeatureToggle(ObservationState obState, int hourIndex) {
            Find.State(out ManualObservationState mobState, out InventoryState inventory, out BuildingManifest manifest);
            var featureView = obState.ActiveView as FeatureObservationView;
            Assert.NotNull(featureView, "Invalid or no view attached to this Observable!");
            
            byte recordedStates = inventory.Features[featureView.FeatureIndex].RecordedActivationStates;
            bool enabled = (recordedStates & (1 << hourIndex)) != 0;

            FeatureInstance feature = manifest.Features[featureView.FeatureIndex];
            mobState.FeatureToggle.SetToggleState(enabled);
            mobState.FeatureToggleStyle.ReflectToggleState(mobState.FeatureToggle, feature.MapElement.ActiveStateColors.On, feature.MapElement.ActiveStateColors.Off);
            // we could not SkipCallbacks here and this could trigger the 'reveal' ...
        }
        
        public static void UpdateMeter(ObservationState obState, int hourIndex) {
            Find.State(out ManualObservationState mobState, out BuildingState buildingState, out InventoryState inv);
            var meterView = obState.ActiveView as MeterObservationView;
            Assert.NotNull(meterView, "Invalid or no view attached to this Observable!");

            RuntimeMeterState meterState = buildingState.Meters[meterView.MeterIndex];
            int level = inv.Rooms[meterState.RoomIndex].RoomLevels[hourIndex][meterState.PollutantIndex];
            UIMeterUtility.SetMeterValue(mobState.Meter, level, meterState.PollutantIndex);
        }
    }
}
