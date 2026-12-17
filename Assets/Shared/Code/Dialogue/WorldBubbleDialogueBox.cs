using Airborne.Building;
using Airborne.Schedule;
using BeauUtil;
using BeauUtil.Tags;
using FieldDay;
using FieldDay.Animation;
using FieldDay.Scripting;
using FieldDay.UI;
using FieldDay.UI.Widgets;
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Airborne {
    public sealed class WorldBubbleDialogueBox : BaseDialoguePrinter, ITypewriterModule {
        #region Inspector

        [Header("Positioning")]
        [SerializeField] private RectTransform m_Root;
        [SerializeField] private RectTransformPinned m_Pin;

        [Header("Input")]
        [SerializeField] private CanvasInputLayer m_CanvasInput;
        [SerializeField] private GuiButton m_NextButton;

        [Header("Visuals")]
        [SerializeField] private TMP_Text m_TextDisplay;
        [SerializeField] private LayoutSizeGroup m_LayoutGroup;

        #endregion // Inspector

        [NonSerialized] private TypewriterEnumerator m_Typewriter = new TypewriterEnumerator();

        #region Typewriter

        protected override void PrepareTextDisplay(TagString text, DialogueCharacterState character) {
            UpdateCharacter(character);

            m_TextDisplay.SetText(text.RichText);
            m_TextDisplay.maxVisibleCharacters = 0;
            Positioning.ResizeToPreferred(m_TextDisplay);
            m_NextButton.gameObject.SetActive(false);
            m_LayoutGroup.Sync();
        }

        void ITypewriterModule.GetTypewriterParameters(out float delayMultiplier, out TypewriterTimingTable timingTable) {
            delayMultiplier = 0.4f;
            timingTable = DialoguePrinting.DefaultTimingTable;
        }

        void ITypewriterModule.OnTypewriterType(char charValue, DialogueCharacterClass charClass) {
            // TODO: play sfx?
        }

        public override IEnumerator CompleteLine() {
            Find.State(out InputState input);

            m_NextButton.gameObject.SetActive(true);
            m_NextButton.ConsumeClick();
            while (!m_NextButton.ConsumeClick() && !input.ActionKeys.ConsumePress(ActionKeys.Select)) {
                yield return null;
            }
            m_NextButton.gameObject.SetActive(false);
        }

        public override void FastForwardLine(int visibleCount, int richCount) {
            m_TextDisplay.maxVisibleCharacters += visibleCount;
        }

        public override IEnumerator TypeLine(TagString text, TagTextData textData, DialogueCharacterState character) {
            m_Root.gameObject.SetActive(true);

            m_Typewriter.Prepare(m_TextDisplay, this, text, textData);
            yield return m_Typewriter;
        }

        public override void UpdateCharacter(DialogueCharacterState character) {
            StringHash32 characterId = character.CharacterId;
            // TODO: update text color/bg?

            ScriptActor actor = DialogueUtility.GetSpeaker(character.CharacterId);
            if (actor) {
                m_Pin.Pin(DialogueUtility.GetBubbleAnchor(actor));
            } else {
                m_Pin.Unpin();
            }
        }

        #endregion // Typewriter

        public override void OnRegister() {
            base.OnRegister();

            m_Root.gameObject.SetActive(false);
            m_NextButton.gameObject.SetActive(false);
        }

        protected override void OnThreadAcquired() {
            m_CanvasInput.TryPushPriority();
            TimeUtility.Pause(Find.State<TimeState>(), TimePauseFlags.WorldDialogue);
        }

        protected override void OnThreadReleased() {
            m_CanvasInput.TryPopPriority();
            m_Root.gameObject.SetActive(false);
            TimeUtility.Resume(Find.State<TimeState>(), TimePauseFlags.WorldDialogue);
        }
    }
}