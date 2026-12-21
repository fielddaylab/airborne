using Airborne.Building;
using Airborne.Inventory;
using Airborne.Pollutants;
using Airborne.Schedule;
using BeauUtil;
using FieldDay;
using FieldDay.Systems;


namespace Airborne
{
    public class MapVisualsUpdateSystem : SystemComponent
    {
        public override unsafe void RegisterSystems(ref SystemRegistrationTable ecs)
        {
            ecs.Register(&ProcessWork,
                new SysUpdate(GameLoopPhase.Update, 100),
                new SysPermissions()
                    .ReadWriteShared<MapVisualsState>()
                    .ReadShared<BuildingState>()
                    .ReadShared<BuildingManifest>()
                    .ReadShared<ActorScheduler>()
                    .ReadShared<InventoryState>()
                    .ReadShared<TimeState>()
                    .ReadShared<FilesUi>()
                    .ReadShared<InventoryState>()
                    .ReadShared<ScrubbableTimeState>()
                    .ReadWriteShared<MapVisualsPools>()
                    .ReadShared<MapVisualsLookup>()
            );
        }

        static private void ProcessWork(float deltaTime)
        {
            Find.State(out MapVisualsState visualsState);
            Find.State(out BuildingState buildingState);
            Find.State(out BuildingManifest buildingManifest);
            Find.State(out ActorScheduler scheduler);
            Find.State(out InventoryState inventory);
            Find.State(out TimeState timeState);
            Find.State(out FilesUi filesUi);
            Find.State(out ScrubbableTimeState scrubbableTimeState);
            Find.State(out MapVisualsPools visualsPools);
            Find.State(out MapVisualsLookup visualsLookup);

            bool inventoryDirty = inventory.DirtyBits != 0; // TODO: ensure these get cleared in a timely manner

            if ((visualsState.VisualsNeedUpdate || inventoryDirty) && filesUi.IsOpen)
            {
                // update visuals (pull from BuildingState, InventoryState, and ActorScheduler)

                // differentiate between when using timeState and scrubbableTimeState for the visuals
                int currHourIndex = scrubbableTimeState.Scrubbing ? scrubbableTimeState.CurrentHourIndex : timeState.CurrentHourIndex;

                // clear transient visuals
                for (int i = 0; i < buildingManifest.Rooms.Length; i++)
                {
                    MapVisualsUtility.ClearTransientRoomVisuals(visualsState, i);
                }

                // update residents
                for (int i = 0; i < buildingManifest.Residents.Length; i++)
                {
                    StringHash32 residentId = BuildingLookup.GetResidentId(buildingManifest, i);
                    Resident residentInstance = buildingManifest.Residents[i];
                    ResidentTimeline residentTimeline = scheduler.DefaultResidentTimelines[i]; // TODO: ensure timelines are indexed the same (residents in the same order) as building manifest and buildingState
                    ResidentInventory residentInventory = inventory.Residents[i];
                    MapVisualsUtility.RefreshResidentVisuals(visualsState, residentId, residentTimeline[currHourIndex], (residentInventory.ObservedPositionMask & (1 << currHourIndex)) != 0, (residentInventory.ObservedSymptomOrDialogueMask & (1 << currHourIndex)) != 0);
                }

                // update features
                for (int i = 0; i < buildingManifest.Features.Length; i++)
                {
                    StringHash32 featureId = BuildingLookup.GetFeatureId(buildingManifest, i);
                    FeatureTimeline featureTimeline = scheduler.DefaultFeatureTimelines[i];
                    bool isEnabled = ((featureTimeline.EnabledMask >> currHourIndex) & 1) == 1;
                    bool isObserved = inventory.FeaturesObserved.IsSet(i);
                    FeatureInstance featureInstance = buildingManifest.Features[i];
                    MapVisualsUtility.RefreshFeatureVisuals(visualsState, featureId, isEnabled, isObserved, featureInstance.MapElement.ActiveStateIcons);
                }

                // update passages
                for (int i = 0; i < buildingManifest.Passages.Length; i++)
                {
                    StringHash32 passageId = BuildingLookup.GetPassageId(buildingManifest, i);
                    PassageTimeline passageTimeline = scheduler.DefaultPassageTimelines[i];
                    PassageInstance passageInstance = buildingManifest.Passages[i];
                    bool isOpen = ((passageTimeline.EnabledMask >> currHourIndex) & 1) == 1;
                    bool isObserved = inventory.PassagesRevealedBits.IsSet(i);

                    if (!visualsState.TwoIconPassagesMask.IsSet(i))
                    {
                        MapVisualsUtility.RefreshPassageVisuals(visualsState, passageId, isOpen);
                    }
                    else
                    {
                        // split into source and target (each uses a separate visual)
                        StringHash32 srcId, targetId;
                        MapPassageUtility.SplitPassageIntoUniqueIds(buildingManifest, i, out srcId, out targetId);
                        MapVisualsUtility.RefreshPassageVisuals(visualsState, srcId, isOpen);
                        MapVisualsUtility.RefreshPassageVisuals(visualsState, targetId, isOpen);
                    }
                }

                // update meters
                for (int i = 0; i < buildingState.Meters.Length; i++)
                {
                    int roomIndex = buildingState.Meters[i].RoomIndex;

                    if (roomIndex == BuildingConsts.NullIndex) { continue; }

                    RecordedRoomLevels roomLevels = inventory.Rooms[roomIndex].RoomLevels;
                    var currRoomLevel = roomLevels[currHourIndex];

                    StringHash32 meterId;

                    int p = buildingState.Meters[i].PollutantIndex;
                    meterId = MapVisualsUtility.ConstructMeterId(i);
                    MapVisualsUtility.RefreshMeterVisuals(visualsState, visualsPools, visualsLookup, meterId, p, currRoomLevel[p], roomIndex, i);
                }

                // update pollutants
                int selectedPollutantIndex = Find.State<PollutantPage>().CurrentTabIndex;
                for (int i = 0; i < inventory.Rooms.Length; i++)
                {
                    RecordedRoomLevels roomLevels = inventory.Rooms[i].RoomLevels;
                    var currRoomLevel = roomLevels[currHourIndex];

                    MapVisualsUtility.RefreshPollutantVisuals(visualsState, visualsLookup, inventory, buildingManifest, i, currHourIndex, selectedPollutantIndex, currRoomLevel[selectedPollutantIndex]);
                }

                // update rooms
                for (int i = 0; i < buildingManifest.Rooms.Length; i++)
                {
                    MapVisualsUtility.RefreshRoomVisuals(visualsState, inventory, i);
                }

                visualsState.VisualsNeedUpdate = false;
            }
        }
    }
}