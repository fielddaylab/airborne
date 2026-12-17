using System.Linq;
using Airborne.Building;
using Airborne.Observation;
using FieldDay;
using FieldDay.Debugging;
using FieldDay.Systems;
using UnityEngine;

namespace Airborne {
    public class ObservationDebugger : SystemComponent {
        public override unsafe void RegisterSystems(ref SystemRegistrationTable ecs) {
            //ecs.Register(&Update, new SysUpdate(GameLoopPhase.DebugUpdate, 0), default);
        }
        
        static private void Update(float dt) {
            if (DebugInput.IsPressed(KeyCode.F)) {
                ToggleDebugFeatureObservation();
            }
            if (DebugInput.IsPressed(KeyCode.G)) {
                ToggleDebugMeterObservation();
            }
        }
        
        private static void ToggleDebugFeatureObservation() {
            var observables = Find.Components<Observable>();
            var featureOb = observables.First(o => o.GetComponent<FeatureInstance>() != null);
            if (featureOb) {
                featureOb.OnInteract();
            }
            else {
                Debug.LogWarning("No observables found!");
            }
        }
        
        private static void ToggleDebugMeterObservation() {
            var observables = Find.Components<Observable>();
            var meterOb = observables.First(o => o.GetComponent<MeterInstance>() != null);
            if (meterOb) {
                meterOb.OnInteract();
            }
            else {
                Debug.LogWarning("No observables found!");
            }
        }
    }
}