using Airborne.Features;
using Airborne.Inventory;
using Airborne.Pollutants;
using Airborne.Scenario;
using BeauUtil;
using BeauUtil.Debugger;
using FieldDay;
using FieldDay.SharedState;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Airborne
{
    public class PollutantPage : SharedStateComponent, IRegistrationCallbacks
    {
        public NotebookTab[] Tabs;
        public TMP_Text NameText;
        public FeatureSlot[] SourceIcons;
        public SymptomIconWidget[] SymptomIcons;
        public SymptomIconWidgetStyle[] SymptomStyles;
        public TMP_Text SensorySignsText;
        [NonSerialized] public PollutantDefinition[] PollutantDefinitions;
        [NonSerialized] public int ActiveTabCount;
        [NonSerialized] public int CurrentTabIndex;
        private Action[] m_TabClickHandlers;

        public void OnRegister()
        {
            // Ensure maximum number of items
            Assert.True(Tabs.Length == 4);
            Assert.True(SymptomIcons.Length == 7);

            m_TabClickHandlers = new Action[Tabs.Length];

            for (int i = 0; i < Tabs.Length; i++)
            {
                int tabIndex = i;
                Action handler = () => PollutantPageUtility.SelectTab(this, tabIndex);

                m_TabClickHandlers[i] = handler;
                Tabs[i].ClickGroup.OnClick.AddListener(handler);
            }

            foreach (var slot in SymptomIcons)
            {
                slot.gameObject.SetActive(false);
            }

            foreach (var slot in SourceIcons)
            {
                slot.gameObject.SetActive(false);
            }
        }

        public void OnDeregister()
        {
            if (m_TabClickHandlers == null) return;

            for (int i = 0; i < m_TabClickHandlers.Length; i++) {
                Tabs[i].ClickGroup.OnClick.RemoveListener(m_TabClickHandlers[i]);
            }

            m_TabClickHandlers = null;
        }
    }

    public static class PollutantPageUtility
    {
        static int ObservedItems;
        
        public static void InitPollutantPage(PollutantPage page)
        {
            Find.State(out BuildingScenario scenario);

            page.PollutantDefinitions = new PollutantDefinition[scenario.Pollutants.Length];

            for (int i = 0; i < scenario.Pollutants.Length; i++)
            {
                if (page.Tabs[i].Icon is Image image)
                {
                    PollutantDefinition def = Find.NamedAsset<PollutantDefinition>(scenario.Pollutants[i]);
                    page.PollutantDefinitions[i] = def;
                    image.sprite = def.PollutantIcon;
                }
            }

            LayoutTabs(page);

            Show(page, page.PollutantDefinitions[0]);
        }

        public static void SelectTab(PollutantPage page, int index)
        {
            page.CurrentTabIndex = index;
            Show(page, page.PollutantDefinitions[index]);
        }
        
        public static void LayoutTabs(PollutantPage page)
        {
            int count = page.ActiveTabCount;
            if (count <= 0) { return; }

            int slot = 0;

            for (int i = 0; i < page.Tabs.Length; i++)
            {
                NotebookTab tab = page.Tabs[i];
                if (!tab.gameObject.activeSelf) { continue; }

                RectTransform rect = (RectTransform) tab.transform;
                rect.anchorMin = new Vector2((float) slot / count, 0);
                rect.anchorMax = new Vector2((float) (slot + 1) / count, 1);

                slot++;
            }
        }

        public static void Show(PollutantPage page, PollutantDefinition definition)
        {
            ObservedItems = 0;

            foreach (var slot in page.SymptomIcons)
            {
                slot.gameObject.SetActive(false);
            }

            foreach (var slot in page.SourceIcons)
            {
                slot.gameObject.SetActive(false);
            }
            
            page.NameText.SetText(definition.DisplayName);
            page.SensorySignsText.SetText(definition.SensorySigns);
            PopulateSources(page, definition.FeatureSources);
            PopulateSymptoms(page, definition.Symptoms);
            UpdateTheoryStartProgress(page);
        }

        private static void PopulateSources(PollutantPage page, FeatureMask mask)
        {
            int slot = 0;
            uint bits = (uint) mask;

            for (int i = 0; bits != 0 && slot < page.SourceIcons.Length; i++, bits >>= 1)
            {
                if ((bits & 1) == 0) { continue; }

                FeatureType feature = (FeatureType)i;
                page.SourceIcons[slot].Populate(feature);
                page.SourceIcons[slot].gameObject.SetActive(true);

                slot++;

                // TODO: check if the player has observed this specific feature
                Find.State<InventoryState>(out InventoryState invState);

            }

        }

        private static void PopulateSymptoms(PollutantPage page, SymptomMask mask)
        {
            int slot = 0;
            uint bits = (uint) mask;

            for (int i = 0; bits != 0 && slot < page.SymptomIcons.Length; i++, bits >>= 1)
            {
                if ((bits & 1) == 0) { continue; }

                SymptomType type = (SymptomType) i;
                Symptom symptom = new Symptom(type, SymptomSeverity.Minor);
                page.SymptomStyles[slot].Populate(symptom, null, default);

                page.SymptomIcons[slot].gameObject.SetActive(true);
                slot++;

                // TODO: check if symptom is found in any NPC
                Find.State<InventoryState>(out InventoryState invState);
            }
        }

        private static void UpdateTheoryStartProgress(PollutantPage page)
        {
            // TODO: update UI to display progression
        }
    }
}