using Airborne.Pollutants;
using FieldDay;
using FieldDay.Assets;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace Airborne.Features
{
    [Serializable]
    public struct FeatureVisualMetadata
    {
        public FeatureType FeatureType;

        [Header("Display")]
        public Sprite OnIcon;
        public Sprite OffIcon;
        public Sprite UnknownIcon;
        public string DisplayLabel;
    }

    [CreateAssetMenu(menuName = "Airborne/Feature Visuals Config")]
    public class FeatureVisualsConfig : GlobalAsset, IRegistrationCallbacks
    {
        [Header("Backgrounds")]
        public Sprite SolidBackground;
        public Sprite FadeBackground;
        public Sprite EmptyBackground;

        [Header("State Marks")]
        public Sprite InvalidMark;
        public Sprite UnknownMark;
        public Sprite ConfirmedMark;

        [Header("Features")]
        [SerializeField] private FeatureVisualMetadata[] m_Entries;
        [NonSerialized] private FeatureVisualMetadata[] m_FeatureMap = new FeatureVisualMetadata[Feature.MaxTypes];

        public FeatureVisualMetadata GetEntry(FeatureType feature)
        {
            return m_FeatureMap[(int)feature];
        }

        #region IRegistration

        public void OnDeregister()
        {
        }

        public void OnRegister()
        {
            foreach (var entry in m_Entries)
            {
                m_FeatureMap[(int)entry.FeatureType] = entry;
            }
        }

        #endregion // IRegistration
    }
}
