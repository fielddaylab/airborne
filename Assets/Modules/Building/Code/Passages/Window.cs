using Airborne.Player;
using Airborne.Pollutants;
using Airborne.Schedule;
using BeauRoutine;
using BeauUtil;
using BeauUtil.Debugger;
using FieldDay;
using FieldDay.Components;
using FieldDay.Scenes;
using FieldDay.Scripting;
using ScriptableBake;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Airborne.Building {
    [RequireComponent(typeof(Interactable), typeof(PassageInstance))]
    public sealed class Window : ScriptActorComponent, IScenePreload {
        
        [NonSerialized] public PassageInstance LinkedPassage;
        [NonSerialized] public int PassageIndex;

        IEnumerator<WorkSlicer.Result?> IScenePreload.Preload() {
            this.CacheComponent(ref LinkedPassage);
            PassageIndex = LinkedPassage.Index;

            TryGetComponent(out Interactable interactable);

            interactable.ContextComponent = this;
            interactable.ActionQuery = QueryInteractions;
            interactable.IconQuery = QueryIcon;
            interactable.PostInteract = PostInteract;
            return null;
        }

        static private void QueryInteractions(Interactable interactable, TimeLoopType loopType) {
            Window window = (Window) interactable.ContextComponent;
            if (loopType == TimeLoopType.Mitigation) {
                PassageUtility.GenerateMitigationActions(window.LinkedPassage);
            }
        }

        static private InteractionIconOverride QueryIcon(Interactable interactable, InteractVerb verb, StringHash32 context) {
            switch (verb) {
                case InteractVerb.Open:
                    return InteractionIconOverride.ClosedWindow;
                case InteractVerb.Close:
                    return InteractionIconOverride.OpenWindow;
                default:
                    return InteractionIconOverride.Inherit;
            }
        }

        static private void PostInteract(Interactable interactable, InteractVerb verb, StringHash32 context) {
            Window window = (Window) interactable.ContextComponent;
            if (PassageUtility.HandleActions(window.LinkedPassage, verb, context)) {
                return;
            }
        }
    }
}