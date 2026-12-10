using BeauUtil.Tags;
using FieldDay.Scripting;
using Leaf.Defaults;
using Leaf.Runtime;
using System.Collections;

namespace Airborne {
    public sealed class AmbientDialogueForwarder : IDialoguePrinter {
        private LeafThreadHandle m_ThreadHandle;

        LeafThreadHandle IScriptThreadOwned.ThreadOwner {
            get { return m_ThreadHandle; }
            set { m_ThreadHandle = value; }
        }

        void IDialoguePrinter.CancelSkip() {
        }

        IEnumerator IDialoguePrinter.CompleteLine() {
            return null;
        }

        void IDialoguePrinter.FastForwardLine(int visibleCount, int richCount) {
        }

        void IScriptThreadOwned.OnThreadAcquire(LeafThreadHandle threadHandle) {
            m_ThreadHandle = threadHandle;
        }

        void IScriptThreadOwned.OnThreadRelease(LeafThreadHandle threadHandle, ScriptThreadOwnershipClearReason cancelType) {
            m_ThreadHandle = default;
        }

        TagStringEventHandler IDialoguePrinter.PrepareLine(TagString text, DialogueCharacterState character, TagStringEventHandler parentHandler) {
            return null;
        }

        void IDialoguePrinter.StartSkip() {
        }

        IEnumerator IDialoguePrinter.TypeLine(TagString text, TagTextData textData, DialogueCharacterState character) {
            return null;
        }

        void IDialoguePrinter.UpdateCharacter(DialogueCharacterState character) {
        }
    }
}