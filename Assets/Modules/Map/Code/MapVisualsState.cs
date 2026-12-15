using Airborne.Building;
using Airborne.Inventory;
using Airborne.Schedule;
using BeauUtil;
using FieldDay;
using FieldDay.SharedState;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Airborne
{
    public struct FeatureIconSet
    {
        public Sprite On;
        public Sprite Off;
    }

    public class MapVisualsState : SharedStateComponent, IRegistrationCallbacks
    {
        [HideInInspector] public bool VisualsNeedUpdate;

        public Dictionary<StringHash32, InteractableIcon> ObjectLookup;
        public Transform MapGroup;

        [HideInInspector] public MapRoom[] AllMapRooms;
        [HideInInspector] public MapPassage[] AllMapPassages;

        [Header("Map Movement")]
        public RectTransform MapContent;
        public RectTransform MapViewport;
        public readonly float PanSpeed = 500f;

        public void OnDeregister()
        {
        }

        public void OnRegister()
        {
            ObjectLookup = new Dictionary<StringHash32, InteractableIcon>();

            // find and store rooms by index
            AllMapRooms = MapGroup.GetComponentsInChildren<MapRoom>();
            Array.Sort(AllMapRooms, (a, b) => a.RoomIndex.CompareTo(b.RoomIndex)); // ensures AllMapRooms indexing aligns with buildingManifest.Rooms

            // find and store map passages by index
            AllMapPassages = MapGroup.GetComponentsInChildren<MapPassage>();
            Array.Sort(AllMapPassages, (a, b) => a.PassageIndex.CompareTo(b.PassageIndex));

            // populate objects from pools using building manifest and construct a lookup to map ids to visual instances
            var buildingManifest = Find.State<BuildingManifest>();
            var pools = Find.State<MapVisualsPools>();

            // construct a lookup of residentId to InteractableIcon, featureId to InteractableIcon, etc.
            // also include keys to the baked interactables like passageways
            // and register the appropriate page id

            // residents
            for (int i = 0; i < buildingManifest.Residents.Length; i++)
            {
                var newInteractable = pools.InteractableIconPools.Alloc();
                newInteractable.PageCategory = PageCategoryId.Resident;
                newInteractable.DataId = buildingManifest.ResidentNames[i];
                newInteractable.CanInitiateDrag = true;
                ObjectLookup.Add(buildingManifest.ResidentNames[i], newInteractable);

                // init visuals
                newInteractable.PrimaryImage.sprite = buildingManifest.Residents[i].UIIcon;
            }
            // features
            for (int i = 0; i < buildingManifest.Features.Length; i++)
            {
                var newInteractable = pools.InteractableIconPools.Alloc();
                newInteractable.PageCategory = PageCategoryId.Feature;
                newInteractable.DataId = buildingManifest.FeatureNames[i];
                newInteractable.CanInitiateDrag = true;
                ObjectLookup.Add(buildingManifest.FeatureNames[i], newInteractable);

                // save which room this feature goes in so that room can lay them all out
                int roomIndex = BuildingLookup.GetRoomIndex(buildingManifest, buildingManifest.Features[i].ParentRoom.Id);
                AllMapRooms[roomIndex].FeaturesToAccommodate.Add(newInteractable.DataId);
            }
            // passages
            for (int i = 0; i < AllMapPassages.Length; i++)
            {
                if (i >= buildingManifest.Passages.Length) { continue; } // TEMP skip until all passages are defined

                int passageIndex = AllMapPassages[i].PassageIndex;
                if (buildingManifest.Passages[passageIndex].IsBidirectional)
                {
                    ObjectLookup.Add(buildingManifest.PassageNames[passageIndex], AllMapPassages[i].Interactable);
                }
                else
                {
                    // split name into src and target
                    StringHash32 srcId, targetId;
                    MapPassageUtility.SplitPassageIntoUniqueIds(buildingManifest, passageIndex, out srcId, out targetId);
                    if (AllMapPassages[i].IsSrc)
                    {
                        AllMapPassages[i].Interactable.DataId = srcId;
                        ObjectLookup.Add(srcId, AllMapPassages[i].Interactable);
                    }
                    else
                    {
                        AllMapPassages[i].Interactable.DataId = targetId;
                        ObjectLookup.Add(targetId, AllMapPassages[i].Interactable);
                    }
                }
            }

            // Init rooms with correct names
            for (int i = 0; i < AllMapRooms.Length; i++)
            {
                if (i >= buildingManifest.Rooms.Length) { continue; } // TEMP skip until all rooms are defined

                AllMapRooms[i].RoomNameText.SetText(buildingManifest.Rooms[AllMapRooms[i].RoomIndex].name); // TODO: is "name" of obj enough? Or do we need to encode the name in the instance?

                // lay out / accommodate non-transitory objects (features)
                MapPositionUtility.LayOut(AllMapRooms[i].FeaturePositions, this, AllMapRooms[i].FeaturesToAccommodate);
            }

            VisualsNeedUpdate = true;
        }
    }

    public static class MapVisualsUtility
    {
        public static void ClearTransientRoomVisuals(MapVisualsState visualsState, int roomIndex)
        {
            // clears data that needs to be re-imprinted each refresh
            visualsState.AllMapRooms[roomIndex].ResidentsToAccommodate.Clear();
        }

        public static void RefreshRoomVisuals(MapVisualsState visualsState, InventoryState inventory, int roomIndex)
        {
            // show hidden overlay if not discovered yet
            bool isHidden = ((1 << roomIndex) & inventory.RoomsRevealedBits) == 0;
            visualsState.AllMapRooms[roomIndex].UnknownOverlayGroup.gameObject.SetActive(isHidden);

            // lay out residents this room needs to accommodate
            MapPositionUtility.LayOut(visualsState.AllMapRooms[roomIndex].ResidentPositions, visualsState, visualsState.AllMapRooms[roomIndex].ResidentsToAccommodate);
        }

        public static void RefreshResidentVisuals(MapVisualsState visualsState, StringHash32 residentId, ResidentTimeBlock timeBlock)
        {
            var interactable = visualsState.ObjectLookup[residentId];

            // update resident location
            visualsState.AllMapRooms[timeBlock.RoomIndex].ResidentsToAccommodate.Add(residentId);

            // update resident symptoms
            if (timeBlock.Symptom.Type != Pollutants.SymptomType.None)
            {
                var symptomVisualsConfig = Find.GlobalAsset<SymptomVisualsConfig>();
                var symptomVisualsEntry = symptomVisualsConfig.GetEntry(timeBlock.Symptom.Type);
                interactable.SecondaryImage.sprite = symptomVisualsEntry.Icon;
            }
            else
            {
                interactable.SecondaryImage = null;
            }
        }

        public static void RefreshFeatureVisuals(MapVisualsState visualsState, StringHash32 featureId, bool isEnabled, FeatureIconSet iconSet)
        {
            var interactable = visualsState.ObjectLookup[featureId];

            // update features on/off
            interactable.PrimaryImage.sprite = isEnabled ? iconSet.On : iconSet.Off;

            // TODO: features don't show up on map until player has observed them
        }

        public static void RefreshPassageVisuals(MapVisualsState visualsState, StringHash32 passageId, bool isOpen)
        {
            if (!visualsState.ObjectLookup.ContainsKey(passageId))
            {
                Debug.LogWarning("[MapVisualsState] Passage in the map has no matching instance in the scene!");
                return;
            }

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
            // var interactable = visualsState.ObjectLookup[meterId];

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
