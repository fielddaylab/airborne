#if (UNITY_EDITOR && !IGNORE_UNITY_EDITOR) || DEVELOPMENT_BUILD
#define DEVELOPMENT
#endif // (UNITY_EDITOR && !IGNORE_UNITY_EDITOR) || DEVELOPMENT_BUILD

using Airborne.Building;
using Airborne.Inventory;
using Airborne.Pollutants;
using Airborne.Schedule;
using BeauUtil;
using BeauUtil.Debugger;
using FieldDay;
using FieldDay.Collections;
using FieldDay.SharedState;
using System;
using System.Runtime.InteropServices;
using System.Text;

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

        static private TheoryQuestionSlot[][] TheoryQuestionSlots;

        [InvokeOnBoot]
        static private void InitializeSlots() {
            var meterInSourceRoom = new TheoryQuestionSlot(BuildingObjectType.Meter,
                TheoryQuestionSlotFlags.MeterIsPositive | TheoryQuestionSlotFlags.IsInSameRoomAsSource);
            var passageFromSource = new TheoryQuestionSlot(BuildingObjectType.Passage,
                TheoryQuestionSlotFlags.IsConnectedToSource);
            var meterInSymptomRoom = new TheoryQuestionSlot(BuildingObjectType.Meter,
                TheoryQuestionSlotFlags.MeterIsPositive | TheoryQuestionSlotFlags.IsInSameRoomAsMajorSymptom);

            TheoryQuestionSlots = new TheoryQuestionSlot[][] {
                new[] { PositiveMeterReading, ActiveSource },
                new[] { PositiveMeterReading, ResidentMinorSymptom },
                new[] { PositiveMeterReading, ResidentMajorSymptom },
                new[] { meterInSourceRoom, passageFromSource, meterInSymptomRoom }
            };
        }

        public static TheoryQuestionSlot[] GetSlots(TheoryQuestionType type) {
            return TheoryQuestionSlots[(int) type];
        }

        public static void FormatQuestion(StringBuilder sb, TheoryQuestionType type, PollutantDefinition pollutant, FeatureInstance source) {
            switch (type) {
                case TheoryQuestionType.PollutantWithActiveSource:
                    sb.Append("<b>").Append(pollutant.DisplayAbbreviation).Append("<b> Present when <b>");
                    if (source) {
                        sb.Append(source.MapElement.DisplayLabel);
                    } else {
                        sb.Append("Source");
                    }
                    sb.Append("</b> active?");
                    break;
                case TheoryQuestionType.PollutantWithMinorSymptom:
                    sb.Append("<b>").Append(pollutant.DisplayAbbreviation).Append("<b> Present for <b>Minor Symptom</b>?");
                    break;
                case TheoryQuestionType.PollutantWithMajorSymptom:
                    sb.Append("<b>").Append(pollutant.DisplayAbbreviation).Append("<b> Present for <b>Major Symptom</b>?");
                    break;
                case TheoryQuestionType.PassageFromSourceToVictim:
                    sb.Append("Passage from Source to Victim?");
                    break;
            }
        }
    }
}