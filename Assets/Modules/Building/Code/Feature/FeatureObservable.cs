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
    [RequireComponent(typeof(Interactable), typeof(FeatureInstance), typeof(Observable))]
    public sealed class FeatureObservable : BatchedComponent, IScenePreload {
        public bool CanToggleFromHere = true;

        [NonSerialized] public FeatureInstance Target;

        public IEnumerator<WorkSlicer.Result?> Preload() {
            var interactable = GetComponent<Interactable>();
            interactable.ContextComponent = this;
            interactable.ActionQuery = QueryFeatureInteractions;
            interactable.PostInteract = CompleteFeatureInteraction;

            Target = GetComponent<FeatureInstance>();
            return null;
        }

        #region Interactions

        static private void QueryFeatureInteractions(Interactable interactable, TimeLoopType loopType) {
            FeatureObservable feature = (FeatureObservable) interactable.ContextComponent;
            if (loopType == TimeLoopType.Mitigation) {
                if (feature.CanToggleFromHere) {
                    FeatureUtility.GenerateMitigationActions(feature.Target);
                } else {
                    InteractionQuery.SetPrimaryAction(InteractVerb.Look);
                }
            } else {
                InteractionQuery.SetPrimaryAction(InteractVerb.Observe);
            }
        }

        static private void CompleteFeatureInteraction(Interactable interactable, InteractVerb verb, StringHash32 contextId) {
            FeatureObservable feature = (FeatureObservable)interactable.ContextComponent;
            FeatureUtility.HandleInteractions(feature.Target, verb, contextId);
        }

        #endregion // Interactions
    }
}