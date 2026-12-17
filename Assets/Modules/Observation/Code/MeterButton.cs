using System;
using System.Collections;
using System.Collections.Generic;
using BeauUtil.Debugger;
using FieldDay.UI.Widgets;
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
            // todo: util for updating 1. VTM meter 2. active UI meter 3. logged observation
        }
    }
}
