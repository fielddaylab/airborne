using BeauPools;
using BeauUtil;
using FieldDay;
using FieldDay.SharedState;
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

        public VerticalTimeline VerticalTimeline;

        public Dictionary<PageCategoryId, NotebookPageConfig> PageLookup;
        [HideInInspector] public PageCategoryId CurrCategoryId;
        [HideInInspector] public StringHash32 CurrSpecifierId;

        [HideInInspector] public List<VTSDataBase> CurrDataAllocations = new List<VTSDataBase>();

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

        public static void OpenPage(Notebook notebook, PageCategoryId pageCategoryId, StringHash32 specifierId)
        {
            if (specifierId.Equals(notebook.CurrSpecifierId)) { return; } // page is already open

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
                VTSDataPoolsUtility.LookupPoolFromFlags(dataPools, pageConfig.Flags, out var dataPool);

                // clear existing pool allocations if any exist and are not the same category
                if (notebook.CurrDataAllocations.Count != 0
                    && notebook.CurrCategoryId != pageCategoryId)
                {
                    SerializablePool<VTSDataBase> pool = null;
                    switch (notebook.CurrCategoryId)
                    {
                        case PageCategoryId.Resident:
                            pool = dataPools.ResidentPool;
                            break;
                        case PageCategoryId.Feature:
                            pool = dataPools.FeaturePool;
                            break;
                        case PageCategoryId.Meter:
                            pool = dataPools.MeterPool;
                            break;
                        default:
                            break;
                    }

                    for (int i = 0; i < notebook.CurrDataAllocations.Count; i++)
                    {
                        pool.Free(notebook.CurrDataAllocations[i]);
                    }
                    notebook.CurrDataAllocations.Clear();
                }

                // create new pool allocations if not the same category
                if (notebook.CurrCategoryId != pageCategoryId)
                {
                    // create new allocations of the correct category
                    SerializablePool<VTSDataBase> pool = null;
                    switch (pageCategoryId)
                    {
                        case PageCategoryId.Resident:
                            pool = dataPools.ResidentPool;
                            break;
                        case PageCategoryId.Feature:
                            pool = dataPools.FeaturePool;
                            break;
                        case PageCategoryId.Meter:
                            pool = dataPools.MeterPool;
                            break;
                        default:
                            break;
                    }

                    for (int i = 0; i < notebook.VerticalTimeline.Slots.Length; i++)
                    {
                        notebook.CurrDataAllocations.Add(pool.Alloc());
                    }
                }

                // populate the allocations with relevant data
                for (int i = 0; i < notebook.VerticalTimeline.Slots.Length; i++)
                {
                    var slot = notebook.VerticalTimeline.Slots[i];

                    // reset bg based on inventory state
                    // reset data based on page flags
                        // feature data
                        // resident data
                        // meter data
                    // reset icons based on inventory state
                }
            }

            VerticalTimelineUtility.SetVisible(notebook.VerticalTimeline, (pageConfig.Flags & NotebookPageFlags.Timeline) != 0);
            notebook.CurrCategoryId = pageCategoryId;
            notebook.CurrSpecifierId = specifierId;
        }
    }
}
