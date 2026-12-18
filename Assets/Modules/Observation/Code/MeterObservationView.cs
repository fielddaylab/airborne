using System;
using System.Collections;
using System.Collections.Generic;
using Airborne.Pollutants;
using BeauUtil;
using FieldDay.Assets;
using FieldDay.UI.Widgets;
using TMPro;
using UnityEngine;

namespace Airborne.Observation
{
    public class MeterObservationView : ObservationView
    {
        public UIMeterDisplay Meter;
        public TMP_Text MeterLabel;
        
        [NonSerialized] public StringHash32 Pollutant;
        [NonSerialized] public int MeterIndex = -1;

        public void SetPollutantLevelView(int level, int pollutantIndex) {  // 0-4 inclusive
                                                        // todo: this will likely be more complicated with animation/sfx

            UIMeterUtility.SetMeterValue(Meter, level, pollutantIndex);
        }
    }
}
