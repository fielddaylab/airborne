using BeauUtil;
using FieldDay;
using FieldDay.SharedState;
using System.Collections.Generic;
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

        public Dictionary<StringHash32, NotebookPageConfig> PageLookup;
        public StringHash32 CurrSpecifierId;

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
            notebook.PageLookup = new Dictionary<StringHash32, NotebookPageConfig>();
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

        public static void OpenPage(Notebook notebook, StringHash32 pageCategoryId, StringHash32 specifierId)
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
            notebook.CurrSpecifierId = specifierId;
        }
    }
}
