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
    [RequireComponent(typeof(Interactable))]
    public sealed class FeatureSwitch : BatchedComponent, IScenePreload {
        [Required] public FeatureInstance Target;

        public IEnumerator<WorkSlicer.Result?> Preload() {
            var interactable = GetComponent<Interactable>();
            interactable.ContextComponent = this;
            interactable.ActionQuery = QueryFeatureInteractions;
            interactable.PostInteract = CompleteFeatureInteraction;
            return null;
        }

        #region Interactions

        static private void QueryFeatureInteractions(Interactable interactable, TimeLoopType loopType) {
            FeatureSwitch feature = (FeatureSwitch) interactable.ContextComponent;
            if (loopType == TimeLoopType.Mitigation) {
                FeatureUtility.GenerateFeatureMitigationActions(feature.Target);
            } else {
                InteractionQuery.SetPrimaryAction(InteractVerb.Look);
            }
        }

        static private void CompleteFeatureInteraction(Interactable interactable, InteractVerb verb, StringHash32 contextId) {
            FeatureSwitch feature = (FeatureSwitch)interactable.ContextComponent;
            if (FeatureUtility.HandleFeatureMitigationActions(feature.Target, verb, contextId)) {
                return;
            }
        }

        #endregion // Interactions
    }
}