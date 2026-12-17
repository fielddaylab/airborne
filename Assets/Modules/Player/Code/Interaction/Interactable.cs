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
        public Transform PromptAnchor;

        public InteractableActionQuery ActionQuery;
        public InteractableIconQuery IconQuery;

        public InteractableInteractDelegate PreInteract;
        public InteractableInteractDelegate PostInteract;

        [NonSerialized] public Component ContextComponent;
    }

    public delegate void InteractableInteractDelegate(Interactable interactable, InteractVerb verb, StringHash32 context);
    public delegate InteractionIconOverride InteractableIconQuery(Interactable interactable, InteractVerb verb, StringHash32 context);
    public delegate void InteractableActionQuery(Interactable interactable, TimeLoopType loopType);

    static public partial class InteractionUtility {
        static public InteractionIconOverride GetIconOverrideForDirection(Vector2 moveDirection) {
            if (moveDirection.y > 0.6f) {
                return InteractionIconOverride.MoveUp;
            }
            if (moveDirection.y < -0.6f) {
                return InteractionIconOverride.MoveDown;
            }
            if (moveDirection.x < 0) {
                return InteractionIconOverride.MoveLeft;
            }
            return InteractionIconOverride.MoveRight;
        }
    }
}