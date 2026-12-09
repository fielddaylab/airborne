using System;
using Airborne.Building;
using Airborne.Schedule;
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
    }
}