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
        public TMP_Text SensorySignsText;
        [NonSerialized] public int ActiveTabCount;
        [NonSerialized] public int CurrentTabIndex;

        public void OnRegister()
        {
            // Ensure maximum number of items
            Assert.True(Tabs.Length == 4);
            Assert.True(SymptomIcons.Length == 7);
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

            for (int i = 0; i < scenario.Pollutants.Length; i++)
            {
                if (page.Tabs[i].Icon is Image image)
                {
                    PollutantDefinition def = Find.NamedAsset<PollutantDefinition>(scenario.Pollutants[i]);
                    image.sprite = def.PollutantIcon;
                }
            }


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
            InitPollutantPage(page);
            // TODO: PopulateSources(page, definition.Sources);
            PopulateSymptoms(page, definition.Symptoms);
        }

        private static void PopulateSymptoms(PollutantPage page, SymptomMask mask)
        {
            // TODO
        }
    }
}