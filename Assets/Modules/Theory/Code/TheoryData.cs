#if (UNITY_EDITOR && !IGNORE_UNITY_EDITOR) || DEVELOPMENT_BUILD
#define DEVELOPMENT
#endif // (UNITY_EDITOR && !IGNORE_UNITY_EDITOR) || DEVELOPMENT_BUILD

using Airborne.Building;
using Airborne.Inventory;
using Airborne.Schedule;
using BeauUtil;
using BeauUtil.Debugger;
using FieldDay;
using FieldDay.Collections;
using FieldDay.SharedState;
using System;

namespace Airborne.Theory {
    static public class TheoryConsts {
        public const int MaxQuestions = 4;
        public const int MaxEvidenceSlots = 3;
    }
    
    /// <summary>
    /// Packed set of question responses.
    /// </summary>
    public unsafe struct TheoryQuestionData {
        public fixed ushort PackedSlots[TheoryConsts.MaxEvidenceSlots];

        public unsafe ref TheoryEvidence this[int index] {
            get {
                Assert.True(index >= 0 && index < TheoryConsts.MaxEvidenceSlots);
                return ref Unsafe.FastCast<ushort, TheoryEvidence>(ref PackedSlots[index]);
            }
        }
    }

    /// <summary>
    /// Chunk of evidence, used to answer theory questions.
    /// </summary>
    public readonly struct TheoryEvidence {
        private readonly ushort m_PackedValues;

        private TheoryEvidence(ushort packedValues) {
            m_PackedValues = packedValues;
        }

        public BuildingObjectType Type {
            get { return (BuildingObjectType) BitPack.Unpack16(m_PackedValues, 3, 0); }
        }

        public byte ObjectIndex {
            get { return (byte) BitPack.Unpack16(m_PackedValues, 6, 3); }
        }

        public byte HourIndex {
            get { return (byte)BitPack.Unpack16(m_PackedValues, 3, 9); }
        }

        static private ushort Pack(BuildingObjectType type, int index, int hourIndex) {
            return BitPack.Combine(BitPack.Pack16((ushort)type, 3, 0),
                BitPack.Pack16((ushort)index, 6, 3),
                BitPack.Pack16((ushort)hourIndex, 3, 9));
        }

        static public TheoryEvidence Create(BuildingObjectType objectType, int objectIndex, int hourIndex) {
            if (objectType == BuildingObjectType.None) {
                return default;
            }

#if DEVELOPMENT
            Find.State(out BuildingManifest manifest, out TimeScheduler timeRange, out InventoryState inv);
            Assert.True(objectIndex >= 0, "Object index {0} out of range", objectIndex);
            Assert.True(hourIndex >= 0 && hourIndex < timeRange.HourCount, "Hour index {0} out of range", hourIndex);
            Assert.True(objectType != BuildingObjectType.Feature || objectIndex < manifest.Features.Length, "Feature index {0} out of range", objectIndex);
            Assert.True(objectType != BuildingObjectType.Meter || objectIndex < inv.MetersUsed, "Meter index {0} out of range", objectIndex);
            Assert.True(objectType != BuildingObjectType.Resident || objectIndex < manifest.Residents.Length, "Resident index {0} out of range", objectIndex);
            Assert.True(objectType != BuildingObjectType.Passage || objectIndex < manifest.Passages.Length, "Passage index {0} out of range", objectIndex);
            Assert.True(objectType != BuildingObjectType.Item && objectType != BuildingObjectType.Clue && objectType != BuildingObjectType.Room, "Object type {0} invalid for evidence piece", objectType);
#endif // DEVELOPMENT
            
            return new TheoryEvidence(Pack(objectType, objectIndex, hourIndex));
        }
    }
}