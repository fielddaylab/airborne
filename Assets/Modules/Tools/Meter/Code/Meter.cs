using System.Collections;
using System.Collections.Generic;
using BeauUtil.Debugger;
using UnityEngine;

namespace Airborne
{
    public class Meter : MonoBehaviour
    {
        public MeterBlock[] Blocks;
    }
    
    public static partial class MeterUtility
    {
        public static void SetMeterValue(Meter meter, int value)
        {
            Assert.True(value <= 4 && value >= 0, "Invalid meter value (requires 0-4 inclusive); clamping value");
            value = Mathf.Clamp(value, 0, 4);

            for (int i = 0; i < 4; i++) {
                SetMeterBlock(meter.Blocks[i], value > i);
            }
        }
    }
}
