using BeauUtil;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Airborne
{
    public struct VTSFeatureData
    {
        public StringHash32 FeatureId; // used to look up feature-specific sprites and color schemes
        public bool IsEnabled;
        public int RoomIndex;
    }

    public struct VTSMeterData
    {
        public StringHash32 MeterId; // used to look up feature-specific sprites and color schemes
        public int Measurement; // -1 sentinel value for none recorded
        public int RoomIndex;
    }

    public class VTSDataDisplayBase : MonoBehaviour
    {

    }
}
