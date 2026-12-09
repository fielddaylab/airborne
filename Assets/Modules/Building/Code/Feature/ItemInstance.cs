using Airborne.Player;
using Airborne.Schedule;
using BeauUtil;
using FieldDay;
using FieldDay.Components;
using FieldDay.Scenes;
using ScriptableBake;
using System.Collections.Generic;
using UnityEngine;

namespace Airborne.Building {
    public sealed class ItemInstance : BatchedComponent, IBaked, IScenePreload {
        [HideInInspector] public StringHash32 Id;
        [HideInInspector] public int Index;

        public IEnumerator<WorkSlicer.Result?> Preload() {
            var interactable = GetComponent<Interactable>();
            if (interactable) {
                interactable.ActionQuery = QueryItemInteractions;
                interactable.PostInteract = CompleteItemInteraction;
            }
            return null;
        }

        #region Interactions

        static private void QueryItemInteractions(Interactable interactable, TimePhase phase) {
            ItemInstance item = (ItemInstance)interactable.ContextComponent;
            if (phase == TimePhase.Mitigation) {
                InteractionQuery.SetPrimaryAction(InteractVerb.PickUp);
            } else {
                InteractionQuery.SetPrimaryAction(interactable.PrimaryAction);
                InteractionQuery.SetSecondaryAction(interactable.SecondaryAction);
            }
        }

        static private void CompleteItemInteraction(Interactable interactable, InteractVerb verb, StringHash32 contextId) {
            ItemInstance item = (ItemInstance)interactable.ContextComponent;
            if (verb == InteractVerb.PickUp) {
                // TODO: Pick up item!
            }
        }

        #endregion // Interactions

#if UNITY_EDITOR

        int IBaked.Order { get { return -1001; } }

        bool IBaked.Bake(BakeFlags flags, BakeContext context) {
            Id = name;
            return true;
        }

#endif // UNITY_EDITOR
    }
}