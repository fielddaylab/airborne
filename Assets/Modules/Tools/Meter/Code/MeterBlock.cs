using FieldDay;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Airborne
{
    public class MeterBlock : MonoBehaviour
    {
        public Image Img;
    }

    public static partial class MeterUtility
    {
        public static void SetMeterBlock(MeterBlock block, bool filled, Color color)
        {
            var visualsDB = Find.GlobalAsset<MeterVisualsConfig>();

            block.Img.sprite = filled ? visualsDB.MeterFilled : visualsDB.MeterEmpty;
            if (filled)
            {
                block.Img.color = color;
            }else {
                block.Img.color = Color.white;
            }
        }
    }
}
