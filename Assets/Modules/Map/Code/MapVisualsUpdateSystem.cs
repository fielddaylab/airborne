using Airborne.Building;
using Airborne.Inventory;
using Airborne.Pollutants;
using Airborne.Schedule;
using BeauUtil;
using FieldDay;
using FieldDay.Debugging;
using FieldDay.Systems;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static BeauUtil.Batch;


namespace Airborne
{
    public class MapVisualsUpdateSystem : SystemComponent
    {
        public override unsafe void RegisterSystems(ref SystemRegistrationTable ecs)
        {
            ecs.Register(&ProcessWork,
                new SysUpdate(GameLoopPhase.Update, 0),
                new SysPermissions()
                    .ReadWriteShared<MapVisualsState>()
                    .ReadShared<BuildingState>()
                    .ReadShared<BuildingManifest>()
                    .ReadShared<ActorScheduler>()
                    .ReadShared<InventoryState>()
            );
        }

        static private void ProcessWork(float deltaTime)
        {
            Find.State(out MapVisualsState visualsState);
            Find.State(out BuildingState buildingState);
            Find.State(out BuildingManifest buildingManifest);
            Find.State(out ActorScheduler scheduler);
            Find.State(out InventoryState inventory);

            if (visualsState.VisualsNeedUpdate)
            {
                // update visuals (pull from BuildingState, InventoryState, and ActorScheduler)

                // update rooms
                for (int i = 0; i < buildingManifest.Rooms.Length; i++)
                {
                    MapVisualsUtility.RefreshRoomVisuals(visualsState, i);
                }

                // update residents
                for (int i = 0; i < buildingManifest.Residents.Length; i++)
                {
                    StringHash32 residentId = BuildingLookup.GetResidentId(buildingManifest, i);
                    ResidentTimeline residentTimeline = scheduler.DefaultResidentTimelines[i]; // TODO: ensure timelines are indexed the same (residents in the same order) as building manifest and buildingState
                    MapVisualsUtility.RefreshResidentVisuals(visualsState, residentId);
                }

                // update features
                for (int i = 0; i < buildingManifest.Features.Length; i++)
                {
                    StringHash32 featureId = BuildingLookup.GetFeatureId(buildingManifest, i);
                    FeatureTimeline featureTimeline = scheduler.DefaultFeatureTimelines[i];
                    MapVisualsUtility.RefreshFeatureVisuals(visualsState, featureId);
                }

                // update passages
                for (int i = 0; i < buildingManifest.Passages.Length; i++)
                {
                    StringHash32 passageId = BuildingLookup.GetPassageId(buildingManifest, i);
                    PassageTimeline passageTimeline = scheduler.DefaultPassageTimelines[i];

                    // TODO: split into source and target for vents
                    MapVisualsUtility.RefreshPassageVisuals(visualsState, passageId);
                }

                // update meters and pollutants
                for (int i = 0; i < inventory.Rooms.Length; i++)
                {
                    RecordedRoomLevels roomLevels = inventory.Rooms[i].RoomLevels;

                    StringHash32 meterId;
                    for (int p = 0; p < BuildingConsts.MaxPollutants; p++)
                    {
                        meterId = "R" + i + "-P" + p; // R = room, P = pollutant
                        MapVisualsUtility.RefreshMeterVisuals(visualsState, meterId);
                        MapVisualsUtility.RefreshPollutantVisuals(visualsState, p);

                    }
                }

                visualsState.VisualsNeedUpdate = false;
            }
        }
    }
}