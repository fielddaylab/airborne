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
using System.Runtime.InteropServices;

namespace Airborne.Theory {
    public enum TheoryQuestionType : byte {
        PollutantWithActiveSource,
        PollutantWithMinorSymptom,
        PollutantWithMajorSymptom,
        PassageFromSourceToVictim
    }

    public readonly struct TheoryQuestionSlot {
        public readonly BuildingObjectType ObjectType;
        public readonly TheoryQuestionSlotFlags Flags;

        public TheoryQuestionSlot(BuildingObjectType objectType, TheoryQuestionSlotFlags flags) {
            ObjectType = objectType;
            Flags = flags;
        }
    }

    [Flags]
    public enum TheoryQuestionSlotFlags : ushort {
        FeatureIsSource = 0x01,
        MeterIsPositive = 0x02,
        IsConnectedToSource = 0x04,
        IsInSameRoomAsMajorSymptom = 0x08,
        HasMinorSymptom = 0x10,
        HasMajorSymptom = 0x20,
        FeatureIsActive = 0x40,
        IsInSameRoomAsSource = 0x80,
        IsConnectedToMajorSymptom = 0x100
    }

    static public class TheoryQuestions {

        static private readonly TheoryQuestionSlot PositiveMeterReading = new TheoryQuestionSlot(BuildingObjectType.Meter, TheoryQuestionSlotFlags.MeterIsPositive);
        static private readonly TheoryQuestionSlot ActiveSource = new TheoryQuestionSlot(BuildingObjectType.Feature, TheoryQuestionSlotFlags.FeatureIsSource | TheoryQuestionSlotFlags.FeatureIsActive);
        static private readonly TheoryQuestionSlot ResidentMinorSymptom = new TheoryQuestionSlot(BuildingObjectType.Resident, TheoryQuestionSlotFlags.HasMinorSymptom);
        static private readonly TheoryQuestionSlot ResidentMajorSymptom = new TheoryQuestionSlot(BuildingObjectType.Resident, TheoryQuestionSlotFlags.HasMajorSymptom);
    }
}