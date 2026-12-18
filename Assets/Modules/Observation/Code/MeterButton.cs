using Airborne.Observation;
using BeauUtil.Debugger;
using FieldDay.UI.Widgets;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Airborne
{
    public class MeterButton : MonoBehaviour {
        public GuiButton Button;
        
        [NonSerialized] private int MeterLevel = -1;

        public void Init(int level) {
            MeterLevel = level;
            Button.OnClick.AddListener(OnButtonPress);
        }

        public void OnButtonPress() {
            ObservationUtility.ApplyMeterLog(MeterLevel);
        }
    }
}
