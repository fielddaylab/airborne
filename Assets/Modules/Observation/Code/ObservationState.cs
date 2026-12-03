using System;
using Airborne.Building;
using BeauUtil;
using FieldDay;
using FieldDay.SharedState;

namespace Airborne.Observation {
    public class ObservationState : SharedStateComponent {
        [NonSerialized] public ObservationView ActiveView;
    }
    
    public static class ObservationUtility {
        public static void SetAndEnableObservation(ObservationState obState, ObservationView view, StringHash32 featureName) {
            // will also need an identifier for the observable and how to grab on/off data from it
            
            obState.ActiveView = view;
            SetObservationEnabledState(view, featureName);
            // todo: enable scrubbable timeline
            // todo: enable vertical timeline of observed object
            // todo: how does this view update with time? (register to an event?)
            obState.ActiveView.OpenView();
        }
        
        public static void SetObservationEnabledState(ObservationView view, StringHash32 featureName) {
            Find.State(out BuildingManifest manifest, out BuildingState state);
            int featureIndex = BuildingLookup.GetFeatureIndex(manifest, featureName);
            if (state.EnabledFeatures.IsSet(featureIndex)) {
                view.SetEnabledView();
            }
            else {
                view.SetDisabledView();
            }
        }
    }
    
    
}