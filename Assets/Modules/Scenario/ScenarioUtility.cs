using System;
using System.Collections;
using Airborne.Building;
using Airborne.Inventory;
using Airborne.Pollutants;
using Airborne.Schedule;
using Airborne.Tools;
using BeauUtil;
using BeauUtil.Debugger;
using FieldDay;
using FieldDay.Debugging;
using FieldDay.Scripting;

namespace Airborne.Scenario {
    static public partial class ScenarioUtility {
        #region Initialization

        static public void AllocateBuffers(BuildingScenario scenario, TimeScheduler timeScheduler, ActorScheduler actorScheduler, Simulator simulator, SimulationCache cache, InventoryState inv, BuildingState buildingState, ResidentDialogueCache dialogueCache, BuildingManifestCounts objectCounts) {
            BuildingUtility.AllocateStateBuffers(buildingState, objectCounts, scenario.MaxMeters);
            ScheduleUtility.AllocateTimelineBuffers(actorScheduler, objectCounts.ResidentCount, objectCounts.FeatureCount, objectCounts.PassageCount);
            SimulatorUtility.AllocatePollutantBuffers(simulator, objectCounts.RoomCount, objectCounts.FeatureCount, scenario.Pollutants.Length);
            SimulatorUtility.AllocateCache(cache, objectCounts.RoomCount);
            InventoryUtility.AllocateBuffers(inv, objectCounts, scenario.MaxMeters);
            ResidentDialogueUtility.AllocateBuffers(dialogueCache, objectCounts.ResidentCount);
        }

        /// <summary>
        /// Executes scripted schedule generation handlers.
        /// </summary>
        static public void LoadDefaultSchedules(TimeScheduler timeScheduler, ActorScheduler actorScheduler, Simulator simulator, ScheduleStartupType startupType) {
            Assert.False(timeScheduler.IsInitializing, "Cannot nest RunScheduleStartup calls");
            timeScheduler.IsInitializing = true;

            ScheduleUtility.ClearTimelines(actorScheduler);
            SimulatorUtility.ResetInitialStates(simulator);

            int ran = ScriptUtility.Invoke("LoadSchedules");
            if (ran <= 0) {
                DebugDraw.AddLogText("No \"LoadSchedules\" functions invoked - schedules will be empty!", ColorBank.DarkRed, 5);
                Log.Warn("No \"LoadSchedules\" functions invoked!");
            }

            ScheduleUtility.PatchTimelineHoles(actorScheduler, timeScheduler.HourCount);
            bool scheduleIsDifferent = ScheduleUtility.ApplyTimelineHash(actorScheduler);

            if (ran > 0 && scheduleIsDifferent && startupType == ScheduleStartupType.HotReload) {
                DebugDraw.AddLogText("Actor schedules have changed - restart the loop to see them applied", ColorBank.LightYellow, 3);
            }

            timeScheduler.IsInitializing = false;
        }

        /// <summary>
        /// Loads pollutant adjustments from the building's features into the simulator.
        /// </summary>
        static public void LoadFeatureContributions(BuildingScenario scenario, BuildingManifest manifest, Simulator simulator) {
            int featureCount = manifest.Features.Length;
            for(int i = 0; i < featureCount; i++) {
                ref SimulatedFeature feature = ref simulator.FeatureAdjustmentMap[i];
                feature.RoomIndex = (byte) manifest.Features[i].ParentRoom.Index;
                feature.Adjustments = ComputePollutantContributions(scenario, manifest.Features[i]);

                if ((manifest.Features[i].Flags & FeatureFlags.AccelerateDiffusion) != 0) {
                    simulator.FeatureDiffusionAccelerationMap.Set(i);
                }
            }
        }

        /// <summary>
        /// Loads all already-placed meters.
        /// </summary>
        static public void LoadPlacedMeters(BuildingManifest manifest, InventoryState inventory, BuildingState buildingState) {
            for(int i = 0; i < inventory.MetersUsed; i++) {
                ref RuntimeMeterState runtimeMeter = ref buildingState.Meters[i];
                MeterPlacementUtility.CopyInventoryMeterToRuntime(inventory.Meters[i], ref runtimeMeter);
                BuildingUtility.AllocateMeter(manifest, i, runtimeMeter);
            }
        }

        #endregion // Initialization

        #region Loop

        static public void WriteInitialDataForLoop(ActorScheduler actorScheduler, Simulator simulator, InventoryState inv, TimeState timeState, BuildingState building) {
            ScheduleUtility.MakeTimelineLive(actorScheduler);
            SimulatorUtility.ApplyInitialStates(simulator);
            InventoryUtility.ClearItems(inv);

            timeState.LoopScriptVariables.Clear();
            ScriptUtility.ClearHistory(ScriptNodeMemoryScope.Level);

            building.DisruptedItems.Clear();
            building.DisruptedFeatures.Clear();
            building.DisruptedPassages.Clear();
            building.DisruptedResidents.Clear();

            building.LockedFeatures.Clear();
            building.LockedPassages.Clear();
        }

        static public void ApplyActorSchedulesToState(int hourIndex, ActorScheduler actorSchedule, BuildingState state, ActorScheduleApplyMode applyMode) {
            int hourBitCheck = (1 << hourIndex);

            // passages

            for (int i = 0, len = actorSchedule.LivePassageTimelines.Length; i < len; i++) {
                bool isEnabled = (actorSchedule.LivePassageTimelines[i].EnabledMask & hourBitCheck) != 0;
                if (state.EnabledPassages.IsSet(i) != isEnabled) {
                    state.EnabledPassages.Set(i, isEnabled);
                    if (applyMode != ActorScheduleApplyMode.DataOnly) {
                        BuildingUtility.QueuePassageUpdate(state, i);
                    }
                }
            }

            // features

            for (int i = 0, len = actorSchedule.LiveFeatureTimelines.Length; i < len; i++) {
                bool isEnabled = (actorSchedule.LiveFeatureTimelines[i].EnabledMask & hourBitCheck) != 0;
                if (state.EnabledFeatures.IsSet(i) != isEnabled) {
                    state.EnabledFeatures.Set(i, isEnabled);
                    if (applyMode != ActorScheduleApplyMode.DataOnly) {
                        BuildingUtility.QueueFeatureUpdate(state, i);
                    }
                }
            }

            // residents

            for (int i = 0, len = actorSchedule.LiveResidentTimelines.Length; i < len; i++) {
                ResidentTimeBlock block = actorSchedule.LiveResidentTimelines[i][hourIndex];
                ref RuntimeResidentState residentState = ref state.Residents[i];
                byte prevRoom = residentState.RoomIndex;
                if (!AreResidentTimeBlocksEqual(block, residentState)) {
                    residentState.RoomIndex = block.RoomIndex;
                    residentState.PostIndex = block.PostIndex;
                    residentState.Flags = block.Flags;
                    residentState.Symptom = block.Symptom;
                    residentState.ScriptNode = block.ScriptNode;
                    if (applyMode != ActorScheduleApplyMode.DataOnly) {
                        BuildingUtility.QueueResidentUpdate(state, i);
                    }

                    BuildingUtility.ChangeResidentRoomRegistration(state, i, prevRoom, block.RoomIndex);
                }
            }

            if (applyMode == ActorScheduleApplyMode.ForceUpdateVisuals) {
                state.QueuedResidentVisualUpdates.Overwrite((1u << actorSchedule.LiveResidentTimelines.Length) - 1);
                state.QueuedResidentAmbientUpdates.Overwrite((1u << actorSchedule.LiveResidentTimelines.Length) - 1);
                state.QueuedPassageVisualUpdates.Overwrite((1u << actorSchedule.LivePassageTimelines.Length) - 1);
                state.QueuedFeatureVisualUpdates.Overwrite((1u << actorSchedule.LiveFeatureTimelines.Length) - 1);
            }

            Log.Msg("[ScenarioUtility] Applied actor states for hour {0}", hourIndex);
        }

        static public void ExecuteResidentScripts(BuildingState building) {
            Assert.NotNullOrDestroyed(building);

            for (int i = 0, len = building.Residents.Length; i < len; i++) {
                ResidentDialogueUtility.GenerateAmbientDialogue(building.Residents[i], ref building.ResidentDialogues[i]);
            }
        }

        static public void PrepareAndTickSimulation(Simulator sim, BuildingState building) {
            SimulatorUtility.ApplyPassageStates(sim, building.EnabledPassages);
            SimulatorUtility.AccumulateFeatureContributions(sim, building.EnabledFeatures);
            SimulatorUtility.Simulate(sim);
        }

        #endregion // Loop

        #region Disruptions

        /// <summary>
        /// Checks for any disrupted features and passages
        /// </summary>
        static public unsafe void CheckForSimulationDisruptions(ActorScheduler scheduler, BuildingState building, int hourIndex) {
            Assert.NotNullOrDestroyed(scheduler);
            Assert.True(hourIndex >= 0 && hourIndex < BuildingConsts.MaxHours, "Hour index {0} out of range", hourIndex);

            int hourBitMask = (1 << hourIndex);

            for (int featureIndex = 0; featureIndex < scheduler.DefaultFeatureTimelines.Length; featureIndex++) {
                bool blockEnabledDefault = (scheduler.DefaultFeatureTimelines[featureIndex].EnabledMask & hourBitMask) != 0;
                bool blockEnabledCurrent = building.EnabledFeatures.IsSet(featureIndex);

                if (blockEnabledDefault != blockEnabledCurrent) {
                    building.DisruptedFeatures.Set(featureIndex);
                }
            }

            for (int passageIndex = 0; passageIndex < scheduler.DefaultPassageTimelines.Length; passageIndex++) {
                bool blockEnabledDefault = (scheduler.DefaultPassageTimelines[passageIndex].EnabledMask & hourBitMask) != 0;
                bool blockEnabledCurrent = building.EnabledPassages.IsSet(passageIndex);

                if (blockEnabledDefault != blockEnabledCurrent) {
                    building.DisruptedPassages.Set(passageIndex);
                }
            }
        }

        /// <summary>
        /// Checks for any disrupted residents
        /// </summary>
        static public unsafe void CheckForResidentDisruptions(ActorScheduler scheduler, BuildingState building, int hourIndex) {
            Assert.NotNullOrDestroyed(scheduler);
            Assert.True(hourIndex >= 0 && hourIndex < BuildingConsts.MaxHours, "Hour index {0} out of range", hourIndex);

            for (int residentIndex = 0; residentIndex < scheduler.DefaultResidentTimelines.Length; residentIndex++) {
                ResidentTimeBlock blockDefault = scheduler.DefaultResidentTimelines[residentIndex][hourIndex];
                RuntimeResidentState blockCurrent = building.Residents[residentIndex];

                if (!AreResidentTimeBlocksEqual(blockDefault, blockCurrent)) {
                    building.DisruptedResidents.Set(residentIndex);
                }
            }
        }

        /// <summary>
        /// Returns if any residents or items have been disrupted.
        /// </summary>
        static public bool AreResidentsOrItemsDisrupted(BuildingState state) {
            Assert.NotNullOrDestroyed(state);

            return !state.DisruptedResidents.IsEmpty | !state.DisruptedItems.IsEmpty;
        }

        /// <summary>
        /// Returns if any passages or features have been disrupted.
        /// </summary>
        static public bool AreSimulationElementsDisrupted(BuildingState state) {
            Assert.NotNullOrDestroyed(state);

            return !state.DisruptedFeatures.IsEmpty | !state.DisruptedPassages.IsEmpty;
        }

        static private bool AreResidentTimeBlocksEqual(in ResidentTimeBlock blockDefault, in RuntimeResidentState blockCurrent) {
            return blockDefault.RoomIndex == blockCurrent.RoomIndex
                & blockDefault.PostIndex == blockCurrent.PostIndex
                & blockDefault.Symptom == blockCurrent.Symptom
                & blockDefault.Flags == blockCurrent.Flags
                & blockDefault.ScriptNode == blockCurrent.ScriptNode;
        }

        #endregion // Disruptions

        #region Pollutants

        /// <summary>
        /// Computes the contributions of a pollutant.
        /// </summary>
        static public PollutantAdjustments ComputePollutantContributions(BuildingScenario scenario, FeatureInstance featureInstance) {
            PollutantAdjustments adjustments = default;
            for(int i = 0, len = featureInstance.Contributions.Length; i < len; i++) {
                var namedAdjustment = featureInstance.Contributions[i];
                if (TryGetPollutantIndex(scenario, namedAdjustment.Pollutant, out int pollutantIndex)) {
                    adjustments[pollutantIndex] += (sbyte) namedAdjustment.Change;
                }
            }
            return adjustments;
        }

        /// <summary>
        /// Returns the index of the given pollutant.
        /// </summary>
        static public int GetPollutantIndex(BuildingScenario scenario, StringHash32 pollutantId) {
            Assert.NotNullOrDestroyed(scenario);
            int index = Array.IndexOf(scenario.Pollutants, pollutantId);
            Assert.True(index >= 0, "Pollutant '{0}' not present in scenario", pollutantId);
            return index;
        }

        /// <summary>
        /// Attempts to return the index of the given pollutant.
        /// </summary>
        static public bool TryGetPollutantIndex(BuildingScenario scenario, StringHash32 pollutantId, out int index) {
            Assert.NotNullOrDestroyed(scenario);
            index = Array.IndexOf(scenario.Pollutants, pollutantId);
            return index >= 0;
        }

        #endregion // Pollutants

        #region Cache Generation

        static public IEnumerator GenerateSimulationCacheTask() {
            using (Profiling.Time("generating simulation cache")) {
                Find.State(out SimulationCache cache, out Simulator sim, out BuildingState building, out BuildingManifest manifest);
                Find.State(out ActorScheduler scheduler, out TimeScheduler time, out BuildingScenario scenario, out InventoryState inv);
                Find.State(out TimeState timeState, out ResidentDialogueCache dialogueCache);

                Log.Msg("[ScenarioUtility] Generating simulation cache...");
                ScenarioUtility.WriteInitialDataForLoop(scheduler, sim, inv, timeState, building);
                ScenarioUtility.ApplyActorSchedulesToState(0, scheduler, building, ActorScheduleApplyMode.DataOnly);
                ScenarioUtility.ExecuteResidentScripts(building);
                SimulatorUtility.RecordToCache(cache, sim);
                SimulatorUtility.DumpPollutantLevels(sim.RoomConditions.Current, manifest.RoomNames, scenario.Pollutants);
                ResidentDialogueUtility.RecordToCache(dialogueCache, building, 0);
                yield return null;

                for (int i = 1; i < time.HourCount; i++) {
                    Log.Msg("[ScenarioUtility] Simulating for hour {0}...", i);
                    PrepareAndTickSimulation(sim, building);
                    SimulatorUtility.RecordToCache(cache, sim);
                    ScenarioUtility.ApplyActorSchedulesToState(i, scheduler, building, ActorScheduleApplyMode.DataOnly);
                    ScenarioUtility.ExecuteResidentScripts(building);
                    ResidentDialogueUtility.RecordToCache(dialogueCache, building, i);
                    SimulatorUtility.DumpPollutantLevels(sim.RoomConditions.Current, manifest.RoomNames, scenario.Pollutants);
                    yield return null;
                }

                Log.Msg("[ScenarioUtility] Simulation cache generated!");

                ScenarioUtility.WriteInitialDataForLoop(scheduler, sim, inv, timeState, building);
                ScenarioUtility.ApplyActorSchedulesToState(0, scheduler, building, ActorScheduleApplyMode.ForceUpdateVisuals);
                ResidentDialogueUtility.UnpackFromCache(dialogueCache, building, 0);
            }
        }

        #endregion // Cache Generation

        #region Recording to Inventory

        /// <summary>
        /// Collects all automatic observations from being in the current room at the current hour block.
        /// Returns which parts of the inventory have changed as a result.
        /// </summary>
        static public InventoryDirtyFlags CollectAutomaticObservationsInCurrentRoom(BuildingState buildingState, BuildingManifest manifest, InventoryState inventoryState, TimeState timeState, RoomFocusState roomFocus) {
            return CollectAutomaticObservationsInRoom(buildingState, manifest, inventoryState, timeState.LoopType, roomFocus.ActiveRoomIndex, timeState.CurrentHourIndex);
        }

        /// <summary>
        /// Collects all automatic observations from being in a room at a given hour block.
        /// Returns which parts of the inventory have changed as a result.
        /// </summary>
        static public InventoryDirtyFlags CollectAutomaticObservationsInRoom(BuildingState buildingState, BuildingManifest manifest, InventoryState inventoryState, TimeLoopType loopType, int roomIndex, int hourIndex) {
            Assert.True(roomIndex >= 0 && roomIndex < buildingState.Rooms.Length, "room index {0} out of range", roomIndex);
            Assert.True(hourIndex >= 0 && hourIndex < BuildingConsts.MaxHours, "hour index {0} out of range", hourIndex);

            Log.Msg("[ScenarioUtility] Collecting automatic observations for room {0} at hour index {1}...", roomIndex, hourIndex);

            ushort roomMask = (ushort) (1u << roomIndex);
            byte hourMask = (byte)(1u << hourIndex);

            InventoryDirtyFlags changedFlags = default;

            RuntimeRoomState roomState = buildingState.Rooms[roomIndex];
            RoomInstance roomInstance = manifest.Rooms[roomIndex];

            // observe the existence of the room
            if ((inventoryState.RoomsRevealedBits & roomMask) == 0) {
                inventoryState.RoomsRevealedBits |= roomMask;
                inventoryState.DirtyBits |= InventoryDirtyFlags.Rooms;
                changedFlags |= InventoryDirtyFlags.Rooms;
            }

            // observe the existence of the passages in the room
            foreach(var passageBit in roomInstance.PassageMask) {
                if (!inventoryState.PassagesRevealedBits.IsSet(passageBit)) {
                    PassageInstance passage = manifest.Passages[passageBit];
                    // if this requires both rooms to be revealed
                    if ((passage.Flags & PassageFlags.RequireBothRoomsForReveal) != 0) {
                        ushort bothRoomsMask = (ushort)((1u << passage.Source.Index) | (1u << passage.Target.Index));
                        if ((inventoryState.RoomsRevealedBits & bothRoomsMask) != bothRoomsMask) {
                            continue;
                        }
                    }
                    inventoryState.PassagesRevealedBits.Set(passageBit);
                    inventoryState.DirtyBits |= InventoryDirtyFlags.Passages;
                    changedFlags |= InventoryDirtyFlags.Passages;
                }
            }

            // only in investigation do we reveal scanary and residents

            if (loopType == TimeLoopType.Investigation) {
                // observe the room at a given hour block
                ref RoomInventory roomDataBlock = ref inventoryState.Rooms[roomIndex];
                if ((roomDataBlock.ObservedScanaryMask & hourMask) == 0) {
                    roomDataBlock.ObservedScanaryMask |= hourMask;
                    inventoryState.DirtyBits |= InventoryDirtyFlags.RoomPollutants;
                    changedFlags |= InventoryDirtyFlags.RoomPollutants;
                }

                // observe the residents in the room...
                foreach (var residentBit in roomState.Residents) {

                    ushort residentMask = (ushort) (1u << residentBit);

                    // observe the existence of the resident
                    if ((inventoryState.ResidentsRevealedBits & residentMask) == 0) {
                        inventoryState.ResidentsRevealedBits |= residentMask;
                        inventoryState.DirtyBits |= InventoryDirtyFlags.Residents;
                        changedFlags |= InventoryDirtyFlags.Residents;
                    }

                    // observe the resident's location at this particular time block
                    ref ResidentInventory residentDataBlock = ref inventoryState.Residents[residentBit];
                    if ((residentDataBlock.ObservedPositionMask & hourMask) == 0) {
                        residentDataBlock.ObservedPositionMask |= hourMask;
                        inventoryState.DirtyBits |= InventoryDirtyFlags.Residents;
                        changedFlags |= InventoryDirtyFlags.Residents;
                    }
                }
            }

            if (changedFlags != 0) {
                Log.Msg("[ScenarioUtility] Automatic observations updated across categories {0}", changedFlags);
            }

            return changedFlags;
        }

        #endregion // Recording to Inventory
    }

    public enum ActorScheduleApplyMode : byte {
        DataOnly,
        UpdateVisuals,
        ForceUpdateVisuals
    }

    public enum ScheduleStartupType {
        Initialization,
        HotReload
    }
}