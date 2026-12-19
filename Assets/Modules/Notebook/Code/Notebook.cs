using Airborne.Building;
using Airborne.Inventory;
using Airborne.Pollutants;
using Airborne.Schedule;
using BeauPools;
using BeauUtil;
using BeauUtil.Debugger;
using FieldDay;
using FieldDay.Scenes;
using FieldDay.SharedState;
using FieldDay.UI.Widgets;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using BeauRoutine;
using System.Collections;
using Airborne.Map;
using FieldDay.UI;

namespace Airborne
{
    [PreloadOrder(6000)] // after ScenarioLoader
    public class Notebook : SharedStateComponent, IRegistrationCallbacks, IScenePreload
    {
        public InteractableIcon HeaderIcon;
        public TMP_Text PrimaryHeaderText;
        public TMP_Text SecondaryHeaderText;
        public GameObject HeaderGroup;
        public CanvasInputLayer InputLayer;

        //public GuiButton BackButton; // return back from vertical timeline page
        //public GameObject TabGroup;
        public NotebookTab[] MitigationTabs;

        [NonSerialized] public PageCategoryId DefaultPage;
        [NonSerialized] public bool IsCraftingTheory;
        [NonSerialized] public TimeLoopType LastLoopType;

        public RectTransform Rect;
        public GuiButton ToggleButton;
        public GuiButton ReturnButton;

        public VerticalTimeline VerticalTimeline;

        public Dictionary<PageCategoryId, NotebookPageConfig> PageLookup;
        [HideInInspector] public PageCategoryId CurrCategoryId;
        [HideInInspector] public StringHash32 CurrSpecifierId;

        [NonSerialized] public Routine HideShowRoutine;

        [HideInInspector] public List<VTSResidentDataDisplay> CurrResidentDataAllocations = new List<VTSResidentDataDisplay>();
        [HideInInspector] public List<VTSFeatureDataDisplay> CurrFeatureDataAllocations = new List<VTSFeatureDataDisplay>();
        [HideInInspector] public List<VTSMeterDataDisplay> CurrMeterDataAllocations = new List<VTSMeterDataDisplay>();

        #region IRegistration

        public void OnDeregister()
        {
            foreach(NotebookTab tab in MitigationTabs)
            {
                tab.ClickGroup.OnClick.RemoveAllListeners();
            }
            ToggleButton.OnClick.RemoveListener(HandleToggleClick);
            ReturnButton.OnClick.RemoveAllListeners();
        }

        public void OnRegister()
        {
           NotebookUtility.InitPageLookup(this);
           foreach(NotebookTab tab in MitigationTabs)
           {
                tab.ClickGroup.OnClick.AddListener(() => HandleMitigationTabClick(tab));
                tab.TabContent.SetActive(false);
           }
           //MitigationTabs[0].TabContent.SetActive(true);
           
            Assert.NotNull(ToggleButton);
            ToggleButton.OnClick.AddListener(HandleToggleClick);
            ReturnButton.OnClick.AddListener(NotebookUtility.HandleReturnClicked);

        }

        public IEnumerator<WorkSlicer.Result?> Preload()
        {
            NotebookUtility.OpenDefaultPage();
            NotebookUtility.SetNotebookVisibility(this, false, false, true);

            yield return null;
        }

        #endregion // IRegistration

        private void HandleMitigationTabClick(NotebookTab tab)
        {
            foreach (NotebookTab notebookTab in MitigationTabs)
            {
                if (notebookTab == tab)
                {
                    notebookTab.TabContent.gameObject.SetActive(true);
                    break;
                }
                else
                {
                    notebookTab.TabContent.gameObject.SetActive(false);
                }
            }
        }
        
        private void HandleToggleClick()
        {
            NotebookUtility.ToggleNotebookVisibility(this);
        }
    }

    public static class NotebookUtility
    {
        public static void InitPageLookup(Notebook notebook)
        {
            if (notebook.PageLookup != null) { return; }
            notebook.PageLookup = new Dictionary<PageCategoryId, NotebookPageConfig>();
            var pageConfigs = notebook.GetComponentsInChildren<NotebookPageConfig>(true);

            for (int i = 0; i < pageConfigs.Length; i++)
            {
                if (notebook.PageLookup.ContainsKey(pageConfigs[i].PageCategoryId))
                {
                    Debug.LogError("[Notebook] Duplicate page ID on page " + pageConfigs[i].gameObject.name + "! Page IDs must be unique.");
                }
                else
                {
                    notebook.PageLookup.Add(pageConfigs[i].PageCategoryId, pageConfigs[i]);
                }
            }
        }

        public static void ToggleNotebookVisibility(Notebook notebook)
        {
            bool isShowing = notebook.ToggleButton.GetToggleState();
            SetNotebookVisibility(notebook, !isShowing, true, false);
        }

        public static void SetNotebookVisibility(Notebook notebook, bool makeVisible, bool fromClick, bool instant)
        {
            if (!fromClick)
            {
                notebook.ToggleButton.SetToggleState(makeVisible);
            }
            float x = makeVisible ? -8f: 200f;

            var config = Find.GlobalAsset<NotebookUiConfig>();
            notebook.ToggleButton.ImageGraphic.sprite = makeVisible ? config.ToggleOn : config.ToggleOff;

            notebook.InputLayer.SetInputOverride(makeVisible ? null : false);

            if (instant) {
                notebook.Rect.anchoredPosition = new Vector2(x, notebook.Rect.anchoredPosition.y);
                notebook.HideShowRoutine.Stop();
                notebook.ToggleButton.Interactable = true;
            } else {
                notebook.ToggleButton.Interactable = false;
                notebook.HideShowRoutine.Replace(notebook, SlideTo(notebook, new Vector2(x, 0), 0.2f));
            }
        }

        private static IEnumerator SlideTo(Notebook notebook, Vector2 targetPos, float duration)
        {
            yield return notebook.Rect.AnchorPosTo(targetPos, duration).Ease(Curve.Smooth);
            notebook.ToggleButton.Interactable = true;
        }

        public static void HandleReturnClicked()
        {
            OpenDefaultPage();
        }

        public static void OpenPage(Notebook notebook,
                                    BuildingManifest buildingManifest,
                                    ActorScheduler actorScheduler,
                                    TimeState timeState,
                                    BuildingState buildingState,
                                    InventoryState inventory,
                                    ScrubbableTimeState scrubTimeState,
                                    MapVisualsLookup visualsLookup,
                                    MapVisualsState visualsState,
                                    FilesUi filesCanvas,
                                    PageCategoryId pageCategoryId,
                                    StringHash32 specifierId)
        {
# region MERGED LOGIC FROM DisplayPage()
            if (!notebook.PageLookup.TryGetValue(pageCategoryId, out var config))
            {
                Debug.LogError("[Notebook] No page config for " + pageCategoryId);
                return;
            }

            foreach (var kvp in notebook.PageLookup)
            {
                if (kvp.Value.Visuals != null)
                {
                    kvp.Value.Visuals.SetActive(kvp.Key == pageCategoryId);
                }
            }

            if (pageCategoryId == PageCategoryId.Pollutant)
            {
                PollutantPage page = config.GetComponentInChildren<PollutantPage>(true);

                if (page != null)
                {
                    page.gameObject.SetActive(true);
                    PollutantPageUtility.InitPollutantPage(page);
                }
                else
                {
                    Debug.LogError("[Notebook] Pollutant page config is missing a PollutantPage component.");
                }
            }

            NotebookPageFlags flags = config.Flags;

            VerticalTimelineUtility.SetVisible(notebook.VerticalTimeline, (flags & NotebookPageFlags.Timeline) != 0);
            bool isMitigation = timeState.LoopType == TimeLoopType.Mitigation;
            notebook.HeaderGroup.SetActive(!isMitigation && pageCategoryId != PageCategoryId.Pollutant);
# endregion // MERGED LOGIC

            if (!specifierId.IsEmpty && specifierId.Equals(notebook.CurrSpecifierId)) { return; } // page is already open
            if (pageCategoryId == PageCategoryId.None) { return; } // no page associated with interactable

            var pageConfig = notebook.PageLookup[pageCategoryId];

            // TODO: lookup Notebook header for asset
            // -- TEMP --
            NotebookHeader headerData = new NotebookHeader();
            headerData.Sprite = null;
            headerData.PrimaryHeader = pageConfig.PrimaryHeader;
            headerData.SecondaryHeader = pageConfig.SecondaryHeader;

            MapElementDescriptor headerElement = null;

            switch (pageCategoryId) {
                case PageCategoryId.Resident: {
                    Resident resident = BuildingLookup.GetResidentInstance(buildingManifest, BuildingLookup.GetResidentIndex(buildingManifest, specifierId));
                    headerElement = resident.MapElement;
                    break;
                }
                case PageCategoryId.Feature: {
                    FeatureInstance feature = BuildingLookup.GetFeatureInstance(buildingManifest, BuildingLookup.GetFeatureIndex(buildingManifest, specifierId));
                    headerElement = feature.MapElement;
                    break;
                }
            }

            if (headerElement != null) {
                headerData.Sprite = headerElement.DefaultIcon;
                headerData.PrimaryHeader = headerElement.DisplayLabel;
            }

            // -- /TEMP --

            // populate header
            notebook.HeaderIcon.SecondaryImage.enabled = false;
            notebook.HeaderIcon.PrimaryImage.sprite = headerData.Sprite;
            notebook.PrimaryHeaderText.SetText(headerData.PrimaryHeader);
            notebook.SecondaryHeaderText.SetText(headerData.SecondaryHeader);

            // TEMP  TODO: load dynamically per scenario
            if (pageCategoryId == PageCategoryId.Theory)
            {
                // Init theory claim text
                // -- TEMP --
                StringHash32 residentId = "Grandma";
                int residentIndex = BuildingLookup.GetResidentIndex(buildingManifest, residentId);
                notebook.HeaderIcon.PrimaryImage.sprite = buildingManifest.Residents[residentIndex].MapElement.DefaultIcon;
                var symptomVisualsConfig = Find.GlobalAsset<SymptomVisualsConfig>();
                var symptomVisualsEntry = symptomVisualsConfig.GetEntry(SymptomType.Fainting);
                notebook.HeaderIcon.SecondaryImage.sprite = symptomVisualsEntry.Icon;
                notebook.HeaderIcon.SecondaryImage.enabled = true;
                // -- /TEMP --
            }

            // populate timeline
            if ((pageConfig.Flags & NotebookPageFlags.Timeline) != 0)
            {
                var dataPools = Find.State<VTSDataPools>();

                // clear existing pool allocations if any exist and are not the same category
                if (notebook.CurrResidentDataAllocations.Count != 0
                    && notebook.CurrCategoryId != pageCategoryId)
                {
                    VTSDataPoolsUtility.ClearResidentPoolAllocs(dataPools, notebook);
                }
                else if (notebook.CurrFeatureDataAllocations.Count != 0
                    && notebook.CurrCategoryId != pageCategoryId)
                {
                    VTSDataPoolsUtility.ClearFeaturePoolAllocs(dataPools, notebook);
                }
                else if (notebook.CurrMeterDataAllocations.Count != 0
                    && notebook.CurrCategoryId != pageCategoryId)
                {
                    VTSDataPoolsUtility.ClearMeterPoolAllocs(dataPools, notebook);
                }

                // create new pool allocations if not the same category
                if (notebook.CurrCategoryId != pageCategoryId)
                {
                    // create new allocations of the correct category
                    VTSDataPoolsUtility.CreatePoolAllocs(dataPools, notebook, pageCategoryId);
                }
            }

            notebook.CurrCategoryId = pageCategoryId;
            notebook.CurrSpecifierId = specifierId;

            if ((pageConfig.Flags & NotebookPageFlags.Timeline) != 0)
            {
                RefreshTimeline();
            }

            VerticalTimelineUtility.SetVisible(notebook.VerticalTimeline, (pageConfig.Flags & NotebookPageFlags.Timeline) != 0);

            bool onHomePage = GetDefaultPage(notebook, notebook.LastLoopType) == notebook.CurrCategoryId;
            notebook.ReturnButton.gameObject.SetActive(!onHomePage);

            NotebookUtility.SetNotebookVisibility(notebook, true, false, false);
            NotebookUtility.RefreshFilesGroups(notebook, filesCanvas.IsOpen);
        }

        public static PageCategoryId GetDefaultPage(Notebook notebook, TimeLoopType loopType)
        {
            switch (loopType)
            {
                case TimeLoopType.Investigation:
                    return  notebook.IsCraftingTheory ? PageCategoryId.Theory : PageCategoryId.Pollutant;
                case TimeLoopType.Mitigation:
                    return PageCategoryId.Goal;
                default:
                    Debug.LogError("[Notebook] Invalid loop type: " + loopType);
                    return PageCategoryId.None;
            }
        }

        public static void RefreshFilesGroups(Notebook notebook, bool filesOpen)
        {
            if (!notebook.PageLookup.ContainsKey(notebook.CurrCategoryId)) { return; }
            var pageConfig = notebook.PageLookup[notebook.CurrCategoryId];

            if (pageConfig.FilesGroup != null)
            {
                pageConfig.FilesGroup.alpha = filesOpen ? 1 : 0;
                pageConfig.FilesGroup.blocksRaycasts = filesOpen;
                pageConfig.FilesGroup.interactable = filesOpen;
            }

            if (pageConfig.WorldGroup != null) {
                pageConfig.WorldGroup.alpha = !filesOpen ? 1 : 0;
                pageConfig.WorldGroup.blocksRaycasts = !filesOpen;
                pageConfig.WorldGroup.interactable = !filesOpen;
            }
        }

        public static void OpenDefaultPage()
        {
            Find.State(out Notebook notebook);
            Find.State(out TimeState timeState);
            Find.State(out BuildingManifest buildingManifest);
            Find.State(out ActorScheduler actorScheduler);
            Find.State(out BuildingState buildingState);
            Find.State(out InventoryState inventory);
            Find.State(out ScrubbableTimeState scrubTimeState);
            Find.State(out MapVisualsLookup visualsLookup);
            Find.State(out MapVisualsState visualsState);
            Find.State(out FilesUi filesCanvas);

            notebook.DefaultPage = GetDefaultPage(notebook, notebook.LastLoopType);
            OpenPage(notebook,
                     buildingManifest,
                     actorScheduler,
                     timeState,
                     buildingState,
                     inventory,
                     scrubTimeState,
                     visualsLookup,
                     visualsState,
                     filesCanvas,
                     notebook.DefaultPage,
                     default
            );

            notebook.CurrSpecifierId = default;
            notebook.CurrCategoryId = notebook.DefaultPage;

            notebook.ReturnButton.gameObject.SetActive(false);
        }

        public static void RefreshTimeline()
        {
            Find.State(out Notebook notebook);
            Find.State(out BuildingManifest buildingManifest);
            Find.State(out ActorScheduler actorScheduler);
            Find.State(out InventoryState inventory);
            Find.State(out MapVisualsLookup visualsLookup);
            Find.State(out MapVisualsState visualsState);

            // populate the allocations with relevant data
            for (int i = 0; i < notebook.VerticalTimeline.Slots.Length; i++)
            {
                var slot = notebook.VerticalTimeline.Slots[i];

                // TODO: reset bg based on inventory state

                // reset data based on page flags
                if (notebook.CurrCategoryId == PageCategoryId.Resident)
                {
                    // get data from specifierId lookup
                    int residentIndex = BuildingLookup.GetResidentIndex(buildingManifest, notebook.CurrSpecifierId);
                    ResidentTimeBlock residentTimeBlock = actorScheduler.DefaultResidentTimelines[residentIndex][i];
                    VTSResidentData residentData = default;
                    residentData.ResidentId = BuildingLookup.GetResidentId(buildingManifest, residentIndex);
                    residentData.RoomIndex = residentTimeBlock.RoomIndex;
                    residentData.HasObservedResident = (inventory.Residents[residentIndex].ObservedPositionMask & (1 << i)) != 0;
                    residentData.HasObservedSymptom = (inventory.Residents[residentIndex].ObservedSymptomOrDialogueMask & (1 << i)) != 0;
                    residentData.Symptom = residentTimeBlock.Symptom;
                    residentData.ScriptNode = residentTimeBlock.ScriptNode;
                    TimelineSlotUtility.PopulateResidentData(slot, notebook.CurrResidentDataAllocations[i], residentData, residentIndex, i);
                }
                else if (notebook.CurrCategoryId == PageCategoryId.Feature)
                {
                    // get data from specifierId lookup
                    int featureIndex = BuildingLookup.GetFeatureIndex(buildingManifest, notebook.CurrSpecifierId);
                    var feature = buildingManifest.Features[featureIndex];
                    VTSFeatureData featureData = new VTSFeatureData();
                    featureData.FeatureId = notebook.CurrSpecifierId;
                    featureData.IsEnabled = (inventory.Features[featureIndex].RecordedActivationStates & (1 << i)) != 0;
                    featureData.RoomIndex = BuildingLookup.GetRoomIndex(buildingManifest, feature.ParentRoom.Id);
                    featureData.IsHiddenOrNotDefined = !inventory.FeaturesObserved[featureIndex];
                    TimelineSlotUtility.PopulateFeatureData(slot, notebook.CurrFeatureDataAllocations[i], featureData);
                }
                else if (notebook.CurrCategoryId == PageCategoryId.Meter)
                {
                    // get data from specifierId lookup
                    VTSMeterData meterData = new VTSMeterData();
                    meterData.MeterId = notebook.CurrSpecifierId;
                    Find.State(out BuildingState buildingState);
                    int meterIndex = BuildingLookup.GetMeterIndex(buildingManifest, meterData.MeterId);
                    meterData.RoomIndex = buildingState.Meters[meterIndex].RoomIndex;
                    RecordedRoomLevels roomLevels = inventory.Rooms[meterData.RoomIndex].RoomLevels;
                    var currRoomLevel = roomLevels[i];
                    meterData.Measurement = currRoomLevel[buildingState.Meters[meterIndex].PollutantIndex];
                    meterData.Color = MapVisualsLookupUtility.GetColorFromPollutantIndex(visualsLookup, buildingState.Meters[meterIndex].PollutantIndex);
                    // meterData.IsHiddenOrNotDefined = false; // TODO

                    TimelineSlotUtility.PopulateMeterData(slot, notebook.CurrMeterDataAllocations[i], meterData);
                }
            }
        }
        
        #region Observation Logging
        public static void UpdateFeatureVTS(StringHash32 featureId, bool newLog, int hourIndex) {
            Find.State(out Notebook notebook);
            TimelineSlotUtility.UpdateFeatureToggle(featureId, notebook.CurrFeatureDataAllocations[hourIndex], newLog);
        }
        
        public static void TryRevealFeatureVTS(int hourIndex) {
            Find.State(out Notebook notebook);
            var slot = notebook.VerticalTimeline.Slots[hourIndex];
            TimelineSlotUtility.SetDisplayVisibleCommon(slot, notebook.CurrFeatureDataAllocations[hourIndex], true);
        }
        
        public static void UpdateMeterVTS(StringHash32 meterId, int newLog, int hourIndex) {
            Find.State(out Notebook notebook);
            TimelineSlotUtility.UpdateMeter(meterId, notebook.CurrMeterDataAllocations[hourIndex], newLog);
        }
        
        public static void TryRevealMeterVTS(int hourIndex) {
            Find.State(out Notebook notebook);
            var slot = notebook.VerticalTimeline.Slots[hourIndex];
            TimelineSlotUtility.SetDisplayVisibleCommon(slot, notebook.CurrMeterDataAllocations[hourIndex], true);
        }
        #endregion
    }
}
