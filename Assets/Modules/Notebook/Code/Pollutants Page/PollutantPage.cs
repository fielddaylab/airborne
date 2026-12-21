using Airborne.Building;
using Airborne.Features;
using Airborne.Inventory;
using Airborne.Player;
using Airborne.Pollutants;
using Airborne.Scenario;
using Airborne.Schedule;
using Airborne.Theory;
using Airborne.Tools;
using BeauPools;
using BeauUtil;
using BeauUtil.Debugger;
using FieldDay;
using FieldDay.Scenes;
using FieldDay.SharedState;
using FieldDay.UI.Widgets;
using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Airborne
{
    public class PollutantPage : SharedStateComponent, IRegistrationCallbacks, IScenePreload
    {
        public NotebookTab[] Tabs;
        public TMP_Text NameText;
        public FeatureSlot[] SourceIcons;
        public SymptomIconWidget[] SymptomIcons;
        public TMP_Text SensorySignsText;
        [NonSerialized] public PollutantDefinition[] PollutantDefinitions;
        [NonSerialized] public int ActiveTabCount;
        [NonSerialized] public int CurrentTabIndex;
        private Action[] m_TabClickHandlers;

        [NonSerialized] public PollutantDefinition CurrPollutantDef;
        [NonSerialized] public int CurrPollutantDefIndex;
        [NonSerialized] public int AllocatedSymptomIcons;

        [Header("Theory")]
        public GuiButton CreateTheoryButton;
        public TMP_Text SymptomCounterText;

        [Header("Meter")]
        public GuiButton CreateMeterButton;
        public TMP_Text MeterLabel;
        public MeterTick[] MeterTicks;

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

            CreateTheoryButton.OnClick.AddListener(() => { PollutantPageUtility.HandleCreateTheoryClicked(this); });
            CreateMeterButton.OnClick.AddListener(() => { PollutantPageUtility.HandlePlaceMeterClicked(this); });
        }

        public void OnDeregister()
        {
            if (m_TabClickHandlers == null) return;

            for (int i = 0; i < m_TabClickHandlers.Length; i++) {
                Tabs[i].ClickGroup.OnClick.RemoveListener(m_TabClickHandlers[i]);
            }

            m_TabClickHandlers = null;

            CreateTheoryButton.OnClick.RemoveAllListeners();
            CreateMeterButton.OnClick.RemoveAllListeners();
        }

        IEnumerator<WorkSlicer.Result?> IScenePreload.Preload() {
            Find.State(out BuildingScenario scenario);

            for (int i = scenario.MaxMeters; i < MeterTicks.Length; i++) {
                MeterTicks[i].gameObject.SetActive(false);
            }
            return null;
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
                    PollutantDefinition def = scenario.CachedPollutantAssets[i];
                    page.PollutantDefinitions[i] = def;
                    image.sprite = def.PollutantIcon;
                }
            }

            LayoutTabs(page);

            Show(page, 0, page.PollutantDefinitions[0]);
        }

        public static int CountValidObservationsForCurrentPage(PollutantPage page) {
            // pull from residents for symptoms
            Find.State(out InventoryState inventory);
            InventoryUtility.GatherObservedSymptoms(inventory, out SymptomMask minorMask, out SymptomMask majorMask);

            int symptomCount = Bits.Count((minorMask | majorMask) & page.CurrPollutantDef.Symptoms);

            // pull from featureMask for this pollutant
            Find.State(out BuildingManifest manifest);
            int featureCount = 0;
            for (int f = 0; f < inventory.Features.Length; f++)
            {
                if (!inventory.FeaturesObserved.IsSet(f)) { continue; }
                bool isRelevantSource = (page.CurrPollutantDef.FeatureSources & (FeatureMask)(1u << (int)manifest.Features[f].FeatureType)) != 0;
                if (isRelevantSource)
                {
                    featureCount++;
                }
            }

            // pull from dialogue cach for pollutantMask (1 for any of a certain indicated pollutant)
            int dialogueCount = 0;


            Find.State(out ResidentDialogueCache cache);

            for (int r = 0; r < manifest.Residents.Length; r++)
            {
                for (int h = 0; h < BuildingConsts.MaxHours; h++)
                {
                    
                    if ((inventory.Residents[r].ObservedSymptomOrDialogueMask & (1 << h)) == 0) {
                        continue;
                    }
                    
                    var cachedDialogueEntry = cache.ResidentTimelines[r][h];

                    bool relevantPollutant = (cachedDialogueEntry.PollutantMask & (1u << page.CurrPollutantDefIndex)) != 0;
                    if (relevantPollutant)
                    {
                        dialogueCount = 1; // binary 1 or 0 for any observed or none
                        break;
                    }
                }
                if (dialogueCount == 1)
                {
                    // binary 1 or 0 for any observed or none
                    break;
                }
            }

            return symptomCount + featureCount + dialogueCount;
        }

        public static void HandleCreateTheoryClicked(PollutantPage page)
        {
            int totalObsCount = CountValidObservationsForCurrentPage(page);

            Find.State(out BuildingScenario scenario, out InventoryState inventory);

            if (totalObsCount < scenario.RequiredObservationCount) {
                return;
            }

            var theory = Find.State<TheoryState>();
            // Init theory
            TheoryCreationUtility.Initialize(theory, scenario);

            TheoryCreationUtility.SelectPollutant(theory, scenario, page.CurrPollutantDefIndex);

            // update visuals
            Find.State(out TheoryPage theoryPage);
            theoryPage.UpdateFlags |= TheoryVisualUpdateFlags.Source | TheoryVisualUpdateFlags.Pollutant | TheoryVisualUpdateFlags.Evidence | TheoryVisualUpdateFlags.Question;

            // open theory page
            Find.State(out Notebook notebook);
            Find.State(out TimeState timeState);
            Find.State(out BuildingManifest buildingManifest);
            Find.State(out ActorScheduler actorScheduler);
            Find.State(out BuildingState buildingState);
            Find.State(out ScrubbableTimeState scrubTimeState);
            Find.State(out MapVisualsLookup visualsLookup);
            Find.State(out MapVisualsState visualsState);
            Find.State(out FilesUi filesCanvas);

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
                     PageCategoryId.Theory,
                     default
            );
        }

        public static void HandlePlaceMeterClicked(PollutantPage page) {
            Find.State(out BuildingState buildingState);
            Find.State(out MeterPlacementState meterPlacement);

            meterPlacement.MeterPlacementRequested = true;
            meterPlacement.RequestedMeterRoomIndex = buildingState.Player.RoomIndex;
            meterPlacement.RequestedMeterPollutantIndex = page.CurrPollutantDefIndex;
            meterPlacement.RequestedMeterPosition = Find.FirstComponent<PlayerController>().transform.position;
        }

        public static void SelectTab(PollutantPage page, int index)
        {
            page.CurrentTabIndex = index;
            Find.State(out MapVisualsState mapVisuals);
            mapVisuals.VisualsNeedUpdate = true;
            Show(page, index, page.PollutantDefinitions[index]);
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

        public static void Show(PollutantPage page, int pollutantIndex, PollutantDefinition definition)
        {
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

            SymptomMask minorMask, majorMask;
            Find.State(out InventoryState inventory);
            InventoryUtility.GatherObservedSymptoms(inventory, out minorMask, out majorMask);

            page.CurrPollutantDef = definition;
            page.CurrPollutantDefIndex = pollutantIndex;

            int totalCount = PollutantPageUtility.CountValidObservationsForCurrentPage(page);
            
            UpdateObservedSymptomsVisuals(page, minorMask | majorMask, totalCount);
            UpdateMeterPlacementVisuals(page);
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
            }

        }

        private static void PopulateSymptoms(PollutantPage page, SymptomMask mask)
        {
            int slot = 0;

            foreach(SymptomType type in Bits.Enumerate<SymptomMask, SymptomType>(mask)) {
                Symptom symptom = new Symptom(type, SymptomSeverity.Minor);
                page.SymptomIcons[slot].SetValue(symptom);

                page.SymptomIcons[slot].gameObject.SetActive(true);
                slot++;
            }

            page.AllocatedSymptomIcons = slot;
        }

        public static void UpdateObservedSymptomsVisuals(PollutantPage page, SymptomMask mask, int obsCount)
        {
            for(int slot = 0; slot < page.AllocatedSymptomIcons; slot++) {
                SymptomType slotSymptom = page.SymptomIcons[slot].Value.Type;
                SymptomMask slotMask = (SymptomMask) (1u << (int) slotSymptom);
                bool confirmed = (mask & slotMask) != 0;
                page.SymptomIcons[slot].SetIconStatus(confirmed ? SymptomIconStatusType.Confirmed : SymptomIconStatusType.None, GuiWidgetUpdateFlags.Default);
            }

            Find.State(out BuildingScenario scenario);

            // update count
            using(PooledStringBuilder psb = PooledStringBuilder.Create()) {
                psb.Builder.Append(obsCount.ToStringLookup())
                    .Append("/")
                    .Append(scenario.RequiredObservationCount.ToStringLookup());
                page.SymptomCounterText.SetText(psb);
            }
        }

        public static void UpdateMeterPlacementVisuals(PollutantPage page) {
            Find.State(out BuildingScenario scenario, out InventoryState inventory, out BuildingState buildingState, out BuildingManifest manifest);
            Find.State(out TimeState timeState);

            int metersRemaining = scenario.MaxMeters - inventory.MetersUsed;
            byte usedMetersMask = MeterPlacementUtility.ComputeUsedPollutantMetersInRoom(buildingState.Meters, buildingState.Player.RoomIndex);
            if (timeState.Phase != TimePhase.InLoop || metersRemaining <= 0 || (usedMetersMask & (1u << page.CurrPollutantDefIndex)) != 0) {
                page.CreateMeterButton.Interactable = false;
            } else {
                page.CreateMeterButton.Interactable = true;
            }

            for(int i = 0; i < metersRemaining; i++) {
                page.MeterTicks[i].SetFilled(true);
            }
            for (int i = metersRemaining; i < page.MeterTicks.Length; i++) {
                page.MeterTicks[i].SetFilled(false);
            }

            page.MeterLabel.SetText(page.CurrPollutantDef.DisplayAbbreviation);
        }

    }
}