
using System;
using Airborne.Building;
using Airborne.Inventory;
using Airborne.Scenario;
using Airborne.Schedule;
using BeauUtil.Debugger;

namespace Airborne.Theory {
    public static class TheoryCreationUtility {
        public static void Initialize(TheoryState theory, BuildingScenario scenario) {
            theory.SelectedPollutantIndex = -1;
            theory.SelectedSourceIndex = -1;

            int questionCount = scenario.TheoryQuestions?.Length ?? 0;
            Assert.True(questionCount <= TheoryConsts.MaxQuestions, "Too many theory questions");

            theory.TheoryQuestions = new TheoryQuestionData[questionCount];
            theory.SubmittedTheoryAnswers = new TheoryQuestionData[questionCount];
            theory.ConfirmedTheoryQuestionsMask = 0;
        }

        public static bool SelectPollutant(TheoryState theory, BuildingScenario scenario, int pollutantIndex) {
            if (pollutantIndex < 0 || pollutantIndex >= scenario.Pollutants.Length) {
                return false;
            }

            if (theory.SelectedPollutantIndex != pollutantIndex) {
                theory.SelectedPollutantIndex = pollutantIndex;
                theory.ConfirmedTheoryQuestionsMask = 0;
            }
            return true;
        }

        public static bool SelectSource(TheoryState theory, InventoryState inventory, BuildingManifest manifest, int featureIndex) {
            if (featureIndex < 0 || featureIndex >= manifest.Features.Length) {
                return false;
            }
            if (!inventory.FeaturesObserved.IsSet(featureIndex)) {
                return false;
            }

            if (theory.SelectedSourceIndex != featureIndex) {
                theory.SelectedSourceIndex = featureIndex;
                theory.ConfirmedTheoryQuestionsMask = 0;
            }
            return true;
        }

        public static bool SetEvidence(TheoryState theory, BuildingObjectType objectType, BuildingScenario scenario,
            int objectIndex, int hourIndex, int slotIndex,
            BuildingManifest manifest, InventoryState inventory, TimeScheduler timeRange) {
            if (!IsValidQuestionSlot(theory, scenario, theory.SelectedQuestionIndex, slotIndex)) {
                return false;
            }
            TheoryQuestionSlot slot = TheoryQuestions.GetSlots(scenario.TheoryQuestions[theory.SelectedQuestionIndex])[slotIndex];
            if (objectType != slot.ObjectType) {
                return false;
            }
            if (!IsValidEvidenceReference(objectType, objectIndex, hourIndex, manifest, inventory, timeRange)) {
                return false;
            }

            ref TheoryQuestionData question = ref theory.TheoryQuestions[theory.SelectedQuestionIndex];
            question[slotIndex] = TheoryEvidence.Create(objectType,objectIndex,hourIndex);
            ClearConfirmedQuestion(theory, theory.SelectedQuestionIndex);
            return true;
        }

        public static bool ClearEvidence(TheoryState theory, BuildingScenario scenario, int questionIndex, int slotIndex ) {
            if (!IsValidQuestionSlot(theory, scenario, questionIndex, slotIndex)) {
                return false;
            }

            ref TheoryQuestionData question = ref theory.TheoryQuestions[questionIndex];
            question[slotIndex] = default;
            ClearConfirmedQuestion(theory, questionIndex);
            return true;
        }

        public static bool HasCompleteEvidence(TheoryState theory, BuildingScenario scenario) {
            if (!IsInitialized(theory, scenario)) {
                return false;
            }

            for (int q = 0; q < scenario.TheoryQuestions.Length; q++) {
                TheoryQuestionSlot[] slots =
                    TheoryQuestions.GetSlots(scenario.TheoryQuestions[q]);

                ref TheoryQuestionData question =
                    ref theory.TheoryQuestions[q];

                for (int s = 0; s < slots.Length; s++) {
                    if (question[s].Type == BuildingObjectType.None) {
                        return false;
                    }
                }
            }

            return true;
        }

        /// <summary>
        /// Checks whether the theory has all required selections and all supporting evidence slots are filled
        /// </summary>
        public static bool CanSubmit(TheoryState theory, BuildingScenario scenario, BuildingManifest manifest
        ) {
            if (!IsInitialized(theory, scenario)) {
                return false;
            }

            if (theory.SelectedPollutantIndex < 0 || theory.SelectedPollutantIndex >= scenario.Pollutants.Length) {
                return false;
            }

            if (theory.SelectedSourceIndex < 0 || theory.SelectedSourceIndex >= manifest.Features.Length) {
                return false;
            }

            return HasCompleteEvidence(theory, scenario);
        }

        private static bool IsInitialized(TheoryState theory, BuildingScenario scenario) {
            return theory != null && scenario.TheoryQuestions != null && theory.TheoryQuestions != null
                && scenario.TheoryQuestions.Length == theory.TheoryQuestions.Length;
        }

        private static bool IsValidQuestionSlot(TheoryState theory, BuildingScenario scenario, int questionIndex, int slotIndex) {
            if (!IsInitialized(theory, scenario)) {
                return false;
            }
            if (questionIndex < 0 || questionIndex >= scenario.TheoryQuestions.Length) {
                return false;
            }

            TheoryQuestionSlot[] slots = TheoryQuestions.GetSlots(scenario.TheoryQuestions[questionIndex]);
            return slotIndex >= 0 && slotIndex < slots.Length;
        }


        private static bool IsValidEvidenceReference(BuildingObjectType type, int objectIndex, int hourIndex,
            BuildingManifest manifest, InventoryState inventory, TimeScheduler timeRange) {
            if ((int)type < 0 || (int)type > 7 || objectIndex < 0 || objectIndex > 63 ||
                hourIndex < 0 || hourIndex > 7 || hourIndex >= timeRange.HourCount) {
                return false;
            }

            switch (type) {
                case BuildingObjectType.Feature:
                    return objectIndex < manifest.Features.Length;
                case BuildingObjectType.Meter:
                    return objectIndex < inventory.MetersUsed;
                case BuildingObjectType.Resident:
                    return objectIndex < manifest.Residents.Length;
                case BuildingObjectType.Passage:
                    return objectIndex < manifest.Passages.Length;
                default: return false;
            }
        }

        private static void ClearConfirmedQuestion(TheoryState theory, int questionIndex) {
            byte bit = (byte)(1 << questionIndex);
            theory.ConfirmedTheoryQuestionsMask &= (byte)~bit;
        }
    }
}