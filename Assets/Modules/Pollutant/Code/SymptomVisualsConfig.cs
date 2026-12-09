using Airborne.Pollutants;
using BeauUtil;
using FieldDay;
using FieldDay.Assets;
using FieldDay.SharedState;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Airborne
{
    [Serializable]
    public struct SymptomVisualsEntry
    {
        public SymptomType SymptomType;
        public Sprite Icon;
        public string Text;
    }

    [CreateAssetMenu(menuName = "Airborne/Symptom Visuals Config")]
    public class SymptomVisualsConfig : GlobalAsset, IRegistrationCallbacks
    {
        public SymptomVisualsEntry[] Entries;

        private Dictionary<SymptomType, SymptomVisualsEntry> m_SymptomMap = new Dictionary<SymptomType, SymptomVisualsEntry>();

        public SymptomVisualsEntry GetEntry(SymptomType symptom)
        {
            m_SymptomMap.TryGetValue(symptom, out SymptomVisualsEntry entry);
            return entry;
        }

        #region IRegistration

        public void OnDeregister()
        {
        }

        public void OnRegister()
        {
            for (int i = 0; i < Entries.Length; i++)
            {
                if (m_SymptomMap.ContainsKey(Entries[i].SymptomType))
                {
                    Debug.LogError("[SymptomVisualsConfig] Duplicate entry for id " + Entries[i].SymptomType);
                    continue;
                }
                m_SymptomMap.Add(Entries[i].SymptomType, Entries[i]);
            }
        }

        #endregion // IRegistration
    }
}
