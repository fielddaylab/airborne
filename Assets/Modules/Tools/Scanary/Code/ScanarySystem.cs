using Airborne.Building;
using Airborne.Pollutants;
using Airborne.Schedule;
using FieldDay;
using FieldDay.Systems;
using UnityEngine;

namespace Airborne {
    public sealed class ScanarySystem : SystemComponent {
        public override unsafe void RegisterSystems(ref SystemRegistrationTable ecs) {
            ecs.Register(&Update,
                new SysUpdate(FieldDay.GameLoopPhase.LateUpdate, 0),
                new SysPermissions()
                    .ReadWriteShared<RoomFocusState>()
                    .ReadShared<BuildingState>()
                    .ReadShared<BuildingManifest>()
                    .ReadShared<TimeState>());
        }

        private static void Update(float deltaTime) {
            Find.State(out Simulator sim, out RoomFocusState room, out ScanaryState scanary);

            if (sim.TickCount == scanary.CurrTick && room.ActiveRoomIndex == scanary.CurrRoomIndex) {
                return;
            }
            scanary.CurrTick = sim.TickCount;
            scanary.CurrRoomIndex = room.ActiveRoomIndex;

            ScanaryUtility.SetScanary(scanary, Find.GlobalAsset<ScanaryVisualsConfig>(), sim);
        }
    }
}