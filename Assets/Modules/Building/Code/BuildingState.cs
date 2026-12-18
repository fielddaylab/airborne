using System;
using System.Text;
using Airborne.Pollutants;
using Airborne.Schedule;
using BeauUtil;
using BeauUtil.Debugger;
using FieldDay.SharedState;

namespace Airborne.Building {
    /// <summary>
    /// Tracks all state for building objects.
    /// </summary>
    public sealed class BuildingState : SharedStateComponent {
        private const byte StaticAssert_PassagesIs32 = (BuildingConsts.MaxPassages <= 32 ? 0 : -1);
        private const byte StaticAssert_MaxFeaturesIs64 = (BuildingConsts.MaxFeatures <= 64 ? 0 : -1);

        [NonSerialized] public RuntimeRoomState[] Rooms;
        [NonSerialized] public RuntimeResidentState[] Residents;
        [NonSerialized] public RuntimeResidentDialogState[] ResidentDialogues;
        [NonSerialized] public RuntimeItemState[] Items;
        [NonSerialized] public RuntimeMeterState[] Meters;
        [NonSerialized] public RuntimePlayerState Player;

        [NonSerialized] public BitSet32 EnabledPassages;
        [NonSerialized] public BitSet64 EnabledFeatures;
        [NonSerialized] public BitSet32 EnabledItems;
        [NonSerialized] public BitSet32 EnabledClues;

        [NonSerialized] public BitSet32 DisruptedClues;

        // Disruption trackers. Reset on loop start, modified by player actions.
        [NonSerialized] public BitSet32 DisruptedItems;
        [NonSerialized] public BitSet32 DisruptedResidents;
        [NonSerialized] public BitSet64 DisruptedFeatures;
        [NonSerialized] public BitSet32 DisruptedPassages;

        // Lock trackers. Reset on loop start, modified by script.
        [NonSerialized] public BitSet32 LockedFeatures;
        [NonSerialized] public BitSet32 LockedPassages;

        // Visual update queue
        [NonSerialized] public bool PauseVisualUpdates = false;
        [NonSerialized] public BitSet32 QueuedResidentVisualUpdates;
        [NonSerialized] public BitSet32 QueuedResidentAmbientUpdates;
        [NonSerialized] public BitSet32 QueuedPassageVisualUpdates;
        [NonSerialized] public BitSet64 QueuedFeatureVisualUpdates;
        [NonSerialized] public BitSet32 QueuedItemVisualUpdates;
        [NonSerialized] public BitSet32 QueuedClueVisualUpdates;
    }

    public struct RuntimeRoomState {
        public BitSet32 Residents;
        public BitSet32 Items;
    }

    public struct RuntimeResidentState {
        public byte RoomIndex;
        public byte PostIndex;
        public Symptom Symptom;
        public ResidentTimeBlockFlags Flags;
        public StringHash32 ScriptNode;
    }

    public struct RuntimePlayerState {
        public byte RoomIndex;
    }

    public struct RuntimeResidentDialogState {
        public StringBuilder AmbientText;
        public byte PollutantMask;
    }

    public struct RuntimeItemState {
        public byte RoomIndex;
        public byte PostIndex;
    }
    
    public struct RuntimeMeterState {
        public byte RoomIndex;
        public byte PostIndex;
        public byte PollutantIndex;
    }

    static public partial class BuildingUtility {
        #region Initialization

        static public void AllocateStateBuffers(BuildingState buildingState, BuildingManifestCounts objectCounts, int meterCount) {
            Assert.NotNullOrDestroyed(buildingState);
            Assert.True(buildingState.Rooms == null, "State buffers already initialized");

            buildingState.Rooms = new RuntimeRoomState[objectCounts.RoomCount];
            buildingState.Residents = new RuntimeResidentState[objectCounts.ResidentCount];
            buildingState.ResidentDialogues = new RuntimeResidentDialogState[objectCounts.ResidentCount];
            buildingState.Items = new RuntimeItemState[objectCounts.ItemCount];
            buildingState.Meters = new RuntimeMeterState[meterCount];

            for(int i = 0; i < objectCounts.ResidentCount; i++) {
                buildingState.Residents[i].RoomIndex = BuildingConsts.NullIndex;
                buildingState.ResidentDialogues[i].AmbientText = new StringBuilder(ResidentDialogueUtility.MaxDialogueTextLength);
            }

            for (int i = 0; i < objectCounts.ItemCount; i++) {
                buildingState.Items[i].RoomIndex = BuildingConsts.NullIndex;
            }

            for (int i = 0; i < meterCount; i++) {
                buildingState.Meters[i].RoomIndex = BuildingConsts.NullIndex;
            }
        }

        #endregion // Initialization

        #region Residents

        static public bool ChangeResidentRoomRegistration(BuildingState buildingState, int residentIndex, byte start, byte end) {
            if (start == end) {
                return false;
            }

            ref RuntimeResidentState residentState = ref buildingState.Residents[residentIndex];
            if (start != BuildingConsts.NullIndex) {
                buildingState.Rooms[start].Residents.Set(residentIndex, false);
            }
            if (end != BuildingConsts.NullIndex) {
                buildingState.Rooms[end].Residents.Set(residentIndex, true);
            }
            residentState.RoomIndex = end;
            return true;
        }

        #endregion // Residents

        #region Items

        /// <summary>
        /// Attempts to set an item's enabled state.
        /// </summary>
        static public bool TrySetItemEnabled(BuildingState buildingState, int itemIndex, bool enabled) {
            Assert.NotNullOrDestroyed(buildingState);

            if (buildingState.EnabledItems.IsSet(itemIndex) != enabled) {
                buildingState.EnabledItems.Set(itemIndex, enabled);
                QueueItemUpdate(buildingState, itemIndex);
                return true;
            }

            return false;
        }

        /// <summary>
        /// Has the given item been disrupted?
        /// </summary>
        static public bool IsItemDisrupted(BuildingState buildingState, int itemIndex) {
            Assert.NotNullOrDestroyed(buildingState);
            return buildingState.DisruptedItems.IsSet(itemIndex);
        }

        static private void ChangeItemRoomRegistration(BuildingState buildingState, int itemIndex, byte start, byte end) {
            if (start == end) {
                return;
            }

            ref RuntimeItemState itemState = ref buildingState.Items[itemIndex];
            if (start != BuildingConsts.NullIndex) {
                buildingState.Rooms[start].Items.Set(itemIndex, false);
            }
            if (end != BuildingConsts.NullIndex) {
                buildingState.Rooms[end].Items.Set(itemIndex, true);
            }
            itemState.RoomIndex = end;
        }

        #endregion // Items

        #region Clues

        /// <summary>
        /// Attempts to set a clue's enabled state.
        /// </summary>
        static public bool TrySetClueEnabled(BuildingState buildingState, int clueIndex, bool enabled) {
            Assert.NotNullOrDestroyed(buildingState);

            if (buildingState.EnabledClues.IsSet(clueIndex) != enabled) {
                buildingState.EnabledClues.Set(clueIndex, enabled);
                QueueClueUpdate(buildingState, clueIndex);
                return true;
            }

            return false;
        }

        /// <summary>
        /// Has the given clue been disrupted?
        /// </summary>
        static public bool IsClueDisrupted(BuildingState buildingState, int clueIndex) {
            Assert.NotNullOrDestroyed(buildingState);

            return buildingState.DisruptedClues.IsSet(clueIndex);
        }

        #endregion // Clues

        #region Visual Update Queues

        /// <summary>
        /// Queues a resident to have its visual state updated.
        /// </summary>
        static public void QueueResidentUpdate(BuildingState buildingState, int residentIndex) {
            Assert.NotNullOrDestroyed(buildingState);

            buildingState.QueuedResidentVisualUpdates.Set(residentIndex);
        }

        /// <summary>
        /// Queues a resident to have its ambient state refreshed.
        /// </summary>
        static public void QueueResidentAmbientRefresh(BuildingState buildingState, int residentIndex) {
            Assert.NotNullOrDestroyed(buildingState);

            buildingState.QueuedResidentAmbientUpdates.Set(residentIndex);
        }

        /// <summary>
        /// Queues a feature to have its visual state updated.
        /// </summary>
        static public void QueueFeatureUpdate(BuildingState buildingState, int featureIndex) {
            Assert.NotNullOrDestroyed(buildingState);

            buildingState.QueuedFeatureVisualUpdates.Set(featureIndex);
        }

        /// <summary>
        /// Queues a passage to have its visual state updated.
        /// </summary>
        static public void QueuePassageUpdate(BuildingState buildingState, int passageIndex) {
            Assert.NotNullOrDestroyed(buildingState);

            buildingState.QueuedPassageVisualUpdates.Set(passageIndex);
        }

        /// <summary>
        /// Queues an item to have its visual state updated.
        /// </summary>
        static public void QueueItemUpdate(BuildingState buildingState, int itemIndex) {
            Assert.NotNullOrDestroyed(buildingState);

            buildingState.QueuedItemVisualUpdates.Set(itemIndex);
        }

        /// <summary>
        /// Queues a clue to have its visual state updated.
        /// </summary>
        static public void QueueClueUpdate(BuildingState buildingState, int clueIndex) {
            Assert.NotNullOrDestroyed(buildingState);

            buildingState.QueuedClueVisualUpdates.Set(clueIndex);
        }

        #endregion // Visual Update Queues

        #region Visual Updates

        static public void UpdateResidentVisuals(Resident instance, RuntimeResidentState state, BuildingManifest manifest) {
            if ((state.Flags & ResidentTimeBlockFlags.Hidden) != 0) {
                instance.gameObject.SetActive(false);
            } else {
                instance.gameObject.SetActive(true);

                BuildingUtility.SnapObjectToPost(instance.transform, manifest, state.RoomIndex, state.PostIndex, out ActionPost post);
                // TODO: query post to determine pose, facing, etc
            }
        }

        static public void UpdateFeatureVisuals(FeatureInstance instance, bool isEnabled, BuildingManifest manifest) {
            
        }

        static public void UpdatePassageVisuals(PassageInstance instance, bool isEnabled, BuildingManifest manifest) {

        }

        static public void UpdateItemVisuals(ItemInstance instance, bool isEnabled, RuntimeItemState itemState, BuildingManifest manifest) {
            // TODO: Implement
        }

        static public void UpdateClueVisuals(ClueInstance instance, bool isEnabled, BuildingManifest manifest) {
            // TODO: Implement
        }

        #endregion // Visual Updates
    }
}