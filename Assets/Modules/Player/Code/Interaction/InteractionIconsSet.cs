using System;
using System.Collections;
using Airborne.Schedule;
using BeauUtil;
using FieldDay.Assets;
using FieldDay.Scripting;
using Leaf.Runtime;
using UnityEngine;

namespace Airborne.Player {
    [CreateAssetMenu(menuName = "Airborne/Interaction Icon Set")]
    public sealed class InteractionIconsSet : GlobalAsset {
        [Serializable]
        private struct Entry {
            public InteractVerb Verb;
            public Sprite DefaultIcon;
        }

        [Serializable]
        private struct OverrideEntry {
            public InteractionIconOverride Override;
            public Sprite Icon;
        }

        [SerializeField] private Entry[] m_Entries;
        [SerializeField] private OverrideEntry[] m_Overrides;

        [NonSerialized] private Sprite[] m_VerbToDefaultIconMap;
        [NonSerialized] private Sprite[] m_OverrideToIconMap;

        public override void Mount() {
            m_VerbToDefaultIconMap = new Sprite[16];
            m_OverrideToIconMap = new Sprite[16];
            foreach (var entry in m_Entries) {
                m_VerbToDefaultIconMap[(int)entry.Verb] = entry.DefaultIcon;
            }
            foreach(var ovr in m_Overrides) {
                m_OverrideToIconMap[(int) ovr.Override] = ovr.Icon;
            }
        }

        public Sprite GetDefaultIcon(InteractVerb verb) {
            return m_VerbToDefaultIconMap[(int)verb];
        }

        public Sprite GetIcon(InteractVerb verb, InteractionIconOverride overrideIcon) {
            if (overrideIcon > InteractionIconOverride.Inherit) {
                return m_OverrideToIconMap[(int) overrideIcon];
            }
            return m_VerbToDefaultIconMap[(int) verb];
        }
    }

    public enum InteractionIconOverride {
        Inherit = 0,

        OpenDoor,
        ClosedDoor,
        OpenWindow,
        ClosedWindow,
        MoveRight,
        MoveUp,
        MoveLeft,
        MoveDown,
        PickUpItem,
        GiveItem
    }
}