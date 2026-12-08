using FieldDay.UI.Widgets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FieldDay.SharedState;
using FieldDay;

namespace Airborne
{
    public class FilesUi : SharedStateComponent, IRegistrationCallbacks
    {
        public GuiButton CloseBtn;
        public CanvasGroup OpenGroup;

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
    }
}
