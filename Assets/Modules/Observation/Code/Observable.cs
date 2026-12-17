using System.Collections.Generic;
using Airborne.Building;
using BeauUtil;
using BeauUtil.Debugger;
using FieldDay;
using FieldDay.Components;
using FieldDay.Scenes;

namespace Airborne.Observation {
    public class Observable : BatchedComponent, IScenePreload {
        public ObservationView View;
        
        public IEnumerator<WorkSlicer.Result?> Preload() {
            FeatureInstance featureInstance = GetComponent<FeatureInstance>();
            if (featureInstance) {
                var featureView = View as FeatureObservationView;
                Assert.NotNull(featureView, "Invalid or no view attached to this Observable!");
                
                featureView.FeatureIndex = featureInstance.Index;
                featureView.DataId = featureInstance.Id;
                featureView.PageCategory = PageCategoryId.Feature;
            }
            else {
                MeterInstance meter = GetComponent<MeterInstance>();
                if (meter) {
                    // todo: meter identification (index?)
                    View.PageCategory = PageCategoryId.Meter;
                    //featureView.DataId = featureInstance.Id;  ??
                    //featureView.PageCategory = PageCategoryId.Feature;
                }
            }
            return null;
        }
    }

    static public partial class ObservationUtility {
        static public void OpenObservation(Observable observable) {
            Find.State(out ObservationState state);
            if (observable.View is FeatureObservationView featureView) {
                ObservationUtility.OpenFeatureObservation(state, featureView);
            } else if (observable.View is MeterObservationView meterView) {
                ObservationUtility.OpenMeterObservation(state, meterView);
            }
        }
    }
}