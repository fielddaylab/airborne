using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Airborne
{
    public class InteractableIcon : MonoBehaviour
    {
        public RectTransform Rect;
        public Image PrimaryImage;
        public Image SecondaryImage;
        public bool CanInitiateDrag;
    }
}
