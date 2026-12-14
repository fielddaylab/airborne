using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Airborne
{
    public class UIMeterDisplay : MonoBehaviour
    {
        public Image FrameImg;
        public TMP_Text Label;
        public MeterBlock[] Blocks;
    }

    public static class UIMeterUtility
    {
        public static void Populate(UIMeterDisplay display, MapVisualsLookup lookup, int pollutantIndex, int pollutantLevel)
        {
            // set label
            Color meterColor = MapVisualsLookupUtility.GetColorFromPollutantIndex(lookup, pollutantIndex);
            display.Label.color = meterColor;
            display.Label.SetText(MapVisualsLookupUtility.GetLabelFromPollutantIndex(lookup, pollutantIndex));

            // set meter blocks and color
            for (int i = 0; i < display.Blocks.Length; i++)
            {
                MeterUtility.SetMeterBlock(display.Blocks[i], i < pollutantLevel, meterColor);
            }
        }
    }
}
