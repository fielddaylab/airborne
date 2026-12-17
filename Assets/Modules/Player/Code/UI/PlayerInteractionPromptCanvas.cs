using BeauUtil;
using FieldDay;
using FieldDay.Scenes;
using FieldDay.Systems;
using FieldDay.UI;
using FieldDay.UI.Widgets;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Airborne.Player {
    public sealed class PlayerInteractionPromptCanvas : BaseGuiModule, IScenePreload, IRegistrationCallbacks {
        #region Inspector

        public Canvas Canvas;
        public CanvasInputLayer Input;
        public CanvasGroup FadeGroup;

        [Header("Group")]
        public RectTransformPinned InteractablePin;
        public GuiButton PrimaryInteractionButton;
        public GuiButton SecondaryInteractionButton;

        #endregion // Inspector

        [NonSerialized] public Interactable LastKnownInteractable;

        private SmallSystemRegistrationTable m_Systems;

        IEnumerator<WorkSlicer.Result?> IScenePreload.Preload() {
            PrimaryInteractionButton.OnClick.Register(() => TryQueueInteraction(PlayerInteractor.QueuedInteractionFlags.Primary));
            SecondaryInteractionButton.OnClick.Register(() => TryQueueInteraction(PlayerInteractor.QueuedInteractionFlags.Secondary));
            return null;
        }

        static private void TryQueueInteraction(PlayerInteractor.QueuedInteractionFlags flags) {
            PlayerInteractor interactor = Find.FirstComponent<PlayerInteractor>();
            if (interactor) {
                interactor.QueuedActions |= flags;
            }
        }

        unsafe void IRegistrationCallbacks.OnRegister() {
            m_Systems.Register(&UpdateVisuals,
                new SysUpdate(GameLoopPhase.LateUpdate, 10000),
                new SysPermissions()
                    .Read<PlayerInteractor>());

            Canvas.enabled = false;
            Input.SetInputOverride(false);
        }

        void IRegistrationCallbacks.OnDeregister() {
            m_Systems.Reset();
        }

        #region Systems

        static private void UpdateVisuals(float dt) {
            var interactionCanvas = Find.GuiModule<PlayerInteractionPromptCanvas>();
            var playerInteractor = Find.FirstComponent<PlayerInteractor>();

            // no player, no interactable, or no primary interaction
            if (!playerInteractor || !playerInteractor.ClosestInteractable || playerInteractor.PrimaryAction.Verb == InteractVerb.None) {
                if (interactionCanvas.LastKnownInteractable) {
                    interactionCanvas.LastKnownInteractable = null;
                    interactionCanvas.Canvas.enabled = false;
                    interactionCanvas.Input.SetInputOverride(false);
                    interactionCanvas.InteractablePin.Unpin();
                }
            } else if (playerInteractor.ClosestInteractable != interactionCanvas.LastKnownInteractable) {
                interactionCanvas.LastKnownInteractable = playerInteractor.ClosestInteractable;
                interactionCanvas.Canvas.enabled = true;
                interactionCanvas.Input.SetInputOverride(null);

                Transform pin = playerInteractor.ClosestInteractable.PromptAnchor;
                if (!pin) {
                    pin = DialogueUtility.GetBubbleAnchor(playerInteractor.ClosestInteractable.Actor);
                }
                interactionCanvas.InteractablePin.Pin(pin);

                PopulateButton(interactionCanvas.PrimaryInteractionButton, playerInteractor.PrimaryAction.Verb, playerInteractor.PrimaryAction.Context, playerInteractor.ClosestInteractable);
                PopulateButton(interactionCanvas.SecondaryInteractionButton, playerInteractor.SecondaryAction.Verb, playerInteractor.SecondaryAction.Context, playerInteractor.ClosestInteractable);
            }
        }

        static private void PopulateButton(GuiButton button, InteractVerb verb, StringHash32 contextId, Interactable interactable) {
            if (verb == InteractVerb.None) {
                button.gameObject.SetActive(false);
                return;
            }

            button.gameObject.SetActive(true);

            Find.GlobalAsset(out InteractionIconsSet icons);

            InteractionIconOverride iconOverride = InteractionIconOverride.Inherit;
            if (interactable.IconQuery != null) {
                iconOverride = interactable.IconQuery(interactable, verb, contextId);
            }

            Sprite verbIcon = icons.GetIcon(verb, iconOverride);
            button.ImageGraphic.sprite = verbIcon;
        }

        #endregion // Systems
    }
}