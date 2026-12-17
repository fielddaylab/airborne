using System;
using System.Collections;
using Airborne.Player;
using Airborne.Schedule;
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
        ResidentAmbient = 0x01,
        PlayerInRoom = 0x02,
        TimeChanged = 0x04
    }
    
    static public partial class BuildingUtility {
        static public void EnableRoom(RoomInstance room) {
            for (int i = 0; i < room.RenderElements.Length; i++) {
                room.RenderElements[i].OnRoomEnabled();
            }
        }

        static public void EnableRoomCamera(CameraFocusState camera, RoomInstance room) {
            if (room.CameraBounds) {
                CameraFocusUtility.SetRail(camera, room.CameraBounds);
            }
            CameraFocusUtility.SnapToTarget(camera);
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
                state.DirtyFlags |= RoomDirtyFlags.ResidentAmbient;
                state.DirtyFlags |= RoomDirtyFlags.PlayerInRoom;
                EnableRoom(state.CachedActiveRoomInstance);
                Log.Msg("[RoomFocusState] Set active room to '{0}'", state.CachedActiveRoomInstance.Id.ToDebugString());
                return true;
            }

            return false;
        }

        static public void TransitionActiveRoom(RoomFocusState state, int roomIndex, Transform warpPlayerTo) {
            Assert.True(!state.RoomSwitchRoutine, "Cannot start a room transition while another one is active");
            state.RoomSwitchRoutine = Routine.Start(state, ActiveRoomTransitionRoutine(roomIndex, warpPlayerTo));

            Find.State(out TimeState time);
            time.PauseFlags |= TimePauseFlags.MovingBetweenRooms;

            state.RoomSwitchRoutine.TryManuallyUpdate(0);
        }

        static private IEnumerator ActiveRoomTransitionRoutine(int roomIndex, Transform warpPlayer) {
            Find.State(out RoomFocusState state, out BuildingManifest manifest);
            PlayerController controller = Find.FirstComponent<PlayerController>();

            Game.Input.PauseAll();
            
            yield return 0.5f;
            SetActiveRoomIndex(state, manifest, roomIndex);
            if (warpPlayer != null) {
                controller.transform.position = warpPlayer.position;
            }
            EnableRoomCamera(Find.State<CameraFocusState>(), manifest.Rooms[roomIndex]);
            
            yield return 0.5f;
            Game.Input.ResumeAll();
        }
    }
}