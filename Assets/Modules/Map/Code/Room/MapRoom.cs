using BeauUtil;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Airborne
{
    public class MapRoom : MonoBehaviour
    {
        [NonSerialized] public int RoomIndex;
        public SerializedHash32 RoomName;
        public TMP_Text RoomNameText;
        public Image RoomIcon;
        public MapPositionGroup ResidentPositions;
        public MapPositionGroup FeaturePositions;
        public MapPositionGroup MeterPositions;

        public Transform UnknownOverlayGroup;
        public Transform MissingMeterGroup;

        public Transform ConcentrationOverlayGroup;
        public Image ConcentrationOverlayImg;

        [HideInInspector] public List<StringHash32> ResidentsToAccommodate = new List<StringHash32>(); // transitory
        [HideInInspector] public List<StringHash32> MetersToAccommodate = new List<StringHash32>(); // transitory
        [HideInInspector] public List<StringHash32> FeaturesToAccommodate = new List<StringHash32>(); // non-transitory
    }
}
