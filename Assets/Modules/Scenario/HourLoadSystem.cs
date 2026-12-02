#if UNITY_EDITOR || DEVELOPMENT || DEVELOPMENT_BUILD
#define SIM_VALIDATE_DETERMINISM
#endif // UNITY_EDITOR || DEVELOPMENT || DEVELOPMENT_BUILD

using Airborne.Building;
using Airborne.Inventory;
using Airborne.Pollutants;
using Airborne.Schedule;
using BeauUtil.Debugger;
using FieldDay;
using FieldDay.Collections;
using FieldDay.Systems;

namespace Airborne.Scenario {
    public sealed class HourLoadSystem : SystemComponent {
        public override unsafe void RegisterSystems(ref SystemRegistrationTable ecs) {
            ecs.Register(&Update,
                new SysUpdate(GameLoopPhase.LateUpdate, -1000),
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
                ScenarioUtility.WriteInitialDataForLoop(scheduler, sim, inv, timeState, building);
                ScenarioUtility.ApplyActorSchedulesToState(0, scheduler, building);

                bool rewind = FlagSet.Consume(ref timeState.QueuedActions, TimeActionFlags.Rewind);

                Assert.True(timeState.QueuedActions == 0, "ResetLoop cannot coincide with other queued time actions");

                if (rewind) {
                    // TODO: Play rewind effect
                } else {
                    // TODO: Regular initialization effect
                }
            }

            if (FlagSet.Consume(ref timeState.QueuedActions, TimeActionFlags.LoadHour)) {
                if (timeState.Phase == TimePhase.Observation) {
#if SIM_VALIDATE_DETERMINISM
                    ScenarioUtility.CheckForResidentDisruptions(scheduler, building, sim.TickCount);
                    Assert.False(ScenarioUtility.AreResidentsOrItemsDisrupted(building), "Residents or items have been disrupted in Observation Phase");

                    ScenarioUtility.CheckForSimulationDisruptions(scheduler, building, sim.TickCount);
                    Assert.False(ScenarioUtility.AreSimulationElementsDisrupted())
#else
                    SimulatorUtility.UnpackFromCache(cache, sim, timeState.CurrentHourIndex);
#endif // SIM_VALIDATE_DETERMINISM
                }

                bool wasDisrupted;
                if (SimulatorUtility.ShouldValidateWithCache) {
                    ScheduleUtility.CheckForDisruptions(scheduler, sim.TickCount);
                    wasDisrupted = ScheduleUtility.AreSimulationElementsDisrupted(scheduler);
                } else {
                    wasDisrupted = false;
                }
                
                if (timeState.Phase == TimePhase.Mitigation) {
                    int advanceCount = timeState.CurrentHourIndex - sim.TickCount;
                    Assert.True(advanceCount == 0 || advanceCount == 1, "Cannot rewind simulation in Mitigation phase");
                    if (advanceCount == 1) {
                        SimulatorUtility.ApplyPassageStates(sim, building.EnabledPassages);
                        SimulatorUtility.AccumulateFeatureContributions(sim, building.EnabledFeatures);
                        SimulatorUtility.Simulate(sim);
                        SimulatorUtility.ValidateWithCache(cache, sim);
                    }
                } else {
                    SimulatorUtility.UnpackFromCache(cache, sim, timeState.CurrentHourIndex);
                }

                ScenarioUtility.ApplyActorSchedulesToState(timeState.CurrentHourIndex, scheduler, building);

                // TODO: play hour swap

                Assert.True(timeState.QueuedActions == 0, "ResetLoop cannot coincide with other queued time actions");
            }

            if (FlagSet.Consume(ref timeState.QueuedActions, TimeActionFlags.FinishLoop)) {
                bool observation = FlagSet.Consume(ref timeState.QueuedActions, TimeActionFlags.EvaluateObservation);
                bool mitigation = FlagSet.Consume(ref timeState.QueuedActions, TimeActionFlags.EvaluateMitigation);

                // TODO: play loop end animation

                Assert.True(timeState.QueuedActions == 0, "FinishLoop cannot coincide with other queued time actions");
            }
        }
    }
}