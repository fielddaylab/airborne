using Airborne.Building;
using Airborne.Schedule;
using BeauUtil;
using FieldDay;
using FieldDay.Scenes;
using FieldDay.SharedState;
using FieldDay.UI.Widgets;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Airborne
{
    public class FilesUi : SharedStateComponent, IRegistrationCallbacks, IScenePreload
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
            
        }

        public IEnumerator<WorkSlicer.Result?> Preload() {
            IsOpen = false;
            CaseFilesUtility.SyncVisuals(this);
            CloseBtn.OnClick.AddListener(HandleCloseButtonClicked);

            // TODO: Init scenario goal text
            // -- TEMP --
            GoalIcon.PageCategory = PageCategoryId.Resident;
            GoalIcon.DataId = "Grandma";
            var buildingManifest = Find.State<BuildingManifest>();
            int roundyIndex = BuildingLookup.GetResidentIndex(buildingManifest, GoalIcon.DataId);
            GoalIcon.PrimaryImage.sprite = buildingManifest.Residents[roundyIndex].MapElement.DefaultIcon;
            var symptomVisualsConfig = Find.GlobalAsset<SymptomVisualsConfig>();
            var symptomVisualsEntry = symptomVisualsConfig.GetEntry(Pollutants.SymptomType.Fainting);
            GoalIcon.SecondaryImage.sprite = symptomVisualsEntry.Icon;
            GoalText.SetText("Figure out what caused <b>Grandma</b> to <b>Faint</b>.");
            // -- /TEMP --

            return null;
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

            Notebook notebook = Find.State<Notebook>();
            TimeState timeState = Find.State<TimeState>();
            NotebookUtility.DisplayPage(notebook, PageCategoryId.Pollutant, timeState);

            if (filesCanvas.IsOpen)
            {
                NotebookUtility.DisplayPage(notebook, PageCategoryId.Pollutant, timeState);
            } else
            {
                NotebookUtility.DisplayPage(notebook, PageCategoryId.Goal, timeState);
            }
        }

        public static void Setup(FilesUi filesCanvas, string goalText, Sprite residentSprite, Sprite secondarySprite)
        {
            filesCanvas.GoalIcon.PrimaryImage.sprite = residentSprite;
            filesCanvas.GoalIcon.SecondaryImage.sprite = secondarySprite;
            filesCanvas.GoalText.SetText(goalText);
        }
    }
}
