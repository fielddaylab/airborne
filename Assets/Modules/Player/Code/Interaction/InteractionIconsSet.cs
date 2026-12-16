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

        [SerializeField] private Entry[] m_Entries;

        [NonSerialized] private Sprite[] m_VerbToDefaultIconMap;

        public override void Mount() {
            m_VerbToDefaultIconMap = new Sprite[InteractionUtility.MaxVerbs];
            foreach(var entry in m_Entries) {
                m_VerbToDefaultIconMap[(int)entry.Verb] = entry.DefaultIcon;
            }
        }

        public Sprite GetDefaultIcon(InteractVerb verb) {
            return m_VerbToDefaultIconMap[(int)verb];
        }
    }
}