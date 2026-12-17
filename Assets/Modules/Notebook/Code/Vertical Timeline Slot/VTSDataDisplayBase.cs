using Airborne.Pollutants;
using Airborne.Schedule;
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
        public bool IsHiddenOrNotDefined;
    }

    public struct VTSResidentData
    {
        public StringHash32 ResidentId;
        public int RoomIndex;
        public bool HasObservedResident;
        public bool HasObservedSymptom;
        public Symptom Symptom;
        public StringHash32 ScriptNode;
    }

    public struct VTSMeterData
    {
        public StringHash32 MeterId; // used to look up feature-specific sprites and color schemes
        public int Measurement; // -1 sentinel value for none recorded
        public int RoomIndex;
        public bool IsHiddenOrNotDefined;
        public Color Color;
    }

    public class VTSDataDisplayBase : MonoBehaviour
    {
        public RectTransform Rect;
    }

    public static class VTSDataDisplayUtility
    {
        public static void HideDisplay(VTSDataDisplayBase display)
        {
            display.gameObject.SetActive(false);
        }

        public static void ShowDisplay(VTSDataDisplayBase display)
        {
            display.gameObject.SetActive(true);
        }
    }
}
