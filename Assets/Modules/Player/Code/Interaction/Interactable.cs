using System;
using System.Collections;
using Airborne.Schedule;
using BeauUtil;
using FieldDay.Scripting;
using Leaf.Runtime;
using UnityEngine;

namespace Airborne.Player {
    public sealed class Interactable : ScriptActorComponent {
        public InteractVerb PrimaryAction = InteractVerb.Look;
        public InteractVerb SecondaryAction;

        public InteractableActionQuery ActionQuery;
        public InteractableInteractDelegate PreInteract;
        public InteractableInteractDelegate PostInteract;

        [NonSerialized] public Component ContextComponent;
    }

    public struct PotentialInteraction {
        public InteractVerb Verb;
        public StringHash32 Context;
    }

    public delegate void InteractableInteractDelegate(Interactable interactable, InteractVerb verb, StringHash32 context);
    public delegate void InteractableActionQuery(Interactable interactable, TimeLoopType loopType);
}