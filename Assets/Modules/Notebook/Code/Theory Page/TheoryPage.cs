using Airborne.Theory;
using FieldDay;
using FieldDay.SharedState;
using FieldDay.UI.Widgets;
using System;
using System.Collections;
using System.Collections.Generic;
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
    }

    public class TheoryPage : SharedStateComponent, IRegistrationCallbacks
    {
        [NonSerialized] public TheoryVisualUpdateFlags UpdateFlags;

        public CanvasGroup EvidenceGroup;

        public CanvasGroup DiscardGroup;
        public GuiButton DiscardBtn;
        public GuiButton ConfirmDiscardBtn;
        public GuiButton CancelDiscardBtn;

        public void OnDeregister()
        {
        }

        public void OnRegister()
        {
            DiscardBtn.OnClick.AddListener(TheoryPageUtility.HandleDiscardBtnClicked);
            ConfirmDiscardBtn.OnClick.AddListener(TheoryPageUtility.HandleConfirmDiscardBtnClicked);
            CancelDiscardBtn.OnClick.AddListener(TheoryPageUtility.HandleCancelDiscardBtnClicked);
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

            theoryPage.DiscardGroup.alpha = 0;
            theoryPage.DiscardGroup.blocksRaycasts = false;
            theoryPage.DiscardGroup.interactable = false;

            // actually discard theory data and refresh visuals
            var theoryState = Find.State<TheoryState>();
            theoryState.SelectedPollutantIndex = -1;
            theoryState.SelectedSourceIndex = -1;
            theoryState.ConfirmedTheoryQuestionsMask = 0;
            for (int i = 0; i < theoryState.TheoryQuestions.Length; i++)
            {
                for (int j = 0; j < TheoryConsts.MaxEvidenceSlots; j++)
                {
                    theoryState.TheoryQuestions[i][j] = TheoryEvidence.Create(Building.BuildingObjectType.None, -1, -1);
                }
            }
            theoryState.SelectedQuestionIndex = 0;

            theoryPage.UpdateFlags |= TheoryVisualUpdateFlags.Pollutant | TheoryVisualUpdateFlags.Source | TheoryVisualUpdateFlags.Evidence;
        }

        public static void HandleCancelDiscardBtnClicked()
        {
            TheoryPage theoryPage = Find.State<TheoryPage>();

            theoryPage.DiscardGroup.alpha = 0;
            theoryPage.DiscardGroup.blocksRaycasts = false;
            theoryPage.DiscardGroup.interactable = false;
        }
    }
}
