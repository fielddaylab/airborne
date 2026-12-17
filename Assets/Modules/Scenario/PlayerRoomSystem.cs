using Airborne.Building;
using Airborne.Inventory;
using Airborne.Schedule;
using BeauUtil;
using FieldDay;
using FieldDay.Collections;
using FieldDay.Scripting;
using FieldDay.Systems;

namespace Airborne.Scenario {
    public sealed class PlayerRoomSystem : SystemComponent {
        public override unsafe void RegisterSystems(ref SystemRegistrationTable ecs) {
            ecs.Register(&UpdatePlayerObservations,
                new SysUpdate(FieldDay.GameLoopPhase.LateUpdate, -800),
                new SysPermissions()
                    .ReadWriteShared<RoomFocusState>()
                    .ReadShared<BuildingState>()
                    .ReadShared<BuildingManifest>()
                    .ReadShared<TimeState>()
                    .ReadWriteShared<InventoryState>());
        }

        static private void UpdatePlayerObservations(float dt) {
            Find.State(out RoomFocusState roomState, out BuildingState buildingState, out BuildingManifest manifest, out TimeState timeState);
            Find.State(out InventoryState inventory);

            if (timeState.Phase != TimePhase.InLoop) {
                return;
            }

            if (FlagSet.Consume(ref roomState.DirtyFlags, RoomDirtyFlags.PlayerInRoom)) {
                FlagSet.Consume(ref roomState.DirtyFlags, RoomDirtyFlags.TimeChanged);
                ScenarioUtility.CollectAutomaticObservationsInCurrentRoom(buildingState, manifest, inventory, timeState, roomState);
                TriggerEnteredRoom(timeState, roomState.CachedActiveRoomInstance.Id);
            }

            if (FlagSet.Consume(ref roomState.DirtyFlags, RoomDirtyFlags.TimeChanged)) {
                ScenarioUtility.CollectAutomaticObservationsInCurrentRoom(buildingState, manifest, inventory, timeState, roomState);
            }
        }

        static private void TriggerEnteredRoom(TimeState timeState, StringHash32 roomName) {
            using (var t = TempVarTable.Alloc()) {
                t.Set("hourIndex", timeState.CurrentHourIndex);
                t.Set("loopType", timeState.LoopType == TimeLoopType.Investigation ? "Investigation" : "Mitigation");
                t.Set("roomName", roomName);
                ScriptUtility.Trigger("OnEnterRoom", t);
            }
        }
    }
}