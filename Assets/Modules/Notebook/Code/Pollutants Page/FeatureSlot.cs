using Airborne.Features;
using Airborne.Pollutants;
using FieldDay;
using UnityEngine;
using UnityEngine.UI;

namespace Airborne
{
    public class FeatureSlot : MonoBehaviour
    {
        public Image BG;
        public Image Icon;
        public Image UnknownMark;
        public Image OffMark;

        public bool ShowEmptySlot = false;

        private void Awake()
        {
            if (UnknownMark)
            {
                UnknownMark.enabled = false;
            }

            if (OffMark)
            {
                OffMark.enabled = false;
            }
        }

        public void Populate(in FeatureType data)
        {
            Find.GlobalAsset(out FeatureVisualsConfig featureVisuals);

            if (data == FeatureType.None)
            {
                Icon.enabled = false;
                if (ShowEmptySlot)
                {
                    BG.sprite = featureVisuals.EmptyBackground;
                    BG.enabled = true;
                }
                else
                {
                    BG.enabled = false;
                }
                return;
            }

            // TODO: Add ability to indicate if the feature is unknown, off, etc.
            BG.sprite = featureVisuals.SolidBackground;
            BG.enabled = true;

            FeatureVisualMetadata featureMetaData = featureVisuals.GetEntry(data);
            Icon.sprite = featureMetaData.OnIcon;
            Icon.enabled = true;
        }
    }
}