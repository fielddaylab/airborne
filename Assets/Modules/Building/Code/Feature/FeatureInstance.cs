using Airborne.Features;
using Airborne.Inventory;
using Airborne.Map;
using Airborne.Observation;
using Airborne.Player;
using Airborne.Pollutants;
using Airborne.Schedule;
using BeauUtil;
using FieldDay;
using FieldDay.Assets;
using FieldDay.Components;
using FieldDay.Scenes;
using ScriptableBake;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Airborne.Building {
    [RequireComponent(typeof(MapElementDescriptor))]
    public sealed class FeatureInstance : BatchedComponent, IScenePreload, IBaked {
        [Serializable]
        public struct Adjustment {
            [AssetName(typeof(PollutantDefinition))] public StringHash32 Pollutant;
            [Range(-2, 2)] public int Change;
        }
        
        [HideInInspector] public StringHash32 Id;
        [HideInInspector] public int Index;
        [HideInInspector] public MapElementDescriptor MapElement;
        [HideInInspector] public RoomInstance ParentRoom;

        public FeatureFlags Flags;
        public Adjustment[] Contributions;

        public FeatureType FeatureType;

        public IEnumerator<WorkSlicer.Result?> Preload() {
            var renderElement = GetComponent<RoomRenderElement>();
            if (renderElement) {
                renderElement.OnStateChange.Register(OnStateChange);
            }
            return null;
        }

#if UNITY_EDITOR

        int IBaked.Order { get { return -1001; } }

        bool IBaked.Bake(BakeFlags flags, BakeContext context) {
            Id = name;
            MapElement = GetComponent<MapElementDescriptor>();
            return true;
        }

#endif // UNITY_EDITOR

        void OnStateChange(RenderElementState state) {
            if (state == RenderElementState.Disabled) {
                gameObject.SetActive(false);
            }
            else {
                gameObject.SetActive(true);
            }
        }
    }

    [Flags]
    public enum FeatureFlags : uint {
        IsSource = 0x01,
        IsPlayerPlaced = 0x02,
        IsMitigation = 0x04,
        AccelerateDiffusion = 0x08,
    }

    static public partial class FeatureUtility {
        /// <summary>
        /// Generates actions for mitigation.
        /// </summary>
        static public void GenerateMitigationActions(FeatureInstance feature) {
            Find.State(out BuildingState buildingState);
            if (buildingState.LockedFeatures.IsSet(feature.Index)) {
                InteractionQuery.SetPrimaryAction(InteractVerb.Look);
                return;
            }

            bool isEnabled = buildingState.EnabledFeatures[feature.Index];
            if (isEnabled) {
                InteractionQuery.SetPrimaryAction(InteractVerb.Close);
            } else {
                InteractionQuery.SetPrimaryAction(InteractVerb.Open);
            }
        }

        /// <summary>
        /// Executes interactions.
        /// </summary>
        static public bool HandleInteractions(FeatureInstance feature, InteractVerb verb, StringHash32 contextId) {
            if (verb == InteractVerb.Open || verb == InteractVerb.Close) {
                Find.State(out BuildingState building, out ActorScheduler scheduler, out TimeState time);
                if (!building.LockedFeatures.IsSet(feature.Index)) {
                    ScheduleScript.OverrideFeatureState(feature.Id, verb == InteractVerb.Open);
                }
                return true;
            }

            if (verb == InteractVerb.Observe) {
                Find.State(out Notebook notebook, out BuildingManifest buildingMan, out ActorScheduler scheduler, out TimeState state);
                Find.State(out BuildingState buildState, out InventoryState inventory, out ScrubbableTimeState scrubState);
                Find.State(out MapVisualsLookup mapVisualLookup, out MapVisualsState mapVisualState);
                Find.State(out FilesUi filesCanvas);
                NotebookUtility.OpenPage(notebook, buildingMan, scheduler, state, buildState, inventory, scrubState, mapVisualLookup, mapVisualState, filesCanvas, PageCategoryId.Feature, feature.Id);
                ObservationUtility.OpenObservation(feature.GetComponent<Observable>());
                return true;
            }

            return false;
        }

        /// <summary>
        /// Marks a feature as observed.
        /// </summary>
        static public bool MarkObservation(FeatureInstance feature, InventoryState inventoryState) {
            if (!inventoryState.FeaturesObserved.IsSet(feature.Index)) {
                inventoryState.FeaturesObserved.Set(feature.Index);
                inventoryState.DirtyBits |= InventoryDirtyFlags.Features;
                return true;
            }

            return false;
        }
    }
}