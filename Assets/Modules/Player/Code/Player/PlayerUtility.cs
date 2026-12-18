using System;
using Airborne.Building;
using Airborne.Scenario;
using Airborne.Schedule;
using FieldDay;
using FieldDay.Scripting;
using FieldDay.UI;
using UnityEngine;

namespace Airborne.Player {
    static public class PlayerUtility {
        static public bool CanPlayerInteract(PlayerController controller, TimeState timeState) {
            return timeState.FlowMode == TimeFlowMode.Playing & controller.Input.IsInputEnabled();
        }

        static public bool CanPlayerMove(PlayerController controller, TimeState timeState) {
            return timeState.FlowMode == TimeFlowMode.Playing & controller.Input.IsInputEnabled();
        }

        static public void SnapPlayerToLocation(PlayerController controller, RoomFocusState focusState, BuildingManifest manifest, byte roomIndex, byte postIndex) {
            RoomInstance roomInstance = manifest.Rooms[roomIndex];

            if (BuildingUtility.SetActiveRoomIndex(focusState, manifest, roomIndex)) {
                BuildingUtility.EnableRoomCamera(Find.State<CameraFocusState>(), roomInstance);
            }

            Find.State<BuildingState>().Player.RoomIndex = roomIndex;

            BuildingUtility.SnapObjectToPost(controller.transform, manifest, roomIndex, postIndex);
        }

        static public void UpdateActiveRoomFromLocation(PlayerController controller, RoomFocusState focusState, BuildingManifest manifest) {
            int roomIndex = BuildingLookup.GetRoomIndexClosestToPoint(manifest, controller.transform.position);
            RoomInstance roomInstance = manifest.Rooms[roomIndex];

            if (BuildingUtility.SetActiveRoomIndex(focusState, manifest, roomIndex)) {
                BuildingUtility.EnableRoomCamera(Find.State<CameraFocusState>(), roomInstance);
            }

            Find.State<BuildingState>().Player.RoomIndex = (byte) roomIndex;
        }
    }
}