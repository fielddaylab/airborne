using System.Collections;
using System.Collections.Generic;
using Airborne.Building;
using Airborne.Inventory;
using Airborne.Schedule;
using BeauUtil;
using FieldDay;
using FieldDay.Scenes;
using FieldDay.SharedState;
using FieldDay.UI.Widgets;
using UnityEngine;

namespace Airborne.Observation {
    public class ManualObservationState : SharedStateComponent, IScenePreload {
        public GuiButton FeatureToggle;
        public GameObject MeterGO; // todo: change this to relevant type
        
        public IEnumerator<WorkSlicer.Result?> Preload() {
            FeatureToggle.OnToggleChanged.Register(OnFeatureToggle);
            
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
            mobState.MeterGO.SetActive(true);
            // todo: tbd
        }
        
        public static void DisableManualLogging(ManualObservationState mobState) {
            mobState.FeatureToggle.gameObject.SetActive(false);
            mobState.MeterGO.SetActive(false);
        }
        
        public static void ApplyFeatureLog(bool newLog) {
            // on toggle call to update data
            Find.State(out ScrubbableTimeState scrubState, out InventoryState inventory);
            Find.State(out ObservationState obState);
            
            // update data
            var currentBit = inventory.Features[obState.ActiveView.FeatureIndex].RecordedActivationStates << scrubState.CurrentHourIndex;
            if (newLog) {
                inventory.Features[obState.ActiveView.FeatureIndex].RecordedActivationStates 
                    = (byte)(currentBit | (1 << scrubState.CurrentHourIndex));
            }
            else {
                inventory.Features[obState.ActiveView.FeatureIndex].RecordedActivationStates 
                    = (byte)(currentBit & ~(1 << scrubState.CurrentHourIndex));
            }
            
            NotebookUtility.UpdateFeatureVTS(obState.ActiveView.DataId, newLog, scrubState.CurrentHourIndex);
        }
        
        public static void ApplyMeterLog(ManualObservationState mobState) {
            // on toggle call to update data
            // todo
        }
        
        public static void UpdateFeatureToggle(ObservationState obState, int hourIndex) {
            Find.State(out ManualObservationState mobState, out InventoryState inventory);
            
            var enabled = inventory.Features[obState.ActiveView.FeatureIndex].RecordedActivationStates << hourIndex == 1;
            
            mobState.FeatureToggle.SetToggleState(enabled, GuiWidgetUpdateFlags.SkipCallbacks);
            // we could not SkipCallbacks here and this could trigger the 'reveal' ...
        }
        
        public static void UpdateMeterToggle(ManualObservationState mobState) {
            // on hour change 
            // todo: rename this to make more sense
        }
    }
}
