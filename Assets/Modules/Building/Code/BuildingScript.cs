using System;
using System.Collections.Generic;
using Airborne.Pollutants;
using Airborne.Schedule;
using BeauUtil;
using BeauUtil.Debugger;
using FieldDay;
using FieldDay.SharedState;
using Leaf.Runtime;
using ScriptableBake;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Airborne.Building {
    static public class BuildingScript {
        #region Resident

        [LeafMember("GetResidentRoom")]
        static public StringHash32 GetCurrentResidentRoomId(StringHash32 residentId) {
            Find.State(out BuildingManifest manifest, out BuildingState state);

            int residentIndex = BuildingLookup.GetResidentIndex(manifest, residentId);

            RuntimeResidentState resState = state.Residents[residentIndex];
            if ((resState.Flags & ResidentTimeBlockFlags.Hidden) != 0 | resState.RoomIndex == BuildingConsts.NullIndex) {
                return default;
            }
            return BuildingLookup.GetRoomId(manifest, resState.RoomIndex);
        }

        [LeafMember("GetResidentPost")]
        static public StringHash32 GetCurrentResidentPostId(StringHash32 residentId) {
            Find.State(out BuildingManifest manifest, out BuildingState state);

            int residentIndex = BuildingLookup.GetResidentIndex(manifest, residentId);

            RuntimeResidentState resState = state.Residents[residentIndex];
            if ((resState.Flags & ResidentTimeBlockFlags.Hidden) != 0 | resState.RoomIndex == BuildingConsts.NullIndex) {
                return default;
            }

            RoomInstance instance = BuildingLookup.GetRoomInstance(manifest, resState.RoomIndex);
            return BuildingLookup.GetPostName(instance, resState.PostIndex);
        }

        [LeafMember("IsResidentInRoom")]
        static public bool IsResidentInRoom(StringHash32 residentName, StringHash32 roomName) {
            Find.State(out BuildingManifest manifest, out BuildingState state);

            int roomIndex = BuildingLookup.GetRoomIndex(manifest, roomName);
            int residentIndex = BuildingLookup.GetResidentIndex(manifest, residentName);

            return state.Rooms[roomIndex].Residents.IsSet(residentIndex);
        }

        [LeafMember("AreResidentsInSameRoom")]
        static public bool AreResidentsInSameRoom(StringHash32 residentNameA, StringHash32 residentNameB) {
            Find.State(out BuildingManifest manifest, out BuildingState state);

            int residentIndexA = BuildingLookup.GetResidentIndex(manifest, residentNameA);
            int residentIndexB = BuildingLookup.GetResidentIndex(manifest, residentNameB);

            return state.Residents[residentIndexA].RoomIndex == state.Residents[residentIndexB].RoomIndex;
        }

        #endregion // Resident

        #region Features

        [LeafMember("IsFeatureEnabled")]
        static public bool IsFeatureEnabled(StringHash32 featureId) {
            Find.State(out BuildingManifest manifest, out BuildingState state);

            int featureIndex = BuildingLookup.GetFeatureIndex(manifest, featureId);
            return state.EnabledFeatures.IsSet(featureIndex);
        }

        #endregion // Features

        #region Passages

        [LeafMember("IsPassageEnabled")]
        static public bool IsPassageEnabled(StringHash32 passageId) {
            Find.State(out BuildingManifest manifest, out BuildingState state);

            int passageIndex = BuildingLookup.GetPassageIndex(manifest, passageId);
            return state.EnabledPassages.IsSet(passageIndex);
        }

        #endregion // Passages

        #region Items

        #endregion // Items

        #region Clues

        #endregion // Clues
    }
}