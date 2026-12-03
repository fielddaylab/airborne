using BeauUtil.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Airborne
{
    public class TimelineSlot : MonoBehaviour
    {
        public Graphic DataBG;
        public Graphic IconBG;
        public Image Icon;
        public VTSDataContainer DataContainer;
    }

    public static class TimelineSlotUtility
    {
        public static void SetIconGroupVisible(TimelineSlot slot, bool visible)
        {
            slot.IconBG.enabled = slot.Icon.enabled = visible;
        }
    }
}
