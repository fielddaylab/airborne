using System.Collections;
using System.Collections.Generic;
using BeauUtil.Debugger;
using FieldDay;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Airborne
{
    public class UIMeterDisplay : MonoBehaviour
    {
        public CanvasGroup Group;
        public Image FrameImg;
        public TMP_Text Label;
        public MeterBlock[] Blocks;
    }

    public static class UIMeterUtility
    {
        public static void SetMeterValue(UIMeterDisplay meter, int value, int pollutantIndex) {
            Find.State(out MapVisualsLookup lookup);
            Color meterColor = MapVisualsLookupUtility.GetColorFromPollutantIndex(lookup, pollutantIndex);

            Assert.True(value <= 4 && value >= 0, "Invalid meter value (requires 0-4 inclusive); clamping value");
            value = Mathf.Clamp(value, 0, 4);

            for (int i = 0; i < 4; i++) {
                MeterUtility.SetMeterBlock(meter.Blocks[i], value > i, meterColor);
            }
        }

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
