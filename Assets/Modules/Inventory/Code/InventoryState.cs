using Airborne.Building;
using Airborne.Pollutants;
using Airborne.Schedule;
using BeauUtil;
using BeauUtil.Debugger;
using FieldDay;
using FieldDay.Data;
using FieldDay.SharedState;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace Airborne.Inventory {
    public sealed class InventoryState : SharedStateComponent, IByteSerializable {
        // asserts for items and clues counts
        private const byte StaticAssert_RoomsIs16 = (BuildingConsts.MaxRooms <= 16 ? 0 : -1);
        private const byte StaticAssert_ItemsIs32 = (BuildingConsts.MaxItems <= 32 ? 0 : -1);
        private const byte StaticAssert_CluesIs32 = (BuildingConsts.MaxClues <= 32 ? 0 : -1);

        [NonSerialized] public RoomInventory[] Rooms;
        [NonSerialized] public ResidentInventory[] Residents;
        [NonSerialized] public FeatureInventory[] Features;

        [NonSerialized] public ushort RoomsRevealedBits;
        [NonSerialized] public ushort ResidentsRevealedBits;
        [NonSerialized] public BitSet32 PassagesRevealedBits;

        [NonSerialized] public BitSet64 FeaturesObserved;
        [NonSerialized] public BitSet32 ItemsCollected;
        [NonSerialized] public BitSet32 CluesCollected;

        [NonSerialized] public MeterPlacementRecord[] Meters;
        [NonSerialized] public int MetersUsed;

        [NonSerialized] public InventoryDirtyFlags DirtyBits;

        public const int Version = 1;

        void IByteReadable.ReadFrom(ref ByteReader reader) {
            int version = 0;
            reader.Read(ref version);
        }

        void IByteWritable.WriteTo(ref ByteWriter writer) {
            writer.Write(Version);
        }
    }

    public struct ResidentInventory {
        public byte ObservedPositionMask;
        public byte ObservedSymptomOrDialogueMask;
    }

    public struct FeatureInventory {
        public byte RecordedActivationStates;
    }

    public unsafe struct RoomInventory {
        public RecordedRoomLevels RoomLevels;
        public byte ObservedScanaryMask;
    }

    public struct MeterPlacementRecord {
        public byte RoomIndex;
        public byte PostIndex;
        public byte PollutantIndex;
    }

    [Flags]
    public enum InventoryDirtyFlags {
        Items = 0x01,
        Clues = 0x02,
        Rooms = 0x04,
        Residents = 0x10,
        Passages = 0x20,
        Features = 0x40,
        RoomPollutants = 0x80,
        Meters = 0x100
    }

    static public partial class InventoryUtility {
        #region Initialization

        /// <summary>
        /// Allocates buffers for the player's inventory state.
        /// </summary>
        static public void AllocateBuffers(InventoryState inv, BuildingManifestCounts counts, int maxMeters) {
            Assert.NotNullOrDestroyed(inv);
            Assert.True(inv.Rooms == null, "Inventory state already allocated");

            inv.Rooms = new RoomInventory[counts.RoomCount];
            inv.Residents = new ResidentInventory[counts.ResidentCount];
            inv.Features = new FeatureInventory[counts.FeatureCount];
            inv.Meters = new MeterPlacementRecord[maxMeters];

            inv.RoomsRevealedBits = 0;
            inv.ItemsCollected = default;
            inv.CluesCollected = default;
        }

        #endregion // Initialization

        #region Items

        /// <summary>
        /// Returns if the player has a certain item in their inventory.
        /// </summary>
        static public bool HasItem(InventoryState inv, int itemIndex) {
            Assert.NotNullOrDestroyed(inv);
            Assert.True(itemIndex >= 0 && itemIndex < BuildingConsts.MaxItems, "Index {0} out of range");

            return inv.ItemsCollected.IsSet(itemIndex);
        }

        /// <summary>
        /// Adds an item to the player's inventory.
        /// </summary>
        static public bool AddItem(InventoryState inv, int itemIndex) {
            Assert.NotNullOrDestroyed(inv);
            Assert.True(itemIndex >= 0 && itemIndex < BuildingConsts.MaxItems, "Index {0} out of range");

            if (!inv.ItemsCollected.IsSet(itemIndex)) {
                inv.ItemsCollected.Set(itemIndex);
                inv.DirtyBits |= InventoryDirtyFlags.Items;
                return true;
            }

            return false;
        }

        /// <summary>
        /// Removes an item from the player's inventory.
        /// </summary>
        static public bool RemoveItem(InventoryState inv, int itemIndex) {
            Assert.NotNullOrDestroyed(inv);
            Assert.True(itemIndex >= 0 && itemIndex < BuildingConsts.MaxItems, "Index {0} out of range");

            if (inv.ItemsCollected.IsSet(itemIndex)) {
                inv.ItemsCollected.Unset(itemIndex);
                inv.DirtyBits |= InventoryDirtyFlags.Items;
                return true;
            }

            return false;
        }

        /// <summary>
        /// Clears the player's inventory of items.
        /// </summary>
        static public void ClearItems(InventoryState inv) {
            Assert.NotNullOrDestroyed(inv);

            if (!inv.ItemsCollected.IsEmpty) {
                inv.ItemsCollected.Clear();
                inv.DirtyBits |= InventoryDirtyFlags.Items;
            }
        }

        #endregion // Items

        #region Pollutants

        public static void GatherObservedSymptoms(InventoryState inv, out SymptomMask minorMask, out SymptomMask majorMask)
        {
            Find.State(out BuildingManifest manifest);
            Find.State(out ActorScheduler scheduler);

            minorMask = majorMask = default;

            // for each resident
            for (int r = 0; r < manifest.Residents.Length; r++)
            {
                var residentObservedMask = inv.Residents[r].ObservedSymptomOrDialogueMask;

                for (int h = 0; h < BuildingConsts.MaxHours; h++)
                {
                    bool observedAtHour = (residentObservedMask & (1 << h)) != 0;

                    // if resident observed at that hour, find the symptom at that hour
                    if (observedAtHour)
                    {
                        var symptom = scheduler.DefaultResidentTimelines[r][h].Symptom;
                        if (symptom.Type != SymptomType.None)
                        {
                            // check if symptom at hour in default schedule is major or minor, then update relevant mask
                            if (symptom.Severity == SymptomSeverity.Minor)
                            {
                                minorMask |= (SymptomMask)(1u << (int)symptom.Type);
                            }
                            else
                            {
                                majorMask |= (SymptomMask)(1u << (int)symptom.Type);
                            }
                        }
                    }
                }
            }

        }

        #endregion // Pollutants
    }
}