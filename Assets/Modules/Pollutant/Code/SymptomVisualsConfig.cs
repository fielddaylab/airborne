using Airborne.Pollutants;
using FieldDay;
using FieldDay.Assets;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace Airborne
{
    [Serializable]
    public struct SymptomVisualMetadata {
        public SymptomType SymptomType;

        [Header("Display")]
        public Sprite Icon;
        [FormerlySerializedAs("Text")] public string DisplayLabel;
    }

    [CreateAssetMenu(menuName = "Airborne/Symptom Visuals Config")]
    public class SymptomVisualsConfig : GlobalAsset, IRegistrationCallbacks
    {
        [Header("Backgrounds")]
        public Sprite SlotBackground;
        public Sprite MinorBackground;
        public Sprite MajorBackground;

        [Header("State Marks")]
        public Sprite InvalidMark;
        public Sprite UnknownMark;
        public Sprite ConfirmedMark;

        [Header("Symptoms")]
        [FormerlySerializedAs("Entries"), SerializeField] private SymptomVisualMetadata[] m_Entries;
        [NonSerialized] private SymptomVisualMetadata[] m_SymptomMap = new SymptomVisualMetadata[Symptom.MaxTypes];

        public SymptomVisualMetadata GetEntry(SymptomType symptom)
        {
            return m_SymptomMap[(int) symptom];
        }

        #region IRegistration

        public void OnDeregister()
        {
        }

        public void OnRegister()
        {
            foreach(var entry in m_Entries) {
                m_SymptomMap[(int)entry.SymptomType] = entry;
            }
        }

        #endregion // IRegistration
    }
}
