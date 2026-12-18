using UnityEngine;

namespace Airborne.Building {
    static public class BuildingConsts {
        public const byte NullIndex = 255;

        public const int MaxFloors = 3;
        public const int MaxRoomsPerFloor = 4;
        public const int MaxRooms = 16;
        
        public const int MaxPassages = 32;

        public const int MaxPostsPerRoom = 32;

        public const int MaxFeaturesPerRoom = 3;
        public const int MaxFeatures = 64;

        public const int MaxResidents = 8;

        public const int MaxPollutants = 4;
        public const int MaxHours = 8;

        public const int MaxItems = 32;
        public const int MaxClues = 32;

        public const int MaxMeters = 12;

        public const float FakeViewTilt = 65 * Mathf.Deg2Rad;
        public const float FakeViewTiltYMult = 0.422618261740699f; // cos(FakeViewTilt)
    }

    public enum BuildingObjectType : byte {
        None = 0,
        Room,
        Resident,
        Feature,
        Passage,
        Item,
        Clue,
        Meter
    }

    public struct BuildingObjectIndex {
        public BuildingObjectType Type;
        public byte Index;
    }
}