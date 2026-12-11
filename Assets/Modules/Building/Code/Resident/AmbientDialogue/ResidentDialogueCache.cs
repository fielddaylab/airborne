using Airborne.Pollutants;
using BeauUtil;
using BeauUtil.Debugger;
using FieldDay.Collections;
using FieldDay.SharedState;
using System;

namespace Airborne.Building {
    public sealed class ResidentDialogueCache : SharedStateComponent {
        [NonSerialized] public StringArena TextAllocator;

        [NonSerialized] public StringSlice[] StringEntries;
        [NonSerialized] public int StringCount;

        [NonSerialized] public ResidentDialogueTimeline[] ResidentTimelines;
    }

    public unsafe struct ResidentDialogueTimeline {
        public unsafe fixed ushort PackedValues[BuildingConsts.MaxHours];

        public ref ResidentDialogueEntry this[int index] {
            get {
                Assert.True(index >= 0 && index < BuildingConsts.MaxHours, "hour index out of range");
                return ref Unsafe.FastCast<ushort, ResidentDialogueEntry>(ref PackedValues[index]);
            }
        }
    }

    public readonly struct ResidentDialogueEntry {
        public readonly ushort PackedValues;

        public ResidentDialogueEntry(ushort dialogueIndex, byte pollutantMask) {
            PackedValues = BitPack.Combine(BitPack.Pack16(1, 1, 0),
                BitPack.Pack16(dialogueIndex, 11, 1),
                BitPack.Pack16(pollutantMask, 4, 12));
        }

        public bool HasDialogue {
            get { return BitPack.Unpack16(PackedValues, 1, 0) != 0; }
        }

        public ushort DialogueIndex {
            get { return BitPack.Unpack16(PackedValues, 11, 1); }
        }

        public byte PollutantMask {
            get { return (byte) BitPack.Unpack16(PackedValues, 4, 12); }
        }
    }

    static public partial class ResidentDialogueUtility {
        public const int MaxDialogueTextLength = 128;

        /// <summary>
        /// Allocates buffers for resident dialogue cache.
        /// </summary>
        static public void AllocateBuffers(ResidentDialogueCache cache, int residentCount) {
            Assert.NotNullOrDestroyed(cache);
            Assert.True(cache.TextAllocator == null, "Buffers already allocated");

            cache.TextAllocator = new StringArena(MaxDialogueTextLength * residentCount * BuildingConsts.MaxHours);
            cache.StringEntries = new StringSlice[residentCount * BuildingConsts.MaxHours];
            cache.StringCount = 0;
            cache.ResidentTimelines = new ResidentDialogueTimeline[residentCount];
        }

        /// <summary>
        /// Resets the timeline cache.
        /// </summary>
        static public void ResetCache(ResidentDialogueCache cache) {
            Assert.NotNullOrDestroyed(cache);

            cache.TextAllocator.Reset();
            cache.StringCount = 0;
            Unsafe.Clear(cache.ResidentTimelines);
        }

        /// <summary>
        /// Unpacks all resident dialogue entries from the given hour index.
        /// </summary>
        static public void UnpackFromCache(ResidentDialogueCache cache, BuildingState buildingState, int hourIndex) {
            Assert.NotNullOrDestroyed(cache);
            Assert.NotNullOrDestroyed(buildingState);
            Assert.True(hourIndex >= 0 && hourIndex < BuildingConsts.MaxHours, "hour index {0} out of range", hourIndex);
            Assert.True(cache.TextAllocator != null, "Buffers not yet allocated");

            int residentCount = buildingState.ResidentDialogues.Length;
            for(int residentIndex = 0; residentIndex < residentCount; residentIndex++) {
                ResidentDialogueEntry entry = cache.ResidentTimelines[residentIndex][hourIndex];
                ref RuntimeResidentDialogState dialogState = ref buildingState.ResidentDialogues[residentIndex];

                dialogState.AmbientText.Clear();
                dialogState.PollutantMask = 0;

                if (entry.HasDialogue) {
                    dialogState.PollutantMask = entry.PollutantMask;
                    StringSlice text = cache.StringEntries[entry.DialogueIndex];
                    dialogState.AmbientText.AppendSlice(text);
                }
            }
        }

        /// <summary>
        /// Unpacks all resident dialogue entries from the given hour index.
        /// </summary>
        static public void RecordToCache(ResidentDialogueCache cache, BuildingState buildingState, int hourIndex) {
            Assert.NotNullOrDestroyed(cache);
            Assert.NotNullOrDestroyed(buildingState);
            Assert.True(hourIndex >= 0 && hourIndex < BuildingConsts.MaxHours, "hour index {0} out of range", hourIndex);
            Assert.True(cache.TextAllocator != null, "Buffers not yet allocated");

            int residentCount = buildingState.ResidentDialogues.Length;
            for (int residentIndex = 0; residentIndex < residentCount; residentIndex++) {
                RuntimeResidentDialogState dialogState = buildingState.ResidentDialogues[residentIndex];
                ref ResidentDialogueEntry entry = ref cache.ResidentTimelines[residentIndex][hourIndex];

                if (dialogState.AmbientText.Length > 0) {
                    int textIndex = cache.StringCount++;
                    cache.StringEntries[textIndex] = cache.TextAllocator.Alloc(dialogState.AmbientText);
                    entry = new ResidentDialogueEntry((ushort)textIndex, dialogState.PollutantMask);
                } else {
                    entry = default;
                }
            }
        }
    }
}