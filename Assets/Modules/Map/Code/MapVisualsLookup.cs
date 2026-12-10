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
    }
}
