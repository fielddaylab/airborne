using Airborne.Building;
using Airborne.Scenario;
using Airborne.Theory;
using BeauRoutine;
using BeauUtil;
using FieldDay;
using FieldDay.SharedState;
using FieldDay.UI.Widgets;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;

namespace Airborne
{
    [Flags]
    public enum TheoryVisualUpdateFlags
    {
        None = 0,
        Pollutant = 1,
        Source = 1 << 1,
        Evidence = 1 << 2,
        Question = 1 << 3,
    }

    public class TheoryPage : SharedStateComponent, IRegistrationCallbacks
    {
        [NonSerialized] public TheoryVisualUpdateFlags UpdateFlags;

        public DragReceiver PollutantSlot;
        public DragReceiver SourceSlot;

        public CanvasGroup EvidenceGroup;

        public CanvasGroup DiscardGroup;
        public GuiButton DiscardBtn;
        public GuiButton ConfirmDiscardBtn;
        public GuiButton CancelDiscardBtn;

        public SimpleLayoutGroup QuestionLayout;
        public GuiButton[] QuestionSelectionBtns;

        public TMP_Text QuestionText;

        public SimpleLayoutGroup EvidenceLayout;
        public TheorySlot[] EvidenceSlots;
        public GameObject[] PlusSigns;

        public GuiButton CheckEvidenceBtn;

        public CanvasGroup YouWin;
        [NonSerialized] public Routine WinStateRoutine;

        public bool AllCorrect;

        public void OnDeregister()
        {
            DiscardBtn.OnClick.RemoveAllListeners();
            ConfirmDiscardBtn.OnClick.RemoveAllListeners();
            CancelDiscardBtn.OnClick.RemoveAllListeners();

            for (int i = 0; i < QuestionSelectionBtns.Length; i++)
            {
                int iLocal = i;
                QuestionSelectionBtns[i].OnClick.RemoveAllListeners();
            }

            CheckEvidenceBtn.OnClick.RemoveAllListeners();
        }

        public void OnRegister()
        {
            DiscardBtn.OnClick.AddListener(TheoryPageUtility.HandleDiscardBtnClicked);
            ConfirmDiscardBtn.OnClick.AddListener(TheoryPageUtility.HandleConfirmDiscardBtnClicked);
            CancelDiscardBtn.OnClick.AddListener(TheoryPageUtility.HandleCancelDiscardBtnClicked);

            for (int i = 0; i < QuestionSelectionBtns.Length; i++)
            {
                int iLocal = i;
                QuestionSelectionBtns[i].OnClick.AddListener(() => { TheoryPageUtility.HandleQuestionSelectionBtnClicked(iLocal); });
            }

            CheckEvidenceBtn.OnClick.AddListener(TheoryPageUtility.HandleCheckEvidenceClicked);

            // TEMP TODO: set accepted data type based on scenario
            SourceSlot.AcceptedDataType = BuildingObjectType.Feature; // stove is feature
        }
    }

    public static class TheoryPageUtility
    {
        public static void HandleDiscardBtnClicked()
        {
            TheoryPage theoryPage = Find.State<TheoryPage>();
            theoryPage.DiscardGroup.alpha = 1;
            theoryPage.DiscardGroup.blocksRaycasts = true;
            theoryPage.DiscardGroup.interactable = true;
        }

        public static void HandleConfirmDiscardBtnClicked()
        {
            TheoryPage theoryPage = Find.State<TheoryPage>();
            TheoryState theoryState = Find.State<TheoryState>();
            BuildingScenario scenario = Find.State<BuildingScenario>();

            theoryPage.DiscardGroup.alpha = 0;
            theoryPage.DiscardGroup.blocksRaycasts = false;
            theoryPage.DiscardGroup.interactable = false;

            // discard theory data and refresh visuals
            for (int q = 0; q < scenario.TheoryQuestions.Length; q++)
            {
                var evidenceSlots = TheoryQuestions.GetSlots(scenario.TheoryQuestions[q]);
                int numEvidenceSlots = evidenceSlots.Length;

                for (int e = 0; e < numEvidenceSlots; e++)
                {
                    TheoryCreationUtility.ClearEvidence(theoryState, scenario, q, e);
                }
            }

            theoryState.SelectedPollutantIndex = -1;
            theoryState.SelectedSourceIndex = -1;
            theoryState.ConfirmedTheoryQuestionsMask = 0;
            theoryState.SelectedQuestionIndex = 0;
            theoryState.SubmittedTheoryAnswers = new TheoryQuestionData[theoryState.TheoryQuestions.Length];

            theoryPage.UpdateFlags |= TheoryVisualUpdateFlags.Pollutant | TheoryVisualUpdateFlags.Source | TheoryVisualUpdateFlags.Evidence | TheoryVisualUpdateFlags.Question;
        }

        public static void HandleCancelDiscardBtnClicked()
        {
            TheoryPage theoryPage = Find.State<TheoryPage>();

            theoryPage.DiscardGroup.alpha = 0;
            theoryPage.DiscardGroup.blocksRaycasts = false;
            theoryPage.DiscardGroup.interactable = false;
        }

        public static void HandleQuestionSelectionBtnClicked(int index)
        {
            TheoryState theoryState = Find.State<TheoryState>();
            theoryState.SelectedQuestionIndex = index;

            TheoryPage theoryPage = Find.State<TheoryPage>();
            theoryPage.UpdateFlags |= TheoryVisualUpdateFlags.Question | TheoryVisualUpdateFlags.Evidence;
        }

        public static void HandleCheckEvidenceClicked()
        {
            var notebookVisualsConfig = Find.GlobalAsset<NotebookUiConfig>();
            TheoryPage theoryPage = Find.State<TheoryPage>();
            TheoryState theoryState = Find.State<TheoryState>();
            BuildingScenario scenario = Find.State<BuildingScenario>();
            BuildingManifest manifest = Find.State<BuildingManifest>();

            if(!TheoryCreationUtility.CanSubmit(theoryState, scenario, manifest))
            {
                return;
            }

            // check evidence
            bool allCorrect = true;

            for (int i = 0; i < scenario.TheoryQuestions.Length; i++)
            {
                bool isCorrect = TheoryUtility.CheckQuestion(theoryState, scenario, manifest, i);
                if (!isCorrect)
                {
                    allCorrect = false;
                }
            }

            theoryPage.UpdateFlags |= TheoryVisualUpdateFlags.Question | TheoryVisualUpdateFlags.Evidence;

            theoryPage.AllCorrect = allCorrect;
        }

        public static void ResetQuestionsAndEvidenceToDefault(TheoryPage theoryPage, NotebookUiConfig notebookVisualsConfig)
        {
            for (int i = 0; i < theoryPage.QuestionSelectionBtns.Length; i++)
            {
                theoryPage.QuestionSelectionBtns[i].ImageGraphic.color = notebookVisualsConfig.TheoryQuestionDefaultColor;
            }

            for (int i = 0; i < theoryPage.EvidenceSlots.Length; i++)
            {
                DragUtility.SetReceiverBGColor(theoryPage.EvidenceSlots[i].DragReceiver, notebookVisualsConfig.TheoryEvidenceSlotDefaultColor);
            }
        }

        public static void RebuildQuestionLayout(TheoryPage theoryPage, int activeQuestions)
        {
            for (int i = 0; i < theoryPage.QuestionSelectionBtns.Length; i++)
            {
                theoryPage.QuestionSelectionBtns[i].gameObject.SetActive(i < activeQuestions);
            }

            // rebuild layout with active objects
            theoryPage.QuestionLayout.RebuildLayout();
        }

        public static void RebuildEvidenceLayout(TheoryPage theoryPage, int activeEvidenceSlots)
        {
            for (int i = 0; i < theoryPage.EvidenceSlots.Length; i++)
            {
                theoryPage.EvidenceSlots[i].gameObject.SetActive(i < activeEvidenceSlots);
            }

            for (int i = 0; i < theoryPage.PlusSigns.Length; i++)
            {
                theoryPage.PlusSigns[i].SetActive(i < activeEvidenceSlots - 1);
            }

            // rebuild layout with active objects
            theoryPage.EvidenceLayout.RebuildLayout();
        }

        public static IEnumerator ShowWinningPage(TheoryPage page)
        {
            CanvasGroup winPage = page.YouWin;
            winPage.blocksRaycasts = false;
            yield return winPage.FadeTo(1, 0.2f);
            yield return 1.5f;
            yield return winPage.FadeTo(0, 0.2f);
        }
    }
}
