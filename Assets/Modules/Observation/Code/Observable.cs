using System.Collections.Generic;
using Airborne.Building;
using BeauUtil;
using FieldDay;
using FieldDay.Components;
using FieldDay.Scenes;

namespace Airborne.Observation {
    public class Observable : BatchedComponent, IScenePreload {
        public ObservationView View;
        public StringHash32 FeatureName;
        
        public IEnumerator<WorkSlicer.Result?> Preload() {
            FeatureInstance featureInstance = GetComponent<FeatureInstance>();
            if (featureInstance) FeatureName = featureInstance.Id;
            return null;
        }
        
        // todo: on interact, enable this view
        public void OnInteract() {
            // todo: I don't think this should be in a state...
            Find.State(out ObservationState state);
            ObservationUtility.SetAndEnableObservation(state, View, FeatureName);
        }
    }
}