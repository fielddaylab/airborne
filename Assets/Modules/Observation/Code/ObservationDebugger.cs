using Airborne.Building;
using Airborne.Observation;
using FieldDay;
using FieldDay.Debugging;
using FieldDay.Systems;
using UnityEngine;

namespace Airborne {
    public class ObservationDebugger : SystemComponent {
        public override unsafe void RegisterSystems(ref SystemRegistrationTable ecs) {
            ecs.Register(&Update, new SysUpdate(GameLoopPhase.DebugUpdate, 0), default);
        }
        
        static private void Update(float dt) {
            if (DebugInput.IsPressed(KeyCode.F)) {
                ToggleDebugObservation();
            }
        }
        
        private static void ToggleDebugObservation() {
            var observable = Find.FirstComponent<Observable>();
            if (observable) {
                observable.OnInteract();
            }
            // else none found !
        }
    }
}