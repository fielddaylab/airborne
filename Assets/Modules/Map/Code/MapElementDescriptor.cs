using FieldDay.Components;
using UnityEngine;

namespace Airborne.Map {
    public sealed class MapElementDescriptor : BatchedComponent {
        public Sprite DefaultIcon;
        public string DisplayLabel;

        public FeatureIconSet ActiveStateIcons;
        public FeatureColorSet ActiveStateColors;
    }
}