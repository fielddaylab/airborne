using FieldDay.SharedState;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Airborne
{
    public class MapVisualsLookup : SharedStateComponent
    {
        public Sprite PassageOpen;
        public Sprite PassageClosed;
        public Sprite WindowOpen;
        public Sprite WindowClosed;
        public Sprite DoorOpen;
        public Sprite DoorClosed;
        public Sprite StairsDownOpen;
        public Sprite StairsDownClosed;
        public Sprite StairsUpOpen;
        public Sprite StairsUpClosed;
        public Sprite VentOpen;
        public Sprite VentClosed;

        public Sprite PassageBGOpen;
        public Sprite PassageBGClosed;

        public Sprite RoomUnknown;

        public Color COColor;
        public Color O3Color;
        public Color VOCColor;
        public Color NOXColor;

        public Sprite DefaultResidentIcon;
        public Sprite DefaultPassageIcon;
    }

    public static class MapVisualsLookupUtility
    {
        public static Color GetColorFromPollutantIndex(MapVisualsLookup lookup, int pollutantIndex)
        {
            if (pollutantIndex == 0)
            {
                return lookup.COColor;
            }
            else if (pollutantIndex == 1)
            {
                return lookup.O3Color;
            }
            else if (pollutantIndex == 2)
            {
                return lookup.VOCColor;
            }
            else if (pollutantIndex == 3)
            {
                return lookup.NOXColor;
            }

            return Color.white;
        }

        public static string GetLabelFromPollutantIndex(MapVisualsLookup lookup, int pollutantIndex)
        {
            if (pollutantIndex == 0)
            {
                return "CO";
            }
            else if (pollutantIndex == 1)
            {
                return "O3";
            }
            else if (pollutantIndex == 2)
            {
                return "VO"; ;
            }
            else if (pollutantIndex == 3)
            {
                return "NOX";
            }

            return string.Empty;
        }
    }
}
