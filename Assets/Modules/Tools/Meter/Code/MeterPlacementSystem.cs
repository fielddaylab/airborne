using Airborne.Building;
using Airborne.Inventory;
using Airborne.Scenario;
using Airborne.Schedule;
using BeauUtil;
using BeauUtil.Debugger;
using FieldDay;
using FieldDay.SharedState;
using FieldDay.Systems;
using System;
using UnityEngine;

namespace Airborne.Tools {
    public sealed class MeterPlacementSystem : SystemComponent {
        public override unsafe void RegisterSystems(ref SystemRegistrationTable ecs) {
            ecs.Register(&Update,
                new SysUpdate(FieldDay.GameLoopPhase.LateUpdate, 6000),
                new SysPermissions()
                    .ReadWriteShared<MeterPlacementState>()
                    .ReadWriteShared<InventoryState>()
                    .ReadWriteShared<BuildingState>()
                    .ReadShared<BuildingManifest>()
                    .ReadShared<BuildingScenario>()
                    .ReadWrite<MeterInstance>()
                    .ReadShared<TimeState>());
        }
        
        static private void Update(float dt) {
            Find.State(out MeterPlacementState placeQueue, out InventoryState inventoryState, out BuildingState buildingState, out BuildingManifest manifest);
            Find.State(out BuildingScenario scenario, out TimeState timeState);

            if (!placeQueue.MeterPlacementRequested) {
                return;
            }

            placeQueue.MeterPlacementRequested = false;

            if (timeState.Phase != TimePhase.InLoop || timeState.LoopType != TimeLoopType.Investigation) {
                Log.Warn("[MeterPlacementSystem] Requested meter placement, but not in acive investigation loop");
                return;
            }

            if (inventoryState.MetersUsed >= scenario.MaxMeters) {
                Log.Warn("[MeterPlacementSystem] Requested meter placement, but already at max for scenario");
                return;
            }

            byte metersInRoom = MeterPlacementUtility.ComputeUsedPollutantMetersInRoom(buildingState.Meters, placeQueue.RequestedMeterRoomIndex);
            if ((metersInRoom & (1u << placeQueue.RequestedMeterPollutantIndex)) != 0) {
                Log.Warn("[MeterPlacementSystem] Requested meter placement, but meter for pollutant {0} already present in room {1}", placeQueue.RequestedMeterPollutantIndex, placeQueue.RequestedMeterRoomIndex);
                return;
            }

            int postIndex = MeterPlacementUtility.FindBestMeterPostInRoom(manifest, buildingState, placeQueue.RequestedMeterRoomIndex, placeQueue.RequestedMeterPosition);

            int meterIndex = inventoryState.MetersUsed++;
            ref MeterPlacementRecord placeRecord = ref inventoryState.Meters[meterIndex];
            placeRecord.RoomIndex = (byte)placeQueue.RequestedMeterRoomIndex;
            placeRecord.PostIndex = (byte)postIndex;
            placeRecord.PollutantIndex = (byte)placeQueue.RequestedMeterPollutantIndex;

            MeterPlacementUtility.CopyInventoryMeterToRuntime(placeRecord, ref buildingState.Meters[meterIndex]);
            BuildingUtility.AllocateMeter(manifest, meterIndex, buildingState.Meters[meterIndex]);

            PollutantPageUtility.UpdateMeterPlacementVisuals(Find.State<PollutantPage>());
        }
    }
}