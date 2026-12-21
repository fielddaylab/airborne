using System;


namespace Airborne {
    
    static public class LayerMasks {
        
        // Layer 0: Default
        public const int Default_Index = 0;
        public const int Default_Mask = 1;
        // Layer 1: TransparentFX
        public const int TransparentFX_Index = 1;
        public const int TransparentFX_Mask = 2;
        // Layer 2: Ignore Raycast
        public const int IgnoreRaycast_Index = 2;
        public const int IgnoreRaycast_Mask = 4;
        // Layer 4: Water
        public const int Water_Index = 4;
        public const int Water_Mask = 16;
        // Layer 5: UI
        public const int UI_Index = 5;
        public const int UI_Mask = 32;
        // Layer 7: RoomBoundaries
        public const int RoomBoundaries_Index = 7;
        public const int RoomBoundaries_Mask = 128;
        // Layer 10: NPC
        public const int NPC_Index = 10;
        public const int NPC_Mask = 1024;
        // Layer 11: Player
        public const int Player_Index = 11;
        public const int Player_Mask = 2048;
        // Layer 12: Interactable
        public const int Interactable_Index = 12;
        public const int Interactable_Mask = 4096;
        // Layer 13: InteractionSensor
        public const int InteractionSensor_Index = 13;
        public const int InteractionSensor_Mask = 8192;
        // Layer 14: ScreenInteractable
        public const int ScreenInteractable_Index = 14;
        public const int ScreenInteractable_Mask = 16384;
        // Layer 15: WorldUI
        public const int WorldUI_Index = 15;
        public const int WorldUI_Mask = 32768;
    }
    static public class SortingLayers {
        
        // Layer Background
        public const int Background = 1480876561;
        // Layer Shadows
        public const int Shadows = -1011831545;
        // Layer NPC
        public const int NPC = -792910007;
        // Layer Default
        public const int Default = 0;
        // Layer Foreground
        public const int Foreground = -799971701;
        // Layer WorldUI
        public const int WorldUI = 29713035;
        // Layer CanvasUI
        public const int CanvasUI = -934284559;
        // Layer PopupUI
        public const int PopupUI = -1403839063;
        // Layer SharedUI
        public const int SharedUI = -54130961;
        // Layer System
        public const int System = 533871497;
    }
    static public class UnityTags {
        
        // Tag Untagged
        public const string Untagged = "Untagged";
        // Tag Respawn
        public const string Respawn = "Respawn";
        // Tag Finish
        public const string Finish = "Finish";
        // Tag EditorOnly
        public const string EditorOnly = "EditorOnly";
        // Tag MainCamera
        public const string MainCamera = "MainCamera";
        // Tag Player
        public const string Player = "Player";
        // Tag GameController
        public const string GameController = "GameController";
    }
}