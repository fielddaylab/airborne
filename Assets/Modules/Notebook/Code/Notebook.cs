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

        [HideInInspector] public List<VTSDataDisplayBase> CurrDataAllocations = new List<VTSDataDisplayBase>();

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
                // get relevant data pools
                var dataPools = Find.State<VTSDataPools>();
                VTSDataPoolsUtility.LookupPoolFromCategory(dataPools, pageConfig.PageCategoryId, out var dataPool);

                // clear existing pool allocations if any exist and are not the same category
                if (notebook.CurrDataAllocations.Count != 0
                    && notebook.CurrCategoryId != pageCategoryId)
                {
                    VTSDataPoolsUtility.ClearPoolAllocs(dataPools, notebook);
                }

                // create new pool allocations if not the same category
                if (notebook.CurrCategoryId != pageCategoryId)
                {
                    // create new allocations of the correct category
                    VTSDataPoolsUtility.CreatePoolAllocs(dataPools, notebook, pageCategoryId);
                }

                // populate the allocations with relevant data
                switch (pageCategoryId) {
                    case PageCategoryId.Resident:
                        for (int i = 0; i < notebook.VerticalTimeline.Slots.Length; i++) {
                            var slot = notebook.VerticalTimeline.Slots[i];
                            // TODO: reset bg based on inventory state

                            // TODO: reset data based on page flags
                            
                            // get data from specifierId lookup
                            int residentIndex = BuildingLookup.GetResidentIndex(buildingManifest, specifierId);
                            ResidentTimeBlock residentData = actorScheduler.DefaultResidentTimelines[residentIndex][timeState.CurrentHourIndex];
                            TimelineSlotUtility.PopulateResidentData(slot, notebook.CurrDataAllocations[i], residentData);
                        }
                        break;
                    
                    case PageCategoryId.Feature:
                        Find.State(out InventoryState inventory);
                        var featureIndex = BuildingLookup.GetFeatureIndex(buildingManifest, specifierId);
                        
                        // load in all time slots
                        for (int i = 0; i < notebook.VerticalTimeline.Slots.Length; i++) {
                            var slot = notebook.VerticalTimeline.Slots[i];
                            VTSFeatureData featureData = new VTSFeatureData();
                            
                            if (inventory.FeaturesObservedBits[featureIndex]) {
                                featureData.IsHiddenOrNotDefined = false;
                                featureData.IsEnabled = inventory.Features[featureIndex].RecordedActivationStates << i == 1;
                            }
                            else {
                                featureData.IsHiddenOrNotDefined = true;
                            }
                            
                            TimelineSlotUtility.PopulateFeatureData(slot, notebook.CurrDataAllocations[i], featureData);
                        }
                        
                        break;
                    
                    case PageCategoryId.Meter:
                        for (int i = 0; i < notebook.VerticalTimeline.Slots.Length; i++) {
                            var slot = notebook.VerticalTimeline.Slots[i];
                            // TODO: get data from specifierId lookup
                            // -- TEMP --
                            VTSMeterData meterData = new VTSMeterData();
                            // -- /TEMP --
                            TimelineSlotUtility.PopulateMeterData(slot, notebook.CurrDataAllocations[i], meterData);
                        }
                        
                        break;
                }
            }

            VerticalTimelineUtility.SetVisible(notebook.VerticalTimeline, (pageConfig.Flags & NotebookPageFlags.Timeline) != 0);
            notebook.CurrCategoryId = pageCategoryId;
            notebook.CurrSpecifierId = specifierId;
        }
        
        #region Observation Logging
        public static void UpdateFeatureVTS(bool newLog, int hourIndex) {
            // todo: update the hour row with new logged state
            // the data already had to be pulled before this, so instead of grabbing it again, use provided details
        }
        
        public static void TryRevealFeatureVTS(int hourIndex) {
            // todo: tbd - currently assuming if we need to reveal it will be defaulted to false (so no state provided)
        }
        #endregion
    }
}
