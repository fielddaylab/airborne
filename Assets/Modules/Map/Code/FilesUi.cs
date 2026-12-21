using Airborne.Building;
using Airborne.Inventory;
using Airborne.Pollutants;
using Airborne.Schedule;
using BeauUtil;
using FieldDay;
using FieldDay.Scenes;
using FieldDay.Scripting;
using FieldDay.SharedState;
using FieldDay.UI.Widgets;
using System;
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

        [NonSerialized] public bool IsOpen;
        [NonSerialized] public bool EnabledScrubbing;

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
            bool wasOpen = filesCanvas.OpenGroup.blocksRaycasts;

            filesCanvas.OpenGroup.alpha = filesCanvas.IsOpen ? 1 : 0;
            filesCanvas.OpenGroup.blocksRaycasts = filesCanvas.IsOpen;
            filesCanvas.OpenGroup.interactable = filesCanvas.IsOpen;

            Find.State(out Notebook notebook);
            Find.State(out TimeState timeState);
            Find.State(out BuildingManifest buildingManifest);
            Find.State(out ActorScheduler actorScheduler);
            Find.State(out BuildingState buildingState);
            Find.State(out InventoryState inventory);
            Find.State(out ScrubbableTimeState scrubTimeState);
            Find.State(out MapVisualsLookup visualsLookup);
            Find.State(out MapVisualsState visualsState);

            /*
            NotebookUtility.OpenPage(notebook,
                     buildingManifest,
                     actorScheduler,
                     timeState,
                     buildingState,
                     inventory,
                     scrubTimeState,
                     visualsLookup,
                     visualsState,
                     filesCanvas,
                     PageCategoryId.Pollutant,
                     default
            );

            if (filesCanvas.IsOpen)
            {
                NotebookUtility.OpenPage(notebook,
                         buildingManifest,
                         actorScheduler,
                         timeState,
                         buildingState,
                         inventory,
                         scrubTimeState,
                         visualsLookup,
                         visualsState,
                         filesCanvas,
                         PageCategoryId.Pollutant,
                         default
                );
            }
            else
            {
                NotebookUtility.OpenPage(notebook,
                         buildingManifest,
                         actorScheduler,
                         timeState,
                         buildingState,
                         inventory,
                         scrubTimeState,
                         visualsLookup,
                         visualsState,
                         filesCanvas,
                         PageCategoryId.Goal,
                         default
                );
            }
            */

            NotebookUtility.RefreshFilesGroups(notebook, filesCanvas.IsOpen);

            // TEMP hacky :(  TODO: tell current notebook page to refresh any files-specific elements (different from OpenPage)
            if (notebook.CurrCategoryId == PageCategoryId.Pollutant)
            {
                SymptomMask minorMask, majorMask;
                InventoryUtility.GatherObservedSymptoms(inventory, out minorMask, out majorMask);
                PollutantPageUtility.UpdateObservedSymptomsVisuals(Find.State<PollutantPage>(), minorMask | majorMask, PollutantPageUtility.CountValidObservationsForCurrentPage(Find.State<PollutantPage>()));
                PollutantPageUtility.UpdateMeterPlacementVisuals(Find.State<PollutantPage>());
            }

            if (!Game.Scenes.IsMainLoading()) {
                if (filesCanvas.IsOpen != wasOpen) {
                    if (filesCanvas.IsOpen) {
                        ScriptUtility.Trigger("OnCaseFilesOpened");
                        TimeUtility.Pause(timeState, TimePauseFlags.CaseFiles);
                        if (!scrubTimeState.Scrubbing) {
                            filesCanvas.EnabledScrubbing = true;
                            TimeUtility.StartScrubbing(timeState, scrubTimeState, Find.Panel<TimelinePanel>());
                        } else {
                            filesCanvas.EnabledScrubbing = false;
                        }
                    } else {
                        ScriptUtility.Trigger("OnCaseFilesClosed");
                        TimeUtility.Resume(timeState, TimePauseFlags.CaseFiles);
                        if (filesCanvas.EnabledScrubbing) {
                            TimeUtility.EndScrubbing(timeState, scrubTimeState, Find.Panel<TimelinePanel>());
                        }
                    }
                }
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
