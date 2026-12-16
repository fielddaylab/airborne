using Airborne.Building;
using Airborne.Schedule;
using BeauPools;
using BeauUtil;
using FieldDay;
using FieldDay.Scenes;
using FieldDay.SharedState;
using FieldDay.UI.Widgets;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Airborne
{
    public class Notebook : SharedStateComponent, IRegistrationCallbacks
    {
        public Image HeaderIcon;
        public TMP_Text PrimaryHeaderText;
        public TMP_Text SecondaryHeaderText;
        public GameObject HeaderGroup;

        //public GuiButton BackButton; // return back from vertical timeline page
        //public GameObject TabGroup;
        public NotebookTab[] MitigationTabs;

        [NonSerialized] public PageCategoryId DefaultPage;
        [NonSerialized] public bool IsCraftingTheory;
        [NonSerialized] public TimeLoopType LastLoopType;

        public VerticalTimeline VerticalTimeline;

        public Dictionary<PageCategoryId, NotebookPageConfig> PageLookup;
        [HideInInspector] public PageCategoryId CurrCategoryId;
        [HideInInspector] public StringHash32 CurrSpecifierId;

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

        public static void OpenPage(Notebook notebook,
                                    BuildingManifest buildingManifest,
                                    ActorScheduler actorScheduler,
                                    TimeState timeState,
                                    BuildingState buildingState,
                                    PageCategoryId pageCategoryId,
                                    StringHash32 specifierId)
        {
            if (specifierId.Equals(notebook.CurrSpecifierId)) { return; } // page is already open
            if (pageCategoryId == PageCategoryId.None) { return; } // no page associated with interactable

            var pageConfig = notebook.PageLookup[pageCategoryId];

            // TODO: lookup Notebook header for asset
            // -- TEMP --
            NotebookHeader headerData = new NotebookHeader();
            headerData.Sprite = null;
            headerData.PrimaryHeader = "CO Meter";
            headerData.SecondaryHeader = "Kitchen";
            // -- /TEMP --

            // populate header
            notebook.HeaderIcon.sprite = headerData.Sprite;
            notebook.PrimaryHeaderText.SetText(headerData.PrimaryHeader);
            notebook.SecondaryHeaderText.SetText(headerData.SecondaryHeader);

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

                // populate the allocations with relevant data
                for (int i = 0; i < notebook.VerticalTimeline.Slots.Length; i++)
                {
                    var slot = notebook.VerticalTimeline.Slots[i];

                    // TODO: reset bg based on inventory state

                    // reset data based on page flags
                    if (pageConfig.PageCategoryId == PageCategoryId.Resident) 
                    {
                        // get data from specifierId lookup
                        int residentIndex = BuildingLookup.GetResidentIndex(buildingManifest, specifierId);
                        ResidentTimeBlock residentData = actorScheduler.DefaultResidentTimelines[residentIndex][timeState.CurrentHourIndex];
                        TimelineSlotUtility.PopulateResidentData(slot, notebook.CurrResidentDataAllocations[i], residentData);
                    }
                    else if (pageConfig.PageCategoryId == PageCategoryId.Feature)
                    {
                        // get data from specifierId lookup
                        int featureIndex = BuildingLookup.GetFeatureIndex(buildingManifest, specifierId);
                        var feature = buildingManifest.Features[featureIndex];
                        VTSFeatureData featureData = new VTSFeatureData();
                        featureData.FeatureId = specifierId;
                        featureData.IsEnabled = buildingState.EnabledFeatures.IsSet(featureIndex);
                        featureData.RoomIndex = BuildingLookup.GetRoomIndex(buildingManifest, feature.ParentRoom.Id);
                        featureData.IsHiddenOrNotDefined = false;
                        // TODO: set all toggles off by default, but only show blank slots the very first time opening the page
                        TimelineSlotUtility.PopulateFeatureData(slot, notebook.CurrFeatureDataAllocations[i], featureData);
                    }
                    else if (pageConfig.PageCategoryId == PageCategoryId.Meter)
                    {
                        // TODO: get data from specifierId lookup
                        // -- TEMP --
                        VTSMeterData meterData = new VTSMeterData();
                        // -- /TEMP --
                        TimelineSlotUtility.PopulateMeterData(slot, notebook.CurrMeterDataAllocations[i], meterData);
                    }

                    // TODO: reset location icons based on inventory state

                }
            }

            VerticalTimelineUtility.SetVisible(notebook.VerticalTimeline, (pageConfig.Flags & NotebookPageFlags.Timeline) != 0);
            notebook.CurrCategoryId = pageCategoryId;
            notebook.CurrSpecifierId = specifierId;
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

        public static void DisplayPage(Notebook notebook, PageCategoryId category, TimeState timeState)
        {
            if (!notebook.PageLookup.TryGetValue(category, out var config))
            {
                Debug.LogError("[Notebook] No page config for " + category);
                return;
            }

            foreach (var kvp in notebook.PageLookup)
            {
                kvp.Value.gameObject.SetActive(kvp.Key == category);
            }

            if (category == PageCategoryId.Pollutant)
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
            notebook.HeaderGroup.SetActive(!isMitigation && category != PageCategoryId.Pollutant);
            //notebook.TabGroup.SetActive(isMitigation);

            notebook.CurrCategoryId = category;
        }

        public static void OpenDefaultPage(Notebook notebook, TimeState timeState)
        {
            notebook.DefaultPage = GetDefaultPage(notebook, notebook.LastLoopType);
            DisplayPage(notebook, notebook.DefaultPage, timeState);
            notebook.CurrSpecifierId = default;
        }
    }
}
