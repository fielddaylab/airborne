using Airborne.Map;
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
        public IEnumerator<WorkSlicer.Result?> Preload() {
            var interactable = GetComponent<Interactable>();
            interactable.ContextComponent = this;
            interactable.ActionQuery = QueryFeatureInteractions;
            interactable.PostInteract = CompleteFeatureInteraction;
            return null;
        }

        #region Interactions

        static private void QueryFeatureInteractions(Interactable interactable, TimeLoopType loopType) {
            FeatureInstance feature = (FeatureInstance) interactable.ContextComponent;
            if (loopType == TimeLoopType.Mitigation) {
                bool isEnabled = Find.State<BuildingState>().EnabledFeatures[feature.Index];
                if (isEnabled) {
                    InteractionQuery.SetPrimaryAction(InteractVerb.Close);
                } else {
                    InteractionQuery.SetPrimaryAction(InteractVerb.Open);
                }
            } else {
                InteractionQuery.SetPrimaryAction(InteractVerb.Observe);
            }
        }

        static private void CompleteFeatureInteraction(Interactable interactable, InteractVerb verb, StringHash32 contextId) {
            FeatureInstance feature = (FeatureInstance)interactable.ContextComponent;
            if (verb == InteractVerb.Observe) {
                // TODO: open observation view
            } else if (verb == InteractVerb.Open || verb == InteractVerb.Close) {
                Find.State(out BuildingState building, out ActorScheduler scheduler, out TimeState time);
                ScheduleScript.OverrideFeatureState(feature.Id, verb == InteractVerb.Open);
            }
        }

        #endregion // Interactions
    }
}