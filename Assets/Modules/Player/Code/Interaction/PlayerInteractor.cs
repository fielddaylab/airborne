using System;
using Airborne.Building;
using Airborne.Schedule;
using BeauUtil;
using FieldDay.Scripting;
using FieldDay.UI;
using Leaf.Runtime;
using UnityEngine;

namespace Airborne.Player {
    public sealed class PlayerInteractor : ScriptActorComponent {
        [Flags]
        public enum QueuedInteractionFlags {
            Primary = 0x01,
            Secondary = 0x02,
        }

        [Header("Interactions")]
        public Collider2D InteractionVolume;
        public LayerMask InteractionMask;

        [NonSerialized] public Interactable ClosestInteractable;
        [NonSerialized] public PotentialInteraction PrimaryAction;
        [NonSerialized] public PotentialInteraction SecondaryAction;
        [NonSerialized] public QueuedInteractionFlags QueuedActions;
    }

    public struct PotentialInteraction {
        public InteractVerb Verb;
        public StringHash32 Context;
    }

    static public partial class InteractionQuery {
        static private PotentialInteraction s_PotentialPrimaryInteraction;
        static private PotentialInteraction s_PotentialSecondaryInteraction;
        static private bool s_QueueCancel;

        static public void ListPotentialInteractions(PlayerInteractor interactor, Interactable interactable, TimeLoopType loopType) {
            s_PotentialPrimaryInteraction.Verb = interactable.PrimaryAction;
            s_PotentialSecondaryInteraction.Verb = interactable.SecondaryAction;
            s_PotentialPrimaryInteraction.Context = default;
            s_PotentialSecondaryInteraction.Context = default;

            if (interactable.ActionQuery != null) {
                interactable.ActionQuery(interactable, loopType);
            }

            ScriptUtility.Invoke("ListActions", ScriptUtility.Actor(interactable));

            interactor.PrimaryAction = s_PotentialPrimaryInteraction;
            interactor.SecondaryAction = s_PotentialSecondaryInteraction;
        }

        /// <summary>
        /// Sets the primary action type, and an optional context id.
        /// </summary>
        static public void SetPrimaryAction(InteractVerb verb, StringHash32 contextName = default) {
            s_PotentialPrimaryInteraction.Verb = verb;
            s_PotentialPrimaryInteraction.Context = contextName;
        }

        /// <summary>
        /// Sets the secondary action type, and an optional context id.
        /// </summary>
        static public void SetSecondaryAction(InteractVerb verb, StringHash32 contextName = default) {
            s_PotentialSecondaryInteraction.Verb = verb;
            s_PotentialSecondaryInteraction.Context = contextName;
        }

        /// <summary>
        /// Queues a cancellation of the current interaction.
        /// </summary>
        static public void CancelInteraction() {
            s_QueueCancel = true;
        }

        /// <summary>
        /// Returns if a cancellation was queued.
        /// </summary>
        static public bool ConsumeCancel() {
            bool wasActive = s_QueueCancel;
            s_QueueCancel = false;
            return wasActive;
        }

        [LeafMember("SetPrimaryAction")]
        static private void Leaf_SetPrimaryAction(StringSlice verbName, StringHash32 contextName = default) {
            s_PotentialPrimaryInteraction.Verb = InteractionUtility.ParseVerb(verbName);
            s_PotentialPrimaryInteraction.Context = contextName;
        }

        [LeafMember("SetSecondaryAction")]
        static private void Leaf_SetSecondaryAction(StringSlice verbName, StringHash32 contextName = default) {
            s_PotentialSecondaryInteraction.Verb = InteractionUtility.ParseVerb(verbName);
            s_PotentialSecondaryInteraction.Context = contextName;
        }

        [LeafMember("CancelInteraction")]
        static private void Leaf_CancelAction() {
            s_QueueCancel = true;
        }
    }
}