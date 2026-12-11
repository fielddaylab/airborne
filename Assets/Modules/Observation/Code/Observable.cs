using System.Collections.Generic;
using Airborne.Building;
using BeauUtil;
using FieldDay;
using FieldDay.Components;
using FieldDay.Scenes;

namespace Airborne.Observation {
    public class Observable : BatchedComponent, IScenePreload {
        public ObservationView View;
        
        public IEnumerator<WorkSlicer.Result?> Preload() {
            FeatureInstance featureInstance = GetComponent<FeatureInstance>();
            if (featureInstance) {
                View.FeatureIndex = featureInstance.Index;
                View.DataId = featureInstance.Id;
                View.PageCategory = PageCategoryId.Feature;
            }
            else {
                MeterInstance meter = GetComponent<MeterInstance>();
                if (meter) {
                    // todo: meter identification (index?)
                    View.PageCategory = PageCategoryId.Meter;
                }
            }
            return null;
        }
        
        // todo: on interact, enable this view
        public void OnInteract() {
            Find.State(out ObservationState state);
            // todo: feature vs meter
            ObservationUtility.OpenFeatureObservation(state, View);
        }
    }
}