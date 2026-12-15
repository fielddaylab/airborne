#if UNITY_EDITOR || DEVELOPMENT || DEVELOPMENT_BUILD
#define SIM_VALIDATE_DETERMINISM
#endif // UNITY_EDITOR || DEVELOPMENT || DEVELOPMENT_BUILD

using System.Collections;
using Airborne.Building;
using Airborne.Inventory;
using Airborne.Pollutants;
using Airborne.Schedule;
using BeauUtil.Debugger;
using FieldDay;
using FieldDay.Collections;
using FieldDay.Scripting;
using FieldDay.Systems;

namespace Airborne.Scenario {
    public sealed class HourLoadSystem : SystemComponent {
        public override unsafe void RegisterSystems(ref SystemRegistrationTable ecs) {
            ecs.Register(&Update,
                new SysUpdate(GameLoopPhase.Update, 500),
                new SysPermissions()
                    .ReadWriteShared<TimeState>()
                    .ReadWriteShared<Simulator>()
                    .ReadWriteShared<BuildingState>()
                    .ReadShared<BuildingManifest>()
                    .ReadWriteShared<ActorScheduler>()
                    .ReadShared<TimeScheduler>()
                    .ReadShared<BuildingScenario>()
                    .ReadShared<SimulationCache>()
                    .ReadWriteShared<InventoryState>()
            );
        }

        static private void Update(float dt) {
            Find.State(out TimeState timeState);

            if (timeState.QueuedActions == 0 || timeState.LoadRoutine) {
                return;
            }

            Find.State(out SimulationCache cache, out Simulator sim, out BuildingState building, out BuildingManifest manifest);
            Find.State(out ActorScheduler scheduler, out TimeScheduler time, out BuildingScenario scenario, out InventoryState inv);

            if (FlagSet.Consume(ref timeState.QueuedActions, TimeActionFlags.ResetLoop)) {
                Log.Msg("[HourLoadSystem] Resetting loop...");

                ScenarioUtility.WriteInitialDataForLoop(scheduler, sim, inv, timeState, building);
                ScenarioUtility.ApplyActorSchedulesToState(0, scheduler, building, ActorScheduleApplyMode.ForceUpdateVisuals);
                ScenarioUtility.ExecuteResidentScripts(building);

                bool rewind = FlagSet.Consume(ref timeState.QueuedActions, TimeActionFlags.Option_Rewind);
                bool rewindPlayer = FlagSet.Consume(ref timeState.QueuedActions, TimeActionFlags.Option_RewindPlayer);

                Assert.True(timeState.QueuedActions == 0, "ResetLoop cannot coincide with other queued time actions");

                if (rewind) {
                    TimeRewindMode mode = rewindPlayer ? TimeRewindMode.RewindPlayerPosition : TimeRewindMode.Default;
                    timeState.LoadRoutine.Replace(timeState, TimeChangeRoutines.ExecuteRewindEffect(mode));
                    timeState.LoadRoutine.TryManuallyUpdate(0);
                }
            }

            if (FlagSet.Consume(ref timeState.QueuedActions, TimeActionFlags.LoadHour)) {
                Log.Msg("[HourLoadSystem] Loading hour {0}...", timeState.CurrentHourIndex);
                int advanceCount = timeState.CurrentHourIndex - sim.TickCount;

                bool forceCache = FlagSet.Consume(ref timeState.QueuedActions, TimeActionFlags.Option_ForceCache); // use force cache flag
                forceCache |= advanceCount < 0; // skip simulation if rewinding
                forceCache &= timeState.LoopType != TimeLoopType.Mitigation; // can't skip simulation during mitigation

                if (forceCache) {
                    SimulatorUtility.UnpackFromCache(cache, sim, timeState.CurrentHourIndex);
                } else {
                    Assert.True(advanceCount == 0 || advanceCount == 1, "Hour difference must be either 0 or 1 for LoadHour to work properly!");

                    if (advanceCount == 1) {
#if SIM_VALIDATE_DETERMINISM
                        ScenarioUtility.CheckForResidentDisruptions(scheduler, building, sim.TickCount);
                        ScenarioUtility.CheckForSimulationDisruptions(scheduler, building, sim.TickCount);
#endif // SIM_VALIDATE_DETERMINISM

                        if (timeState.LoopType == TimeLoopType.Investigation) {
#if SIM_VALIDATE_DETERMINISM
                            Assert.False(ScenarioUtility.AreResidentsOrItemsDisrupted(building), "Residents or items have been disrupted in Investigation Phase");
                            Assert.False(ScenarioUtility.AreSimulationElementsDisrupted(building), "Passages or features have been disrupted in Investigation Phase");

                            ScenarioUtility.PrepareAndTickSimulation(sim, building);
                            SimulatorUtility.ValidateWithCache(cache, sim);
#else
                            SimulatorUtility.UnpackFromCache(cache, sim, timeState.CurrentHourIndex);
#endif // SIM_VALIDATE_DETERMINISM
                        } else if (timeState.LoopType == TimeLoopType.Mitigation) {
                            ScenarioUtility.PrepareAndTickSimulation(sim, building);
#if SIM_VALIDATE_DETERMINISM
                            if (!ScenarioUtility.AreSimulationElementsDisrupted(building)) {
                                SimulatorUtility.ValidateWithCache(cache, sim);
                            }
#endif // SIM_VALIDATE_DETERMINISM
                        }
                    }
                }

                ScenarioUtility.ApplyActorSchedulesToState(timeState.CurrentHourIndex, scheduler, building, ActorScheduleApplyMode.UpdateVisuals);
                ScenarioUtility.ExecuteResidentScripts(building);

                Assert.True(timeState.QueuedActions == 0, "ResetLoop cannot coincide with other queued time actions");

                TimeLoadMode loadMode = TimeLoadMode.Refresh;
                if (advanceCount < 0) {
                    loadMode = TimeLoadMode.Backward;
                } else if (advanceCount > 0) {
                    loadMode = TimeLoadMode.Forward;
                }

                timeState.LoadRoutine.Replace(timeState, TimeChangeRoutines.ExecuteHourLoadEffect(loadMode));
                timeState.LoadRoutine.TryManuallyUpdate(0);
            }

            if (FlagSet.Consume(ref timeState.QueuedActions, TimeActionFlags.FinishLoop)) {
                Log.Msg("[HourLoadSystem] Finishing loop...");

                Assert.True(timeState.QueuedActions == 0, "FinishLoop cannot coincide with other queued time actions");

                timeState.LoadRoutine.Replace(timeState, TimeChangeRoutines.ExecuteLoopEndffect(timeState.LoopType));
                timeState.LoadRoutine.TryManuallyUpdate(0);
            }

            if (FlagSet.Consume(ref timeState.QueuedActions, TimeActionFlags.StartLoop)) {
                Log.Msg("[HourLoadSystem] Starting loop...");

                Assert.True(timeState.QueuedActions == 0, "StartLoop cannot coincide with other queued time actions");

                timeState.LoadRoutine.Replace(timeState, TimeChangeRoutines.ExecuteLoopStartEffect(timeState.LoopType));
                timeState.LoadRoutine.TryManuallyUpdate(0);
            }

            Assert.True(timeState.QueuedActions == 0, "Actions set but not consumed: {0}", timeState.QueuedActions);
        }
    }
}