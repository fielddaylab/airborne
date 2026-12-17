using System;
using UnityEngine;
using Airborne.Building;
using FieldDay.SharedState;
using BeauUtil;
using Airborne.Pollutants;
using BeauUtil.Debugger;
using FieldDay.Data;
using FieldDay;
using Leaf.Runtime;
using Airborne.Schedule;

namespace Airborne.Inventory {
    static public class InventoryScript {

        #region Seen

        [LeafMember("HasSeenRoom")]
        static public bool HasSeenRoom(StringHash32 roomName) {
            Find.State(out InventoryState inventory, out BuildingManifest manifest);
            int roomIndex = BuildingLookup.GetRoomIndex(manifest, roomName);

            return (inventory.RoomsRevealedBits & (1u << roomIndex)) != 0;
        }

        [LeafMember("HasSeenRoomAtHour")]
        static public bool HasSeenRoomAtHour(StringHash32 roomName, int clockHour) {
            Find.State(out InventoryState inventory, out BuildingManifest manifest, out TimeScheduler time);
            int roomIndex = BuildingLookup.GetRoomIndex(manifest, roomName);
            int hourIndex = TimeUtility.GetHourIndex(time, clockHour);

            return (inventory.Rooms[roomIndex].ObservedScanaryMask & (1 << hourIndex)) != 0;
        }

        [LeafMember("HasSeenResident")]
        static public bool HasSeenResident(StringHash32 residentName) {
            Find.State(out InventoryState inventory, out BuildingManifest manifest);
            int residentIndex = BuildingLookup.GetResidentIndex(manifest, residentName);

            return (inventory.ResidentsRevealedBits & (1u << residentIndex)) != 0;
        }

        [LeafMember("HasSeenResidentAtHour")]
        static public bool HasSeenResidentAtHour(StringHash32 residentName, int clockHour) {
            Find.State(out InventoryState inventory, out BuildingManifest manifest, out TimeScheduler time);
            int residentIndex = BuildingLookup.GetResidentIndex(manifest, residentName);
            int hourIndex = TimeUtility.GetHourIndex(time, clockHour);

            return (inventory.Residents[residentIndex].ObservedPositionMask & (1 << hourIndex)) != 0;
        }

        [LeafMember("HasObservedResidentAtHour")]
        static public bool HasObservedResidentAtHour(StringHash32 residentName, int clockHour) {
            Find.State(out InventoryState inventory, out BuildingManifest manifest, out TimeScheduler time);
            int residentIndex = BuildingLookup.GetResidentIndex(manifest, residentName);
            int hourIndex = TimeUtility.GetHourIndex(time, clockHour);

            return (inventory.Residents[residentIndex].ObservedSymptomOrDialogueMask & (1 << hourIndex)) != 0;
        }

        [LeafMember("HasSeenPassage")]
        static public bool HasSeenPassage(StringHash32 passageName) {
            Find.State(out InventoryState inventory, out BuildingManifest manifest);
            int passageIndex = BuildingLookup.GetPassageIndex(manifest, passageName);

            return inventory.PassagesRevealedBits.IsSet(passageIndex);
        }

        #endregion // Seen

        #region Features

        [LeafMember("HasObservedFeature")]
        static public bool HasObservedFeature(StringHash32 featureName) {
            Find.State(out InventoryState inventory, out BuildingManifest manifest);
            int featureIndex = BuildingLookup.GetFeatureIndex(manifest, featureName);

            return inventory.FeaturesObserved.IsSet(featureIndex);
        }

        #endregion // Features
    }
}