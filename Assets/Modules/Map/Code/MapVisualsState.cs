using Airborne.Building;
using Airborne.Pollutants;
using Airborne.Schedule;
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
            // also include keys to the baked interactables like passageways
        }
    }

    public static class MapVisualsUtility
    {
        public static void RefreshRoomVisuals(MapVisualsState visualsState, int roomIndex)
        {
            // TODO: 
            // show hidden overlay if not discovered yet
        }

        public static void RefreshResidentVisuals(MapVisualsState visualsState, StringHash32 residentId, ResidentTimeBlock timeBlock)
        {
            // TODO: 
            var interactable = visualsState.ObjectLookup[residentId];

            // update resident location
            // update resident symptoms
        }

        public static void RefreshFeatureVisuals(MapVisualsState visualsState, StringHash32 featureId, bool isEnabled)
        {
            // TODO: 
            var interactable = visualsState.ObjectLookup[featureId];

            // update features on/off
        }

        public static void RefreshPassageVisuals(MapVisualsState visualsState, StringHash32 passageId, bool isOpen)
        {
            var interactable = visualsState.ObjectLookup[passageId];

            // update passage open/closed
            var passage = interactable.GetComponent<MapPassage>();
            if (passage == null) {
                Debug.LogError("[MapVisualsUtility] Expected MapPassage component on a passage interactable, but none exists!");
                return;
            }

            var visualsLookup = Find.State<MapVisualsLookup>();

            Sprite sprite = null;
            switch (passage.PassageType)
            {
                case PassageType.Window:
                    sprite = isOpen ? visualsLookup.WindowOpen : visualsLookup.WindowClosed;
                    break;
                case PassageType.Door:
                    sprite = isOpen ? visualsLookup.DoorOpen : visualsLookup.DoorClosed;
                    break;
                case PassageType.StairsDown:
                    sprite = isOpen ? visualsLookup.StairsDownOpen : visualsLookup.StairsDownClosed;
                    break;
                case PassageType.StairsUp:
                    sprite = isOpen ? visualsLookup.StairsUpOpen : visualsLookup.StairsUpClosed;
                    break;
                case PassageType.Vent:
                    sprite = isOpen ? visualsLookup.VentOpen : visualsLookup.VentClosed;
                    break;
                default:
                    break;
            }

            interactable.PrimaryImage.sprite = sprite;
            passage.BG.sprite = isOpen ? visualsLookup.PassageBGOpen : visualsLookup.PassageBGClosed;
        }

        public static void RefreshMeterVisuals(MapVisualsState visualsState, StringHash32 meterId, int pollutantIndex, int pollutantLevel)
        {
            // TODO: 
            var interactable = visualsState.ObjectLookup[meterId];

            // update meter readings

            // clear any that exist but are unmeasured at this time step
            // create any that are active at this time step and are not already pooled
        }


        public static void RefreshPollutantVisuals(MapVisualsState visualsState, int pollutantIndex, int pollutantLevel)
        {
            // TODO: 
            // update pollutant dispersion
        }
    }
}
