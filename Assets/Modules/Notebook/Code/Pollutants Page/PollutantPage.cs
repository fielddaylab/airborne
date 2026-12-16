using UnityEngine;
using UnityEngine.UI;
using Airborne.Pollutants;
using TMPro;
using BeauUtil.Debugger;
using System;
using FieldDay;
using Airborne.Scenario;
using FieldDay.SharedState;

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

        public void OnRegister()
        {
            // Ensure maximum number of items
            Assert.True(Tabs.Length == 4);
            Assert.True(SymptomIcons.Length == 7);

            foreach (var slot in SymptomIcons)
            {
                slot.gameObject.SetActive(false);
            }
        }

        public void OnDeregister()
        {
            
        }
    }

    public static class PollutantPageUtility
    {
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

            Show(page, page.PollutantDefinitions[0]);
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
            page.NameText.SetText(definition.DisplayName);
            page.SensorySignsText.SetText(definition.SensorySigns);
            // TODO: PopulateSources(page, definition.Sources);
            PopulateSymptoms(page, definition.Symptoms);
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
            }
        }
    }
}