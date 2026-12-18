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
                Assert.NotNullOrDestroyed(featureView, "Invalid or no view attached to this Observable!");
                
                featureView.FeatureIndex = featureInstance.Index;
                featureView.DataId = featureInstance.Id;
                featureView.PageCategory = PageCategoryId.Feature;
            }
            else {
                MeterInstance meter = GetComponent<MeterInstance>();
                if (meter) {
                    var meterView = Find.Any<MeterObservationView>();
                    Assert.NotNullOrDestroyed(meterView, "Invalid or no view attached to this Observable!");
                    View = meterView;

                    meterView.PageCategory = PageCategoryId.Meter;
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
                observable.TryGetComponent(out MeterInstance meter);
                meterView.MeterIndex = meter.Index;
                meterView.DataId = meter.Id;
                ObservationUtility.OpenMeterObservation(state, meterView);
            }
        }
    }
}