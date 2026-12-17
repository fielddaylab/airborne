using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Airborne
{
    public class MeterTick : MonoBehaviour
    {
        public Image MeterImage;
        public Image Slash;

        public Sprite MeterFilled, MeterEmpty;

        public void SetFilled(bool filled)
        {
            MeterImage.sprite = filled ? MeterFilled : MeterEmpty;
            Slash.enabled = !filled;
        }
    }
}
