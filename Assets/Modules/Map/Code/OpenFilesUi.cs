using FieldDay;
using FieldDay.SharedState;
using FieldDay.UI.Widgets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Airborne
{
    public class OpenFilesUi : SharedStateComponent, IRegistrationCallbacks
    {
        public GuiButton OpenFilesBtn;

        #region IRegistration

        public void OnDeregister()
        {
            OpenFilesBtn.OnClick.RemoveListener(HandleOpenFilesClicked);
        }

        public void OnRegister()
        {
            OpenFilesBtn.OnClick.AddListener(HandleOpenFilesClicked);
        }

        #endregion // IRegistration

        #region Interactions

        private void HandleOpenFilesClicked()
        {
            var files = Find.State<FilesUi>();
            files.IsOpen = true;

            CaseFilesUtility.SyncVisuals(files);
        }

        #endregion // Interactions
    }
}
