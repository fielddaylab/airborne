using BeauUtil;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Airborne
{
    public class MapRoom : MonoBehaviour
    {
        public int RoomIndex;
        public TMP_Text RoomNameText;
        public MapPositionGroup ResidentPositions;
        public MapPositionGroup FeaturePositions;
        public MapPositionGroup MeterPositions;

        public Transform UnknownOverlayGroup;

        [HideInInspector] public List<StringHash32> ResidentsToAccommodate = new List<StringHash32>(); // transitory
        [HideInInspector] public List<StringHash32> FeaturesToAccommodate = new List<StringHash32>(); // non-transitory
    }
}
