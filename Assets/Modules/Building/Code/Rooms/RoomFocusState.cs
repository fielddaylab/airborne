using System;
using System.Collections;
using BeauRoutine;
using BeauUtil.Debugger;
using FieldDay;
using FieldDay.SharedState;
using UnityEngine;

namespace Airborne.Building 
{
    public class RoomFocusState : SharedStateComponent {
        [NonSerialized] public int ActiveRoomIndex = -1;
        [NonSerialized] public RoomInstance CachedActiveRoomInstance = null;

        [NonSerialized] public Routine RoomSwitchRoutine;
        [NonSerialized] public RoomDirtyFlags DirtyFlags;
    }

    [Flags]
    public enum RoomDirtyFlags : uint {
        ResidentAmbient = 0x01
    }
    
    static public partial class BuildingUtility {
        static public void EnableRoom(RoomInstance room) {
            for (int i = 0; i < room.RenderElements.Length; i++) {
                room.RenderElements[i].OnRoomEnabled();
            }
        }

        static public void EnableRoomCamera(RoomInstance room) {
            if (room.CameraBounds) {
                Find.State(out CameraFocusState focusState);
                CameraFocusUtility.SetRail(focusState, room.CameraBounds);
                CameraFocusUtility.SnapToTarget(focusState);
            }
        }

        static public void DisableRoom(RoomInstance room) {
            for (int i = 0; i < room.RenderElements.Length; i++) {
                room.RenderElements[i].OnRoomDisabled();
            }
        }

        static public bool SetActiveRoomIndex(RoomFocusState state, BuildingManifest manifest, int roomIndex) {
            Assert.NotNullOrDestroyed(state);
            Assert.True(roomIndex >= 0 && roomIndex < manifest.Rooms.Length, "Room index {0} out of bounds", roomIndex);

            if (roomIndex != state.ActiveRoomIndex) {
                if (state.CachedActiveRoomInstance) {
                    DisableRoom(state.CachedActiveRoomInstance);
                }
                state.ActiveRoomIndex = roomIndex;
                state.CachedActiveRoomInstance = manifest.Rooms[roomIndex];
                EnableRoom(state.CachedActiveRoomInstance);
                return true;
            }

            return false;
        }
    }
}