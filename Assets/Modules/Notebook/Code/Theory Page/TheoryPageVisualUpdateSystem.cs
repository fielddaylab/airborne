using Airborne.Building;
using Airborne.Inventory;
using Airborne.Player;
using Airborne.Pollutants;
using Airborne.Scenario;
using Airborne.Schedule;
using Airborne.Theory;
using BeauPools;
using BeauRoutine;
using FieldDay;
using FieldDay.Systems;
using System.Collections;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Airborne
{
    public class TheoryPageVisualUpdateSystem : SystemComponent
    {
        public override unsafe void RegisterSystems(ref SystemRegistrationTable ecs)
        {
            ecs.Register(&ProcessWork,
                new SysUpdate(GameLoopPhase.Update, 100),
                new SysPermissions()
                    .ReadShared<TheoryState>()
                    .ReadWriteShared<TheoryPage>()
                    .ReadShared<BuildingScenario>()
                    .ReadShared<BuildingState>()
                    .ReadShared<InventoryState>()
                    .ReadShared<BuildingManifest>()
                    .ReadShared<MapVisualsLookup>()
            );
        }

        static private void ProcessWork(float deltaTime)
        {
            Find.State(out TheoryState theoryState);
            Find.State(out TheoryPage theoryPage);
            Find.State(out BuildingScenario scenario);
            Find.State(out BuildingState buildingState);
            Find.State(out InventoryState inventory);
            Find.State(out BuildingManifest buildingManifest);
            Find.State(out MapVisualsLookup mapVisualsLookup);

            var notebookVisualsConfig = Find.GlobalAsset<NotebookUiConfig>();

            if (theoryPage.UpdateFlags == 0) { return; }

            if ((theoryPage.UpdateFlags & TheoryVisualUpdateFlags.Pollutant) != 0) {
                // refresh pollutant
                InteractableIconUtility.SetMainDisplayActive(theoryPage.PollutantSlot.Display, true, false);
                InteractableIconUtility.SetSubDisplayActive(theoryPage.PollutantSlot.Display, false);
                if (theoryState.SelectedPollutantIndex == -1) {
                    theoryPage.PollutantSlot.Display.PrimaryImage.sprite = null;
                }
                else {
                    theoryPage.PollutantSlot.Display.PrimaryImage.sprite = scenario.CachedPollutantAssets[theoryState.SelectedPollutantIndex].PollutantIcon;
                }
                theoryPage.PollutantSlot.Display.SecondaryImage.enabled = false;

                bool evidenceVisible = ReevaluateEvidenceSectionVisible(theoryState, theoryPage);
                if (evidenceVisible) {
                    theoryPage.UpdateFlags |= TheoryVisualUpdateFlags.Evidence | TheoryVisualUpdateFlags.Question;
                }
            }
            if ((theoryPage.UpdateFlags & TheoryVisualUpdateFlags.Source) != 0)
            {
                // refresh source
                InteractableIconUtility.SetMainDisplayActive(theoryPage.SourceSlot.Display, true, false);
                InteractableIconUtility.SetSubDisplayActive(theoryPage.SourceSlot.Display, false);

                if (theoryState.SelectedSourceIndex == -1)
                {
                    theoryPage.SourceSlot.Display.PrimaryImage.sprite = null;
                }
                else
                {
                    theoryPage.SourceSlot.Display.PrimaryImage.sprite = buildingManifest.Features[theoryState.SelectedSourceIndex].MapElement.DefaultIcon;
                }
                theoryPage.SourceSlot.Display.SecondaryImage.enabled = false;

                bool evidenceVisible = ReevaluateEvidenceSectionVisible(theoryState, theoryPage);

                if (evidenceVisible) {
                    theoryPage.UpdateFlags |= TheoryVisualUpdateFlags.Evidence | TheoryVisualUpdateFlags.Question;
                }
            }
            if (((theoryPage.UpdateFlags & TheoryVisualUpdateFlags.Evidence) != 0)
                && (theoryState.SelectedSourceIndex != -1)
                && (theoryState.SelectedPollutantIndex != -1))
            {
                bool confirmed = (theoryState.ConfirmedTheoryQuestionsMask & (1 << theoryState.SelectedQuestionIndex)) != 0;

                var theorySlotsData = TheoryQuestions.GetSlots(scenario.TheoryQuestions[theoryState.SelectedQuestionIndex]);

                for (int i = 0; i < theorySlotsData.Length; i++)
                {
                    if (confirmed)
                    {
                        DragUtility.SetReceiverBGColor(theoryPage.EvidenceSlots[i].DragReceiver, notebookVisualsConfig.TheoryEvidenceSlotSubmittedColor);
                    }
                    else
                    {
                        DragUtility.SetReceiverBGColor(theoryPage.EvidenceSlots[i].DragReceiver, notebookVisualsConfig.TheoryEvidenceSlotDefaultColor);
                    }

                    // fill slots according to question data
                    bool submitted = theoryState.TheoryQuestions[theoryState.SelectedQuestionIndex][i].Type != BuildingObjectType.None;
                    InteractableIconUtility.SetMainDisplayActive(theoryPage.EvidenceSlots[i].DragReceiver.Display, true);
                    InteractableIconUtility.SetSubDisplayActive(theoryPage.EvidenceSlots[i].DragReceiver.Display, false);

                    if (submitted)
                    {
                        // if an answer is submitted, populate with submitted answer
                        TheoryEvidence answer = theoryState.TheoryQuestions[theoryState.SelectedQuestionIndex][i];
                        switch (answer.Type)
                        {
                            case BuildingObjectType.Feature:
                                // load icon of feature at index
                                theoryPage.EvidenceSlots[i].DragReceiver.Display.PrimaryImage.sprite = buildingManifest.Features[answer.ObjectIndex].MapElement.DefaultIcon;
                                break;
                            case BuildingObjectType.Resident:
                                // load icon of resident at index
                                theoryPage.EvidenceSlots[i].DragReceiver.Display.PrimaryImage.sprite = buildingManifest.Residents[answer.ObjectIndex].MapElement.DefaultIcon;
                                break;
                            case BuildingObjectType.Passage:
                                // load icon of passage at index
                                theoryPage.EvidenceSlots[i].DragReceiver.Display.PrimaryImage.sprite = buildingManifest.Passages[answer.ObjectIndex].MapElement.DefaultIcon;
                                break;
                            case BuildingObjectType.Meter:
                                // load selected pollutant index into meter display with data at index
                                var meterState = buildingState.Meters[answer.ObjectIndex];
                                var room = inventory.Rooms[meterState.RoomIndex];
                                var measuredPollutantLevel = room.RoomLevels[answer.HourIndex][meterState.PollutantIndex];

                                UIMeterUtility.Populate(theoryPage.EvidenceSlots[i].DragReceiver.Display.SubDisplay, mapVisualsLookup, meterState.PollutantIndex, measuredPollutantLevel);

                                InteractableIconUtility.SetMainDisplayActive(theoryPage.EvidenceSlots[i].DragReceiver.Display, false);
                                InteractableIconUtility.SetSubDisplayActive(theoryPage.EvidenceSlots[i].DragReceiver.Display, true);
                                break;
                            default:
                                break;
                        }
                    }
                    else
                    {
                        // else populate with the default question requirements
                        if (i >= theorySlotsData.Length) { continue; }

                        TheoryQuestionSlot question = theorySlotsData[i];
                        switch (question.ObjectType)
                        {
                            case BuildingObjectType.Feature:
                                // load selected source icon
                                theoryPage.EvidenceSlots[i].DragReceiver.Display.PrimaryImage.sprite = buildingManifest.Features[theoryState.SelectedSourceIndex].MapElement.DefaultIcon;
                                break;
                            case BuildingObjectType.Resident:
                                // load default resident icon
                                theoryPage.EvidenceSlots[i].DragReceiver.Display.PrimaryImage.sprite = mapVisualsLookup.DefaultResidentIcon;
                                break;
                            case BuildingObjectType.Passage:
                                // load default passage icon
                                theoryPage.EvidenceSlots[i].DragReceiver.Display.PrimaryImage.sprite = mapVisualsLookup.DefaultPassageIcon;
                                break;
                            case BuildingObjectType.Meter:
                                // load selected pollutant index into meter display
                                int pollutantIndex = theoryState.SelectedPollutantIndex;
                                var measuredPollutantLevel = 0;

                                UIMeterUtility.Populate(theoryPage.EvidenceSlots[i].DragReceiver.Display.SubDisplay, mapVisualsLookup, theoryState.SelectedPollutantIndex, measuredPollutantLevel);

                                InteractableIconUtility.SetMainDisplayActive(theoryPage.EvidenceSlots[i].DragReceiver.Display, false);
                                InteractableIconUtility.SetSubDisplayActive(theoryPage.EvidenceSlots[i].DragReceiver.Display, true);
                                break;
                            default:
                                break;
                        }
                    }

                    theoryPage.EvidenceSlots[i].DragReceiver.Fader.alpha = submitted ? 0 : 1;
                }

                // hide/reveal game objects
                int numSlots = theorySlotsData.Length;
                TheoryPageUtility.RebuildEvidenceLayout(theoryPage, numSlots);
            }
            if ((theoryPage.UpdateFlags & TheoryVisualUpdateFlags.Question) != 0)
            {
                // refresh questions
                for (int i = 0; i < theoryPage.QuestionSelectionBtns.Length; i++)
                {
                    // check confirmed mask flags
                    bool confirmed = (theoryState.ConfirmedTheoryQuestionsMask & (1 << i)) != 0;

                    if (confirmed)
                    {
                        theoryPage.QuestionSelectionBtns[i].ImageGraphic.color = notebookVisualsConfig.TheoryQuestionSubmittedColor;
                    }
                    else
                    {
                        theoryPage.QuestionSelectionBtns[i].ImageGraphic.color = notebookVisualsConfig.TheoryQuestionDefaultColor;
                    }
                }

                if (theoryState.SelectedPollutantIndex >= 0) {

                    PollutantDefinition pollutantDef = scenario.CachedPollutantAssets[theoryState.SelectedPollutantIndex];
                    FeatureInstance feature = theoryState.SelectedSourceIndex >= 0 ? buildingManifest.Features[theoryState.SelectedSourceIndex] : null;
                    TheoryQuestionType questionType = scenario.TheoryQuestions[theoryState.SelectedQuestionIndex];

                    using (PooledStringBuilder psb = PooledStringBuilder.Create()) {
                        TheoryQuestions.FormatQuestion(psb, questionType, pollutantDef, feature);
                        theoryPage.QuestionText.SetText(psb);
                    }

                    // hide/reveal game objects
                    int numQuestions = scenario.TheoryQuestions.Length;
                    TheoryPageUtility.RebuildQuestionLayout(theoryPage, numQuestions);
                }
            }

            if (theoryPage.AllCorrect)
            {
                theoryPage.WinStateRoutine.Replace(theoryPage, TheoryPageUtility.ShowWinningPage(theoryPage));
            }

            // clear update flags
            theoryPage.UpdateFlags = 0;
        }

        private static bool ReevaluateEvidenceSectionVisible(TheoryState theoryState, TheoryPage theoryPage)
        {
            bool isVisible = theoryState.SelectedPollutantIndex != -1 && theoryState.SelectedSourceIndex != -1;

            theoryPage.EvidenceGroup.alpha = isVisible ? 1 : 0;
            theoryPage.EvidenceGroup.blocksRaycasts = isVisible;
            theoryPage.EvidenceGroup.interactable = isVisible;

            return isVisible;
        }
    }
}
