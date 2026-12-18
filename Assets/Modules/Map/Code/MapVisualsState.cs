using Airborne.Building;
using Airborne.Inventory;
using Airborne.Player;
using Airborne.Schedule;
using BeauUtil;
using FieldDay;
using FieldDay.Scenes;
using FieldDay.SharedState;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Airborne
{
    [Serializable]
    public struct FeatureIconSet
    {
        public Sprite On;
        public Sprite Off;
    }

    [Serializable]
    public struct FeatureColorSet {
        public Color32 On;
        public Color32 Off;
    }

    public struct MeterContext {
        public int PollutantIndex;
        public int RoomIndex;
        public int MeterIndex;
    }


    public class MapVisualsState : SharedStateComponent, IScenePreload
    {
        [HideInInspector] public bool VisualsNeedUpdate;

        public Dictionary<StringHash32, InteractableIcon> ObjectLookup;
        public Dictionary<StringHash32, MeterContext> MeterPollutantLookup;
        public Transform MapGroup;

        [HideInInspector] public MapRoom[] AllMapRooms;
        [HideInInspector] public MapPassage[] AllMapPassages;

        [Header("Map Movement")]
        public RectTransform MapContent;
        public RectTransform MapViewport;
        public readonly float PanSpeed = 500f;

        public IEnumerator<WorkSlicer.Result?> Preload() {
            ObjectLookup = new Dictionary<StringHash32, InteractableIcon>();
            MeterPollutantLookup = new Dictionary<StringHash32, MeterContext>();

            // populate objects from pools using building manifest and construct a lookup to map ids to visual instances
            var buildingManifest = Find.State<BuildingManifest>();
            var pools = Find.State<MapVisualsPools>();

            // find and store rooms by index
            AllMapRooms = MapGroup.GetComponentsInChildren<MapRoom>();
            foreach (var room in AllMapRooms) {
                room.RoomIndex = BuildingLookup.GetRoomIndex(buildingManifest, room.RoomName);
            }
            Array.Sort(AllMapRooms, (a, b) => a.RoomIndex.CompareTo(b.RoomIndex)); // ensures AllMapRooms indexing aligns with buildingManifest.Rooms

            // find and store map passages by index
            AllMapPassages = MapGroup.GetComponentsInChildren<MapPassage>();
            foreach(var passage in AllMapPassages) {
                passage.PassageIndex = BuildingLookup.GetPassageIndex(buildingManifest, passage.PassageName);
            }
            Array.Sort(AllMapPassages, (a, b) => a.PassageIndex.CompareTo(b.PassageIndex));

            BitSet64 passagesWithTwoIcons = default;
            for(int i = 0; i < AllMapPassages.Length - 1; i++) {
                if (AllMapPassages[i].PassageIndex == AllMapPassages[i + 1].PassageIndex) {
                    passagesWithTwoIcons.Set(AllMapPassages[i].PassageIndex);
                    i++;
                }
            }
            

            // construct a lookup of residentId to InteractableIcon, featureId to InteractableIcon, etc.
            // also include keys to the baked interactables like passageways
            // and register the appropriate page id

            // residents
            for (int i = 0; i < buildingManifest.Residents.Length; i++) {
                var newInteractable = pools.InteractableIconPools.Alloc();
                newInteractable.PageCategory = PageCategoryId.Resident;
                newInteractable.DataId = buildingManifest.ResidentNames[i];
                newInteractable.TheoryDataType = BuildingObjectType.Resident;
                newInteractable.CanInitiateDrag = true;
                ObjectLookup.Add(buildingManifest.ResidentNames[i], newInteractable);

                // init visuals
                newInteractable.PrimaryImage.sprite = buildingManifest.Residents[i].MapElement.DefaultIcon;
            }
            // features
            for (int i = 0; i < buildingManifest.Features.Length; i++) {
                var newInteractable = pools.InteractableIconPools.Alloc();
                newInteractable.PageCategory = PageCategoryId.Feature;
                newInteractable.DataId = buildingManifest.FeatureNames[i];
                newInteractable.TheoryDataType = BuildingObjectType.Feature; // TODO: include all sources
                newInteractable.CanInitiateDrag = true;
                ObjectLookup.Add(buildingManifest.FeatureNames[i], newInteractable);

                // save which room this feature goes in so that room can lay them all out
                int roomIndex = BuildingLookup.GetRoomIndex(buildingManifest, buildingManifest.Features[i].ParentRoom.Id);
                AllMapRooms[roomIndex].FeaturesToAccommodate.Add(newInteractable.DataId);
            }
            // passages
            for (int i = 0; i < AllMapPassages.Length; i++) {
                if (i >= buildingManifest.Passages.Length) { continue; } // TEMP skip until all passages are defined

                int passageIndex = AllMapPassages[i].PassageIndex;
                if (!passagesWithTwoIcons[passageIndex]) {
                    ObjectLookup.Add(buildingManifest.PassageNames[passageIndex], AllMapPassages[i].Interactable);
                } else {
                    // split name into src and target
                    StringHash32 srcId, targetId;
                    MapPassageUtility.SplitPassageIntoUniqueIds(buildingManifest, passageIndex, out srcId, out targetId);
                    if (AllMapPassages[i].IsSrc) {
                        AllMapPassages[i].Interactable.DataId = srcId;
                        ObjectLookup.Add(srcId, AllMapPassages[i].Interactable);
                    } else {
                        AllMapPassages[i].Interactable.DataId = targetId;
                        ObjectLookup.Add(targetId, AllMapPassages[i].Interactable);
                    }
                }
            }

            // Init rooms with correct names
            for (int i = 0; i < AllMapRooms.Length; i++) {
                if (i >= buildingManifest.Rooms.Length) { continue; } // TEMP skip until all rooms are defined

                AllMapRooms[i].RoomNameText.SetText(buildingManifest.Rooms[AllMapRooms[i].RoomIndex].MapElement.DisplayLabel);
                AllMapRooms[i].RoomIcon.sprite = buildingManifest.Rooms[AllMapRooms[i].RoomIndex].MapElement.DefaultIcon;

                // lay out / accommodate non-transitory objects (features)
                MapPositionUtility.LayOut(AllMapRooms[i].FeaturePositions, this, AllMapRooms[i].FeaturesToAccommodate);
            }

            VisualsNeedUpdate = true;
            return null;
        }
    }

    public static class MapVisualsUtility
    {
        public static void ClearTransientRoomVisuals(MapVisualsState visualsState, int roomIndex)
        {
            // clears data that needs to be re-imprinted each refresh
            visualsState.AllMapRooms[roomIndex].ResidentsToAccommodate.Clear();
            visualsState.AllMapRooms[roomIndex].MetersToAccommodate.Clear();
        }

        public static void RefreshRoomVisuals(MapVisualsState visualsState, InventoryState inventory, int roomIndex)
        {
            // show hidden overlay if not discovered yet
            bool isHidden = ((1 << roomIndex) & inventory.RoomsRevealedBits) == 0;
            visualsState.AllMapRooms[roomIndex].UnknownOverlayGroup.gameObject.SetActive(isHidden);

            // lay out residents this room needs to accommodate
            MapPositionUtility.LayOut(visualsState.AllMapRooms[roomIndex].ResidentPositions, visualsState, visualsState.AllMapRooms[roomIndex].ResidentsToAccommodate);

            bool anyMeters = visualsState.AllMapRooms[roomIndex].MetersToAccommodate.Count > 0;
            if (anyMeters)
            {
                // lay out meters this room needs to accommodate
                MapPositionUtility.LayOut(visualsState.AllMapRooms[roomIndex].MeterPositions, visualsState, visualsState.AllMapRooms[roomIndex].MetersToAccommodate);
            }

            // display the hidden meter icon (non-interactable) if none are placed
            visualsState.AllMapRooms[roomIndex].MissingMeterGroup.gameObject.SetActive(!anyMeters);
        }

        public static void RefreshResidentVisuals(MapVisualsState visualsState, StringHash32 residentId, ResidentTimeBlock timeBlock)
        {
            var interactable = visualsState.ObjectLookup[residentId];
            InteractableIconUtility.SetMainDisplayActive(interactable, true);
            InteractableIconUtility.SetSubDisplayActive(interactable, false);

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
                interactable.SecondaryImage.enabled = false;
            }
        }

        public static void RefreshFeatureVisuals(MapVisualsState visualsState, StringHash32 featureId, bool isEnabled, FeatureIconSet iconSet)
        {
            var interactable = visualsState.ObjectLookup[featureId];
            InteractableIconUtility.SetMainDisplayActive(interactable, true);
            InteractableIconUtility.SetSubDisplayActive(interactable, false);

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

            InteractableIconUtility.SetMainDisplayActive(interactable, true);
            InteractableIconUtility.SetSubDisplayActive(interactable, false);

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

        public static void RefreshMeterVisuals(MapVisualsState visualsState,
                                               MapVisualsPools pools,
                                               MapVisualsLookup lookup,
                                               StringHash32 meterId,
                                               int pollutantIndex,
                                               int pollutantLevel,
                                               int roomIndex,
                                               int meterIndex)
        {
            // update meter readings
            bool meterReadingAtCurrTimeExists = true; // TODO: check whether ANY reading has been collected at this hour

            if (visualsState.ObjectLookup.ContainsKey(meterId))
            {
                var interactable = visualsState.ObjectLookup[meterId];

                InteractableIconUtility.SetMainDisplayActive(interactable, false);
                InteractableIconUtility.SetSubDisplayActive(interactable, true);

                if (meterReadingAtCurrTimeExists)
                {
                    // update the pooled visual to match this time step reading
                    // Populate data and position in scene
                    PopulateMeterDisplay(interactable, lookup, visualsState, pollutantIndex, pollutantLevel, roomIndex, meterId);
                }
                else
                {
                    // clear any that exist but are unmeasured at this time step
                    pools.InteractableIconPools.Free(interactable);
                    visualsState.ObjectLookup.Remove(meterId);
                    visualsState.MeterPollutantLookup.Remove(meterId);
                }
            }
            else
            {
                // create any that are active at this time step and are not already pooled
                if (meterReadingAtCurrTimeExists)
                {
                    var newInteractable = pools.InteractableIconPools.Alloc();
                    newInteractable.TheoryDataType = BuildingObjectType.Meter;
                    visualsState.ObjectLookup.Add(meterId, newInteractable);
                    MeterContext newContext = new MeterContext();
                    newContext.PollutantIndex = pollutantIndex;
                    newContext.RoomIndex = roomIndex;
                    newContext.MeterIndex = meterIndex;
                    visualsState.MeterPollutantLookup.Add(meterId, newContext);

                    InteractableIconUtility.SetMainDisplayActive(newInteractable, false);
                    InteractableIconUtility.SetSubDisplayActive(newInteractable, true);

                    // Populate data and position in scene
                    PopulateMeterDisplay(newInteractable, lookup, visualsState, pollutantIndex, pollutantLevel, roomIndex, meterId);
                }
            }
        }

        public static void RefreshPollutantVisuals(MapVisualsState visualsState, MapVisualsLookup visualsLookup, InventoryState inventory, BuildingManifest buildingManifest, int currHour, int pollutantIndex, int pollutantLevel)
        {
            // update pollutant dispersion
            for (int i = 0; i < visualsState.AllMapRooms.Length; i++)
            {
                if (i >= buildingManifest.Rooms.Length) { continue; } // TEMP skip until all rooms are defined

                bool pollutantPresent = (inventory.Rooms[i].ObservedScanaryMask >> currHour & 1) == 1;

                if (pollutantPresent)
                {
                    visualsState.AllMapRooms[i].ConcentrationOverlayGroup.gameObject.SetActive(true);
                }
                else
                {
                    visualsState.AllMapRooms[i].ConcentrationOverlayGroup.gameObject.SetActive(false);
                }
            }
        }

        public static StringHash32 ConstructMeterId(int roomIndex, int pollutantIndex)
        {
            return "R" + roomIndex + "-P" + pollutantIndex; // R = room, P = pollutant
        }

        private static void PopulateMeterDisplay(InteractableIcon interactable, MapVisualsLookup lookup, MapVisualsState visualsState, int pollutantIndex, int pollutantLevel, int roomIndex, StringHash32 meterId)
        {
            UIMeterUtility.Populate(interactable.SubDisplay, lookup, pollutantIndex, pollutantLevel);
            visualsState.AllMapRooms[roomIndex].MetersToAccommodate.Add(meterId);
        }
    }
}
