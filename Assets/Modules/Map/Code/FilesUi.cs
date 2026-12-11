using FieldDay.UI.Widgets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FieldDay.SharedState;
using FieldDay;
using TMPro;

namespace Airborne
{
    public class FilesUi : SharedStateComponent, IRegistrationCallbacks
    {
        public GuiButton CloseBtn;
        public CanvasGroup OpenGroup;

        public InteractableIcon GoalIcon;
        public TMP_Text GoalText;

        [HideInInspector] public bool IsOpen;

        #region IRegistration
        public void OnDeregister()
        {
            CloseBtn.OnClick.RemoveListener(HandleCloseButtonClicked);
        }

        public void OnRegister()
        {
            IsOpen = false;
            CaseFilesUtility.SyncVisuals(this);
            CloseBtn.OnClick.AddListener(HandleCloseButtonClicked);

            // TODO: Init scenario goal text
        }

        #endregion // IRegistration

        #region Interactions

        private void HandleCloseButtonClicked()
        {
            IsOpen = false;
            CaseFilesUtility.SyncVisuals(this);
        }

        #endregion // Interactions
    }

    public static class CaseFilesUtility
    {
        public static void SyncVisuals(FilesUi filesCanvas)
        {
            filesCanvas.OpenGroup.alpha = filesCanvas.IsOpen ? 1 : 0;
            filesCanvas.OpenGroup.blocksRaycasts = filesCanvas.IsOpen;
            filesCanvas.OpenGroup.interactable = filesCanvas.IsOpen;
        }

        public static void Setup(FilesUi filesCanvas, string goalText, Sprite residentSprite, Sprite secondarySprite)
        {
            filesCanvas.GoalIcon.PrimaryImage.sprite = residentSprite;
            filesCanvas.GoalIcon.SecondaryImage.sprite = secondarySprite;
            filesCanvas.GoalText.SetText(goalText);
        }
    }
}
