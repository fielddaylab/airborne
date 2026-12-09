using FieldDay.Assets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Airborne.Features
{
    [CreateAssetMenu(menuName = "Airborne/Feature Definition")]
    public sealed class FeatureDefinition : NamedAsset
    {
        // Visuals for enabled toggle
        public Sprite OnIcon, OffIcon;
        public Color OnColor, OffColor;
    }
}
