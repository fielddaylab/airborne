using Airborne.Building;
using Airborne.Inventory;
using Airborne.Schedule;
using Airborne.Theory;
using FieldDay;
using FieldDay.Systems;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static BeauUtil.Batch;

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
            );
        }

        static private void ProcessWork(float deltaTime)
        {
            Find.State(out TheoryState theoryState);
            Find.State(out TheoryPage theoryPage);
            var notebookVisualsConfig = Find.GlobalAsset<NotebookUiConfig>();

            if (theoryPage.UpdateFlags == 0) { return; }

            if ((theoryPage.UpdateFlags & TheoryVisualUpdateFlags.Pollutant) != 0) {
                // refresh pollutant

                ReevaluateEvidenceSectionVisible(theoryState, theoryPage);
            }
            if ((theoryPage.UpdateFlags & TheoryVisualUpdateFlags.Source) != 0)
            {
                // refresh source

                ReevaluateEvidenceSectionVisible(theoryState, theoryPage);
            }
            if ((theoryPage.UpdateFlags & TheoryVisualUpdateFlags.Evidence) != 0)
            {
                // refresh evidence
                bool confirmed = ((theoryState.ConfirmedTheoryQuestionsMask >> theoryState.SelectedQuestionIndex) & 1) == 1;

                for (int i = 0; i < theoryPage.EvidenceSlots.Length; i++)
                {
                    if (confirmed)
                    {
                        DragUtility.SetReceiverBGColor(theoryPage.EvidenceSlots[i], notebookVisualsConfig.TheoryEvidenceSlotSubmittedColor);
                    }
                    else
                    {
                        DragUtility.SetReceiverBGColor(theoryPage.EvidenceSlots[i], notebookVisualsConfig.TheoryEvidenceSlotDefaultColor);
                    }
                }

                // TODO: fill slots according to question data

                // TODO: hide/reveal game objects
                int numSlots = 0;
                TheoryPageUtility.RebuildEvidenceLayout(theoryPage, numSlots);
            }
            if ((theoryPage.UpdateFlags & TheoryVisualUpdateFlags.Question) != 0)
            {
                // refresh questions
                for (int i = 0; i < theoryPage.QuestionSelectionBtns.Length; i++)
                {
                    // check confirmed mask flags
                    bool confirmed = ((theoryState.ConfirmedTheoryQuestionsMask >> i) & 1) == 1;

                    if (confirmed)
                    {
                        theoryPage.QuestionSelectionBtns[theoryState.SelectedQuestionIndex].ImageGraphic.color = notebookVisualsConfig.TheoryQuestionSubmittedColor;
                    }
                    else
                    {
                        theoryPage.QuestionSelectionBtns[theoryState.SelectedQuestionIndex].ImageGraphic.color = notebookVisualsConfig.TheoryQuestionDefaultColor;
                    }
                }

                // TODO: hide/reveal game objects
                int numQuestions = 0;
                TheoryPageUtility.RebuildQuestionLayout(theoryPage, numQuestions);
            }

            // clear update flags
            theoryPage.UpdateFlags = 0;
        }

        private static void ReevaluateEvidenceSectionVisible(TheoryState theoryState, TheoryPage theoryPage)
        {
            bool isVisible = theoryState.SelectedPollutantIndex != -1 && theoryState.SelectedSourceIndex != -1;

            theoryPage.EvidenceGroup.alpha = isVisible ? 1 : 0;
            theoryPage.EvidenceGroup.blocksRaycasts = isVisible;
            theoryPage.EvidenceGroup.interactable = isVisible;
        }
    }
}
