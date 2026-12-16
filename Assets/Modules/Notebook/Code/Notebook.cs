using Airborne.Building;
using Airborne.Schedule;
using BeauPools;
using BeauUtil;
using FieldDay;
using FieldDay.SharedState;
using System.Collections.Generic;
using System.Linq;
using Airborne.Inventory;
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

        }

        public void OnRegister()
        {
           NotebookUtility.InitPageLookup(this);
        }

        #endregion // IRegistration
    }

    public static class NotebookUtility
    {
        public static void InitPageLookup(Notebook notebook)
        {
            if (notebook.PageLookup != null) { return; }
            notebook.PageLookup = new Dictionary<PageCategoryId, NotebookPageConfig>();
            var pageConfigs = notebook.GetComponentsInChildren<NotebookPageConfig>();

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

            // todo: close current page
            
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
                
                Find.State(out InventoryState inventory);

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
                        featureData.IsEnabled = inventory.Features[featureIndex].RecordedActivationStates << i == 1;
                        featureData.RoomIndex = BuildingLookup.GetRoomIndex(buildingManifest, feature.ParentRoom.Id);
                        featureData.IsHiddenOrNotDefined = !inventory.FeaturesObserved[featureIndex];
                        TimelineSlotUtility.PopulateFeatureData(slot, notebook.CurrFeatureDataAllocations[i], featureData);
                    }
                    else if (pageConfig.PageCategoryId == PageCategoryId.Meter)
                    {
                        // TODO: get data from specifierId lookup
                        // -- TEMP --
                        VTSMeterData meterData = new VTSMeterData();
                        meterData.MeterId = specifierId;
                        meterData.Measurement = 0;
                        // todo: get logged meter data and load it here (and other values)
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
