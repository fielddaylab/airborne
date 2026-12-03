using System;
using System.Collections.Generic;
using Airborne.Inventory;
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
        static public StringHash32 GetCurrentResidentRoomId(StringHash32 residentName) {
            Find.State(out BuildingManifest manifest, out BuildingState state);

            int residentIndex = BuildingLookup.GetResidentIndex(manifest, residentName);

            RuntimeResidentState resState = state.Residents[residentIndex];
            if ((resState.Flags & ResidentTimeBlockFlags.Hidden) != 0 | resState.RoomIndex == BuildingConsts.NullIndex) {
                return default;
            }
            return BuildingLookup.GetRoomId(manifest, resState.RoomIndex);
        }

        [LeafMember("GetResidentPost")]
        static public StringHash32 GetCurrentResidentPostId(StringHash32 residentName) {
            Find.State(out BuildingManifest manifest, out BuildingState state);

            int residentIndex = BuildingLookup.GetResidentIndex(manifest, residentName);

            RuntimeResidentState resState = state.Residents[residentIndex];
            if ((resState.Flags & ResidentTimeBlockFlags.Hidden) != 0 | resState.RoomIndex == BuildingConsts.NullIndex) {
                return default;
            }

            RoomInstance instance = BuildingLookup.GetRoomInstance(manifest, resState.RoomIndex);
            return BuildingLookup.GetPostName(instance, resState.PostIndex);
        }

        [LeafMember("GetResidentSymptomType")]
        static public StringHash32 GetCurrentResidentSymptomType(StringHash32 residentName) {
            Find.State(out BuildingManifest manifest, out BuildingState state);

            int residentIndex = BuildingLookup.GetResidentIndex(manifest, residentName);

            RuntimeResidentState resState = state.Residents[residentIndex];
            if ((resState.Flags & ResidentTimeBlockFlags.Hidden) != 0 | resState.RoomIndex == BuildingConsts.NullIndex) {
                return default;
            }

            return Symptom.GetScriptName(resState.Symptom.Type);
        }

        [LeafMember("GetResidentSymptomSeverity")]
        static public StringHash32 GetCurrentResidentSymptomSeverity(StringHash32 residentName) {
            Find.State(out BuildingManifest manifest, out BuildingState state);

            int residentIndex = BuildingLookup.GetResidentIndex(manifest, residentName);

            RuntimeResidentState resState = state.Residents[residentIndex];
            if ((resState.Flags & ResidentTimeBlockFlags.Hidden) != 0 | resState.RoomIndex == BuildingConsts.NullIndex) {
                return default;
            }

            return Symptom.GetScriptName(resState.Symptom.Severity);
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
        static public bool IsFeatureEnabled(StringHash32 featureName) {
            Find.State(out BuildingManifest manifest, out BuildingState state);

            int featureIndex = BuildingLookup.GetFeatureIndex(manifest, featureName);
            return state.EnabledFeatures.IsSet(featureIndex);
        }

        #endregion // Features

        #region Passages

        [LeafMember("IsPassageEnabled")]
        static public bool IsPassageEnabled(StringHash32 passageName) {
            Find.State(out BuildingManifest manifest, out BuildingState state);

            int passageIndex = BuildingLookup.GetPassageIndex(manifest, passageName);
            return state.EnabledPassages.IsSet(passageIndex);
        }

        #endregion // Passages

        #region Items

        [LeafMember("IsItemEnabled")]
        static public bool IsItemEnabled(StringHash32 itemName) {
            Find.State(out BuildingManifest manifest, out BuildingState state);

            int itemIndex = BuildingLookup.GetItemIndex(manifest, itemName);
            return state.EnabledItems.IsSet(itemIndex);
        }

        [LeafMember("SetItemEnabled")]
        static public bool SetItemEnabled(StringHash32 itemName, bool enabled) {
            Find.State(out BuildingManifest manifest, out BuildingState state, out TimeState timeState);

            int itemIndex = BuildingLookup.GetItemIndex(manifest, itemName);
            if (BuildingUtility.IsItemDisrupted(state, itemIndex)) {
                return false;
            }

            return BuildingUtility.TrySetItemEnabled(state, itemIndex, enabled);
        }

        [LeafMember("SetItemLocation")]
        static public void SetItemLocation(StringHash32 itemName, StringHash32 roomName, StringHash32 postName) {
            Find.State(out BuildingManifest manifest, out BuildingState state, out TimeState timeState);

            int itemIndex = BuildingLookup.GetItemIndex(manifest, itemName);
            if (BuildingUtility.IsItemDisrupted(state, itemIndex)) {
                return;
            }
        }

        [LeafMember("EnableItem")]
        static public bool EnableItem(StringHash32 itemName) {
            return SetItemEnabled(itemName, true);
        }

        [LeafMember("DisableItem")]
        static public bool DisableItem(StringHash32 itemName) {
            return SetItemEnabled(itemName, false);
        }

        #endregion // Items

        #region Clues

        [LeafMember("IsClueEnabled")]
        static public bool IsClueEnabled(StringHash32 clueName) {
            Find.State(out BuildingManifest manifest, out BuildingState state);

            int clueIndex = BuildingLookup.GetClueIndex(manifest, clueName);
            return state.EnabledClues.IsSet(clueIndex);
        }

        [LeafMember("SetClueEnabled")]
        static public bool SetClueEnabled(StringHash32 clueName, bool enabled) {
            Find.State(out BuildingManifest manifest, out BuildingState state, out TimeState timeState);

            int clueIndex = BuildingLookup.GetClueIndex(manifest, clueName);
            if (BuildingUtility.IsClueDisrupted(state, clueIndex)) {
                return false;
            }

            return BuildingUtility.TrySetClueEnabled(state, clueIndex, enabled);
        }

        [LeafMember("EnableClue")]
        static public bool EnableClue(StringHash32 clueName) {
            return SetClueEnabled(clueName, true);
        }

        [LeafMember("DisableClue")]
        static public bool DisableClue(StringHash32 clueName) {
            return SetClueEnabled(clueName, false);
        }

        #endregion // Clues
    }
}