using BeauUtil;
using FieldDay;
using FieldDay.Scenes;
using FieldDay.UI;
using FieldDay.UI.Widgets;
using System.Collections.Generic;
using UnityEngine;

namespace Airborne.Player {
    public sealed class PlayerInteractionPromptCanvas : BaseGuiModule, IScenePreload {
        #region Inspector

        public Canvas Canvas;
        public CanvasGroup FadeGroup;

        [Header("Group")]
        public RectTransformPinned InteractablePin;
        public GuiButton PrimaryInteractionButton;
        public GuiButton SecondaryInteractionButton;

        #endregion // Inspector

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
    }
}