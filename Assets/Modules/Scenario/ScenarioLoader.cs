using System.Collections;
using System.Collections.Generic;
using Airborne.Building;
using Airborne.Inventory;
using Airborne.Player;
using Airborne.Pollutants;
using Airborne.Scenario;
using Airborne.Schedule;
using BeauRoutine;
using BeauUtil;
using BeauUtil.Debugger;
using FieldDay;
using FieldDay.Job;
using FieldDay.Scenes;
using FieldDay.Scripting;
using UnityEngine;

namespace Airborne.Scenario {
    [PreloadOrder(5000), LateInitializeOrder(10000)]
    public sealed class ScenarioLoader : SceneController {
        protected override IEnumerator<WorkSlicer.Result?> OnScenePreload() {
            Find.State(out BuildingScenario scenario, out InventoryState inv, out SimulationCache cache, out BuildingState buildingState);
            Find.State(out TimeScheduler time, out ActorScheduler actors, out BuildingManifest manifest, out Simulator sim);
            Find.State(out ResidentDialogueCache dialogueCache);

            BuildingManifestCounts counts = BuildingLookup.CountObjects(manifest);

            // initialize buffers
            Log.Msg("[BuildingLoader] Allocating buffers...");
            ScenarioUtility.AllocateBuffers(scenario, time, actors, sim, cache, inv, buildingState, dialogueCache, counts);
            yield return null;

            // build static graph
            Log.Msg("[BuildingLoader] Allocating simulation graph...");
            SimulatorUtility.AllocateGraph(sim, manifest);
            yield return null;

            // build feature table
            Log.Msg("[BuildingLoader] Building feature pollutant table...");
            ScenarioUtility.LoadFeatureContributions(scenario, manifest, sim);
            yield return null;

            // wait for scripts to finish loading
            while(ScriptDBUtility.IsLoading()) {
                yield return WorkSlicer.Result.HaltForFrame;
            }

            // run initialization script
            Log.Msg("[BuildingLoader] Building default actor schedules...");
            ScenarioUtility.LoadDefaultSchedules(time, actors, sim, ScheduleStartupType.Initialization);

            Game.Scenes.GetLoadContext(out SceneRequestContext context);
            if (context.Contains("ResumingFromSave")) {
                // TODO: load save data if we're resuming from save data
            }

            yield return null;

            // load in any meters that have already been placed
            ScenarioUtility.LoadPlacedMeters(manifest, inv, buildingState);
        }

        protected override void OnSceneEnable() {
            // run simulation result caching
            Jobs.PushLoadDependency(
                ScenarioUtility.GenerateSimulationCacheTask(),
                AsyncFlags.MainThreadOnly | AsyncFlags.HighPriority
                );

            Find.State(out CameraFocusState cameraState, out RoomFocusState roomFocus, out BuildingManifest manifest);
            Find.State(out ActorScheduler scheduler);
            PlayerController player = Find.FirstComponent<PlayerController>();
            if (player != null) {
                CameraFocusUtility.SetFocus(cameraState, player.transform);
                if (scheduler.SpawnLocation.RoomIndex == BuildingConsts.NullIndex) {
                    PlayerUtility.UpdateActiveRoomFromLocation(player, roomFocus, manifest);
                } else {
                    PlayerUtility.SnapPlayerToLocation(player, roomFocus, manifest, scheduler.SpawnLocation.RoomIndex, scheduler.SpawnLocation.PostIndex);
                }
            }
        }

        protected override void OnSceneReady() {
            Routine.Start(this, StartLevelSequence()).TryManuallyUpdate(0);
        }

        static private IEnumerator StartLevelSequence() {
            Game.Input.PauseAll();
            yield return 1;
            TimeUtility.QueueLoopStart(Find.State<TimeState>());
            Game.Input.ResumeAll();
        }
    }
}