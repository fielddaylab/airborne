using Airborne.Building;
using Airborne.Inventory;
using Airborne.Pollutants;
using Airborne.Scenario;
using Airborne.Schedule;
using BeauUtil;
using FieldDay;

namespace Airborne.Theory {

    public static partial class TheoryUtility {
        public static bool CheckQuestion(TheoryState theory, BuildingScenario scenario, BuildingManifest manifest, int questionIndex) {
            bool correct = theory.SelectedPollutantIndex >= 0 && theory.SelectedSourceIndex >= 0;

            TheoryQuestionType type = scenario.TheoryQuestions[questionIndex];
            TheoryQuestionSlot[] slots = TheoryQuestions.GetSlots(type);
            ref TheoryQuestionData data = ref theory.TheoryQuestions[questionIndex];

            for (int i = 0; i < slots.Length && correct; i++) {
                TheoryEvidence evidence = data[i];
                correct = evidence.Type == slots[i].ObjectType && MeetsFlags(evidence, slots[i].Flags, theory, scenario, manifest);
            }

            if (correct) {
                if (type == TheoryQuestionType.PassageFromSourceToVictim) {
                    PassageInstance passage = manifest.Passages[data[1].ObjectIndex];
                    correct = Connects(passage, GetSourceRoom(theory, manifest), GetRoom(data[2], manifest));
                } else {
                    correct = data[0].HourIndex == data[1].HourIndex && GetRoom(data[0], manifest) == GetRoom(data[1], manifest);
                }
            }

            byte bit = (byte) (1 << questionIndex);
            if (correct) {
                theory.ConfirmedTheoryQuestionsMask |= bit;
            } else {
                theory.ConfirmedTheoryQuestionsMask &= (byte) ~bit;
            }
            return correct;
        }

        private static bool MeetsFlags(TheoryEvidence evidence, TheoryQuestionSlotFlags flags, TheoryState theory,
            BuildingScenario scenario, BuildingManifest manifest) {
            Find.State(out ActorScheduler scheduler, out BuildingState building);

            int index = evidence.ObjectIndex;
            int hour = evidence.HourIndex;
            StringHash32 pollutantId = scenario.Pollutants[theory.SelectedPollutantIndex];

            switch (evidence.Type) {
                case BuildingObjectType.Feature:
                    return index == theory.SelectedSourceIndex && IsSourceOf(manifest.Features[index], pollutantId)
                        && ScheduleUtility.GetFeatureEnabled(scheduler.DefaultFeatureTimelines[index], hour);

                case BuildingObjectType.Meter:
                    if (building.Meters[index].PollutantIndex != theory.SelectedPollutantIndex
                        || !TryGetMeterReading(index, hour, out int room, out int level) || level <= 0) {
                        return false;
                    }
                    if ((flags & TheoryQuestionSlotFlags.IsInSameRoomAsSource) != 0 && room != GetSourceRoom(theory, manifest)) {
                        return false;
                    }
                    return (flags & TheoryQuestionSlotFlags.IsInSameRoomAsMajorSymptom) == 0
                        || HasMajorSymptomInRoom(manifest, scheduler, room, hour, pollutantId);

                case BuildingObjectType.Resident:
                    Symptom symptom = scheduler.DefaultResidentTimelines[index][hour].Symptom;
                    SymptomSeverity needed = (flags & TheoryQuestionSlotFlags.HasMajorSymptom) != 0
                        ? SymptomSeverity.Major : SymptomSeverity.Minor;
                    return HasPollutantSymptom(symptom, pollutantId) && symptom.Severity == needed;

                case BuildingObjectType.Passage:
                    // Room connection is checked in CheckQuestion
                    return ScheduleUtility.GetPassageEnabled(scheduler.DefaultPassageTimelines[index], hour);

                default:
                    return false;
            }
        }

        private static bool HasPollutantSymptom(Symptom symptom, StringHash32 pollutantId) {
            SymptomMask mask = Find.NamedAsset<PollutantDefinition>(pollutantId).Symptoms;
            return symptom.Type != SymptomType.None && (mask & (SymptomMask) (1u << (int) symptom.Type)) != 0;
        }

        private static bool HasMajorSymptomInRoom(BuildingManifest manifest, ActorScheduler scheduler, int room, int hour, StringHash32 pollutantId) {
            for (int i = 0; i < manifest.Residents.Length; i++) {
                ResidentTimeBlock block = scheduler.DefaultResidentTimelines[i][hour];
                if (block.RoomIndex == room && block.Symptom.Severity == SymptomSeverity.Major
                    && HasPollutantSymptom(block.Symptom, pollutantId)) {
                    return true;
                }
            }
            return false;
        }

        private static int GetSourceRoom(TheoryState theory, BuildingManifest manifest) {
            return manifest.Features[theory.SelectedSourceIndex].ParentRoom.Index;
        }

        private static int GetRoom(TheoryEvidence evidence, BuildingManifest manifest) {
            int index = evidence.ObjectIndex;
            switch (evidence.Type) {
                case BuildingObjectType.Feature:
                    return manifest.Features[index].ParentRoom.Index;
                case BuildingObjectType.Resident:
                    return Find.State<ActorScheduler>().DefaultResidentTimelines[index][evidence.HourIndex].RoomIndex;
                case BuildingObjectType.Meter:
                    TryGetMeterReading(index, evidence.HourIndex, out int room, out _);
                    return room;
                default:
                    return BuildingConsts.NullIndex;
            }
        }

        private static bool Connects(PassageInstance passage, int fromRoom, int toRoom) {
            if (!passage.Source || !passage.Target) {
                return false;
            }

            int a = passage.Source.Index;
            int b = passage.Target.Index;
            return (a == fromRoom && b == toRoom) || (passage.IsBidirectional && b == fromRoom && a == toRoom);
        }

        private static bool IsSourceOf(FeatureInstance feature, StringHash32 pollutantId) {
            if ((feature.Flags & FeatureFlags.IsSource) == 0) {
                return false;
            }
            foreach (var c in feature.Contributions) {
                if (c.Pollutant == pollutantId && c.Change > 0) {
                    return true;
                }
            }
            return false;
        }

        private static bool TryGetMeterReading(int meterIndex, int hour, out int room, out int level) {
            // TODO
            Find.State(
                out BuildingState building,
                out InventoryState inventory);
            var meter = building.Meters[meterIndex];

            room = meter.RoomIndex;
            level = 0;
            if (room == BuildingConsts.NullIndex) return false;
            level = inventory.Rooms[room].RoomLevels[hour][meter.PollutantIndex];
            return true;
        }
    }
}