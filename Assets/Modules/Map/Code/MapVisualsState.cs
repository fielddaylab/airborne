using Airborne.Building;
using Airborne.Pollutants;
using BeauUtil;
using FieldDay;
using FieldDay.SharedState;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Airborne
{
    public class MapVisualsState : SharedStateComponent, IRegistrationCallbacks
    {
        [HideInInspector] public bool VisualsNeedUpdate;

        public Dictionary<StringHash32, InteractableIcon> ObjectLookup;

        public void OnDeregister()
        {
        }

        public void OnRegister()
        {
            ObjectLookup = new Dictionary<StringHash32, InteractableIcon>();

            // TODO: populate objects from pools using building manifest and construct a lookup to map ids to visual instances
            // construct a lookup of residentId to InteractableIcon, featureId to InteractableIcon, etc.
        }
    }

    public static class MapVisualsUtility
    {
        public static void RefreshRoomVisuals(MapVisualsState visualsState, int roomIndex)
        {
            // TODO: 
        }

        public static void RefreshResidentVisuals(MapVisualsState visualsState, StringHash32 residentId)
        {
            // TODO: 
            var interactable = visualsState.ObjectLookup[residentId];

            // update resident location
            // update resident symptoms
        }

        public static void RefreshFeatureVisuals(MapVisualsState visualsState, StringHash32 featureId)
        {
            // TODO: 
            var interactable = visualsState.ObjectLookup[featureId];

            // update features on/off
        }

        public static void RefreshPassageVisuals(MapVisualsState visualsState, StringHash32 passageId)
        {
            // TODO: 
            var interactable = visualsState.ObjectLookup[passageId];

            // update passage open/closed
        }

        public static void RefreshMeterVisuals(MapVisualsState visualsState, StringHash32 meterId)
        {
            // TODO: 
            var interactable = visualsState.ObjectLookup[meterId];

            // update meter readings

            // clear any that exist but are unmeasured at this time step
            // create any that are active at this time step and are not already pooled
        }


        public static void RefreshPollutantVisuals(MapVisualsState visualsState, int pollutantIndex)
        {
            // TODO: 
            // update pollutant dispersion
        }
    }
}
