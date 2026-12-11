using Airborne.Building;
using Airborne.Pollutants;
using BeauUtil;
using BeauUtil.Debugger;
using FieldDay;
using FieldDay.Scripting;
using Leaf.Runtime;

namespace Airborne.Schedule {
    static public class ScheduleScript {
        #region Time

        /// <summary>
        /// Defines the range of hours for the timeline.
        /// </summary>
        [LeafMember("DefineHourRange")]
        static public void DefineHourRange(int startClockHour, int endClockHour) {
            Find.State(out TimeScheduler time);
            TimeUtility.DefineHourRange(time, startClockHour, endClockHour);
        }

        #endregion // TIme

        #region Residents

        /// <summary>
        /// Schedules a resident's location for the given hour.
        /// </summary>
        [LeafMember("ScheduleResidentLocation")]
        static public void ScheduleResidentLocation(int clockHour, StringHash32 residentName, StringHash32 roomName, StringHash32 postName) {
            Find.State(out TimeScheduler time, out ActorScheduler scheduler, out BuildingManifest manifest);
            Assert.True(time.IsInitializing, "Default schedules can only be adjusted within a level initialization");
            int residentIndex = BuildingLookup.GetResidentIndex(manifest, residentName);
            int hourIndex = TimeUtility.GetHourIndex(time, clockHour);

            ref ResidentTimeline timeline = ref scheduler.DefaultResidentTimelines[residentIndex];
            ref ResidentTimeBlock block = ref timeline[hourIndex];

            ScheduleUtility.DefineResidentBlockLocation(ref block, roomName, postName, manifest);
        }

        /// <summary>
        /// Schedules a resident's symptom for the given hour.
        /// </summary>
        [LeafMember("ScheduleResidentSymptom")]
        static public void ScheduleResidentSymptom(int clockHour, StringHash32 residentName, StringSlice symptomName) {
            Find.State(out TimeScheduler time, out ActorScheduler scheduler, out BuildingManifest manifest);
            Assert.True(time.IsInitializing, "Default schedules can only be adjusted within a level initialization");
            int residentIndex = BuildingLookup.GetResidentIndex(manifest, residentName);
            int hourIndex = TimeUtility.GetHourIndex(time, clockHour);

            ref ResidentTimeline timeline = ref scheduler.DefaultResidentTimelines[residentIndex];
            ref ResidentTimeBlock block = ref timeline[hourIndex];

            ScheduleUtility.DefineResidentBlockSymptom(ref block, Symptom.Parse(symptomName));
        }

        /// <summary>
        /// Schedules a resident's script node for the given hour.
        /// </summary>
        [LeafMember("ScheduleResidentScript")]
        static public void ScheduleResidentScript(int clockHour, StringHash32 residentName, StringHash32 nodeId) {
            Find.State(out TimeScheduler time, out ActorScheduler scheduler, out BuildingManifest manifest);
            Assert.True(time.IsInitializing, "Default schedules can only be adjusted within a level initialization");
            int residentIndex = BuildingLookup.GetResidentIndex(manifest, residentName);
            int hourIndex = TimeUtility.GetHourIndex(time, clockHour);

            ref ResidentTimeline timeline = ref scheduler.DefaultResidentTimelines[residentIndex];
            ref ResidentTimeBlock block = ref timeline[hourIndex];

            ScheduleUtility.DefineResidentBlockScriptNode(ref block, nodeId);
        }

        /// <summary>
        /// Copies a resident's schedule from a different time.
        /// </summary>
        [LeafMember("CopyResidentSchedule")]
        static public void CopyResidentSchedule(int sourceClockHour, int destClockHour, StringHash32 residentName) {
            Find.State(out TimeScheduler time, out ActorScheduler scheduler, out BuildingManifest manifest, out TimeState state);
            
            int residentIndex = BuildingLookup.GetResidentIndex(manifest, residentName);
            int sourceHourIndex = TimeUtility.GetHourIndex(time, sourceClockHour);
            int destHourIndex = TimeUtility.GetHourIndex(time, destClockHour);

            if (time.IsInitializing) {
                ref ResidentTimeline timeline = ref scheduler.DefaultResidentTimelines[residentIndex];
                ScheduleUtility.CopyResidentBlock(ref timeline, sourceHourIndex, destHourIndex);
            } else {
                Assert.True(state.LoopType == TimeLoopType.Mitigation, "Schedule changes can only happen during initialization or mitigation");
                ref ResidentTimeline timeline = ref scheduler.LiveResidentTimelines[residentIndex];
                ScheduleUtility.CopyResidentBlock(ref timeline, sourceHourIndex, destHourIndex);

                // TODO: check current hour, see if it has changed
            }
        }

        /// <summary>
        /// Copies a resident's schedule over a specific range.
        /// </summary>
        [LeafMember("CopyResidentScheduleRange")]
        static public void CopyResidentScheduleRange(int startClockHour, int endClockHour, StringHash32 residentName) {
            Find.State(out TimeScheduler time, out ActorScheduler scheduler, out BuildingManifest manifest, out TimeState state);

            int residentIndex = BuildingLookup.GetResidentIndex(manifest, residentName);
            int startHourIndex = TimeUtility.GetHourIndex(time, startClockHour);
            int endHourIndex = TimeUtility.GetHourIndex(time, endClockHour);

            if (time.IsInitializing) {
                ref ResidentTimeline timeline = ref scheduler.DefaultResidentTimelines[residentIndex];
                ScheduleUtility.CopyResidentBlockRange(ref timeline, startHourIndex, endHourIndex - startHourIndex + 1);
            } else {
                Assert.True(state.LoopType == TimeLoopType.Mitigation, "Schedule changes can only happen during initialization or mitigation");
                ref ResidentTimeline timeline = ref scheduler.LiveResidentTimelines[residentIndex];
                ScheduleUtility.CopyResidentBlockRange(ref timeline, startHourIndex, endHourIndex - startHourIndex + 1);

                // TODO: check current hour, see if it has changed
            }
        }

        /// <summary>
        /// Overrides a resident's location for the given hour.
        /// </summary>
        [LeafMember("OverrideResidentLocation")]
        static public void OverrideResidentLocation(int clockHour, StringHash32 residentName, StringHash32 roomName, StringHash32 postName) {
            Find.State(out TimeScheduler time, out ActorScheduler scheduler, out BuildingManifest manifest, out TimeState state);
            Assert.True(!time.IsInitializing && state.LoopType == TimeLoopType.Mitigation, "Schedule overrides can only happen during mitigation");
            int residentIndex = BuildingLookup.GetResidentIndex(manifest, residentName);
            int hourIndex = TimeUtility.GetHourIndex(time, clockHour);

            ref ResidentTimeline timeline = ref scheduler.LiveResidentTimelines[residentIndex];
            ref ResidentTimeBlock block = ref timeline[hourIndex];

            int oldRoomIndex = block.RoomIndex;

            ScheduleUtility.DefineResidentBlockLocation(ref block, roomName, postName, manifest);
            block.Flags |= ResidentTimeBlockFlags.IsOverride;

            if (hourIndex == state.CurrentHourIndex) {
                Find.State(out BuildingState building, out RoomFocusState focusState);
                bool updatedRoomIndex = BuildingUtility.ChangeResidentRoomRegistration(building, residentIndex, (byte)oldRoomIndex, block.RoomIndex);
                
                BuildingUtility.QueueResidentUpdate(building, residentIndex);
                
                if (updatedRoomIndex && (oldRoomIndex == focusState.ActiveRoomIndex || block.RoomIndex == focusState.ActiveRoomIndex)) {
                    focusState.DirtyFlags |= RoomDirtyFlags.ResidentAmbient;
                }
            }
        }

        /// <summary>
        /// Overrides a resident's symptom for the given hour.
        /// </summary>
        [LeafMember("OverrideResidentSymptom")]
        static public void OverrideResidentSymptom(int clockHour, StringHash32 residentName, StringSlice symptomName) {
            Find.State(out TimeScheduler time, out ActorScheduler scheduler, out BuildingManifest manifest, out TimeState state);
            Assert.True(!time.IsInitializing && state.LoopType == TimeLoopType.Mitigation, "Schedule overrides can only happen during mitigation");
            int residentIndex = BuildingLookup.GetResidentIndex(manifest, residentName);
            int hourIndex = TimeUtility.GetHourIndex(time, clockHour);

            ref ResidentTimeline timeline = ref scheduler.LiveResidentTimelines[residentIndex];
            ref ResidentTimeBlock block = ref timeline[hourIndex];

            ScheduleUtility.DefineResidentBlockSymptom(ref block, Symptom.Parse(symptomName));
            block.Flags |= ResidentTimeBlockFlags.IsOverride;

            if (hourIndex == state.CurrentHourIndex) {
                Find.State(out BuildingState building, out RoomFocusState focusState);
                if (focusState.ActiveRoomIndex == block.RoomIndex) {
                    focusState.DirtyFlags |= RoomDirtyFlags.ResidentAmbient;
                }
            }
        }

        /// <summary>
        /// Overrides a resident's script node for the given hour.
        /// </summary>
        [LeafMember("OverrideResidentScript")]
        static public void OverrideResidentScript(int clockHour, StringHash32 residentName, StringHash32 nodeId) {
            Find.State(out TimeScheduler time, out ActorScheduler scheduler, out BuildingManifest manifest, out TimeState state);
            Assert.True(!time.IsInitializing && state.LoopType == TimeLoopType.Mitigation, "Schedule overrides can only happen during mitigation");
            int residentIndex = BuildingLookup.GetResidentIndex(manifest, residentName);
            int hourIndex = TimeUtility.GetHourIndex(time, clockHour);

            ref ResidentTimeline timeline = ref scheduler.LiveResidentTimelines[residentIndex];
            ref ResidentTimeBlock block = ref timeline[hourIndex];

            ScheduleUtility.DefineResidentBlockScriptNode(ref block, nodeId);
            block.Flags |= ResidentTimeBlockFlags.IsOverride;

            if (hourIndex == state.CurrentHourIndex) {
                Find.State(out BuildingState building);
                BuildingUtility.QueueResidentAmbientRefresh(building, residentIndex);
            }
        }

        #endregion // Residents

        #region Features

        /// <summary>
        /// Schedules a feature to be enabled/disabled at a specific time block.
        /// </summary>
        [LeafMember("ScheduleFeatureChange")]
        static public void ScheduleFeatureEnabled(int clockHour, StringHash32 featureName, bool enabled) {
            Find.State(out TimeScheduler time, out ActorScheduler scheduler, out BuildingManifest manifest);
            Assert.True(time.IsInitializing, "Default schedules can only be adjusted within a level initialization");
            int featureIndex = BuildingLookup.GetFeatureIndex(manifest, featureName);
            int hourIndex = TimeUtility.GetHourIndex(time, clockHour);

            ref FeatureTimeline timeline = ref scheduler.DefaultFeatureTimelines[featureIndex];
            ScheduleUtility.DefineFeatureChange(ref timeline, hourIndex, enabled);
        }

        /// <summary>
        /// Overrides a feature to be enabled/disabled at a specific time block.
        /// </summary>
        [LeafMember("OverrideFeatureChange")]
        static public void OverrideFeatureEnabled(int clockHour, StringHash32 featureName, bool enabled) {
            Find.State(out TimeScheduler time, out ActorScheduler scheduler, out BuildingManifest manifest, out TimeState state);
            Assert.True(!time.IsInitializing && state.LoopType == TimeLoopType.Mitigation, "Schedule overrides can only happen during mitigation");

            int featureIndex = BuildingLookup.GetFeatureIndex(manifest, featureName);
            int hourIndex = TimeUtility.GetHourIndex(time, clockHour);

            ref FeatureTimeline timeline = ref scheduler.LiveFeatureTimelines[featureIndex];
            ScheduleUtility.DefineFeatureChange(ref timeline, hourIndex, enabled);
            ScheduleUtility.PatchPartialFeatureTimeline(ref timeline, state.CurrentHourIndex);

            if (hourIndex == state.CurrentHourIndex) {
                Find.State(out BuildingState building);
                if (building.EnabledFeatures.IsSet(featureIndex) != enabled) {
                    building.EnabledFeatures.Set(featureIndex, enabled);
                    BuildingUtility.QueueFeatureUpdate(building, featureIndex);
                }
            }
        }

        /// <summary>
        /// Overrides a feature to be enabled/disabled at a specific time block.
        /// </summary>
        [LeafMember("ClearFeatureChange")]
        static public void ClearFeatureChange(int clockHour, StringHash32 featureName) {
            Find.State(out TimeScheduler time, out ActorScheduler scheduler, out BuildingManifest manifest, out TimeState state);
            Assert.True(!time.IsInitializing && state.LoopType == TimeLoopType.Mitigation, "Schedule overrides can only happen during mitigation");

            int featureIndex = BuildingLookup.GetFeatureIndex(manifest, featureName);
            int hourIndex = TimeUtility.GetHourIndex(time, clockHour);

            ref FeatureTimeline timeline = ref scheduler.LiveFeatureTimelines[featureIndex];
            ScheduleUtility.ClearFeatureChange(ref timeline, hourIndex);
            ScheduleUtility.PatchPartialFeatureTimeline(ref timeline, state.CurrentHourIndex);

            if (hourIndex == state.CurrentHourIndex) {
                Find.State(out BuildingState building);
                bool enabled = ScheduleUtility.GetFeatureEnabled(timeline, hourIndex);
                if (building.EnabledFeatures.IsSet(featureIndex) != enabled) {
                    building.EnabledFeatures.Set(featureIndex, enabled);
                    BuildingUtility.QueueFeatureUpdate(building, featureIndex);
                }
            }
        }

        /// <summary>
        /// Overrides a feature to be enabled/disabled at the current time block.
        /// </summary>
        [LeafMember("OverrideFeatureState")]
        static public void OverrideFeatureState(StringHash32 featureName, bool enabled) {
            OverrideFeatureEnabled(Find.State<TimeState>().CurrentHourIndex, featureName, enabled);
        }

        #endregion // Features

        #region Passages

        /// <summary>
        /// Schedules a passage to be enabled/disabled at a specific time block.
        /// </summary>
        [LeafMember("SchedulePassageChange")]
        static public void SchedulePassageEnabled(int clockHour, StringHash32 passageName, bool enabled) {
            Find.State(out TimeScheduler time, out ActorScheduler scheduler, out BuildingManifest manifest);
            Assert.True(time.IsInitializing, "Default schedules can only be adjusted within a level initialization");
            int passageIndex = BuildingLookup.GetPassageIndex(manifest, passageName);
            int hourIndex = TimeUtility.GetHourIndex(time, clockHour);

            ref PassageTimeline timeline = ref scheduler.DefaultPassageTimelines[passageIndex];
            ScheduleUtility.DefinePassageChange(ref timeline, hourIndex, enabled);
        }

        /// <summary>
        /// Overrides a passage to be enabled/disabled at a specific time block.
        /// </summary>
        [LeafMember("OverridePassageChange")]
        static public void OverridePassageEnabled(int clockHour, StringHash32 passageName, bool enabled) {
            Find.State(out TimeScheduler time, out ActorScheduler scheduler, out BuildingManifest manifest, out TimeState state);
            Assert.True(!time.IsInitializing && state.LoopType == TimeLoopType.Mitigation, "Schedule overrides can only happen during mitigation");

            int passageIndex = BuildingLookup.GetPassageIndex(manifest, passageName);
            int hourIndex = TimeUtility.GetHourIndex(time, clockHour);

            ref PassageTimeline timeline = ref scheduler.LivePassageTimelines[passageIndex];
            ScheduleUtility.DefinePassageChange(ref timeline, hourIndex, enabled);
            ScheduleUtility.PatchPartialPassageTimeline(ref timeline, state.CurrentHourIndex);

            if (hourIndex == state.CurrentHourIndex) {
                Find.State(out BuildingState building);
                if (building.EnabledPassages.IsSet(passageIndex) != enabled) {
                    building.EnabledPassages.Set(passageIndex, enabled);
                    BuildingUtility.QueuePassageUpdate(building, passageIndex);
                }
            }
        }

        /// <summary>
        /// Overrides a passage to be enabled/disabled at a specific time block.
        /// </summary>
        [LeafMember("ClearPassageChange")]
        static public void ClearPassageChange(int clockHour, StringHash32 passageName) {
            Find.State(out TimeScheduler time, out ActorScheduler scheduler, out BuildingManifest manifest, out TimeState state);
            Assert.True(!time.IsInitializing && state.LoopType == TimeLoopType.Mitigation, "Schedule overrides can only happen during mitigation");

            int passageIndex = BuildingLookup.GetPassageIndex(manifest, passageName);
            int hourIndex = TimeUtility.GetHourIndex(time, clockHour);

            ref PassageTimeline timeline = ref scheduler.LivePassageTimelines[passageIndex];
            ScheduleUtility.ClearPassageChange(ref timeline, hourIndex);
            ScheduleUtility.PatchPartialPassageTimeline(ref timeline, state.CurrentHourIndex);

            if (hourIndex == state.CurrentHourIndex) {
                Find.State(out BuildingState building);
                bool enabled = ScheduleUtility.GetPassageEnabled(timeline, hourIndex);
                if (building.EnabledPassages.IsSet(passageIndex) != enabled) {
                    building.EnabledPassages.Set(passageIndex, enabled);
                    BuildingUtility.QueuePassageUpdate(building, passageIndex);
                }
            }
        }

        /// <summary>
        /// Overrides a passage to be enabled/disabled at the current time block.
        /// </summary>
        [LeafMember("OverridePassageState")]
        static public void OverridePassageState(StringHash32 passageName, bool enabled) {
            OverridePassageEnabled(Find.State<TimeState>().CurrentHourIndex, passageName, enabled);
        }

        #endregion // Passages

        #region State Queries

        /// <summary>
        /// Returns the current hour index.
        /// </summary>
        [LeafMember("HourIndex")]
        static public int GetHourIndex() {
            Find.State(out TimeState state);
            return state.CurrentHourIndex;
        }

        /// <summary>
        /// Returns the current clock hour.
        /// </summary>
        [LeafMember("ClockHour")]
        static public int GetClockHour() {
            Find.State(out TimeState state, out TimeScheduler scheduler);
            return TimeUtility.GetClockHour(scheduler, state.CurrentHourIndex);
        }

        /// <summary>
        /// Returns the number of loops the player has been through.
        /// </summary>
        [LeafMember("LoopCount")]
        static public int GetLoopCount() {
            Find.State(out TimeState state);
            return state.LoopCount;
        }

        /// <summary>
        /// Returns if the current phase is the mitigation phase.
        /// </summary>
        [LeafMember("IsMitigationPhase")]
        static public bool IsMitigationPhase() {
            Find.State(out TimeState state);
            return state.LoopType == TimeLoopType.Mitigation;
        }

        /// <summary>
        /// Returns if the current phase is the mitigation phase.
        /// </summary>
        [LeafMember("IsInvestigationPhase")]
        static public bool IsInvestigationPhase() {
            Find.State(out TimeState state);
            return state.LoopType == TimeLoopType.Investigation;
        }

        #endregion // State Queries

        #region Player

        /// <summary>
        /// Defines the player's default spawn location.
        /// </summary>
        [LeafMember("DefinePlayerSpawn")]
        static public void DefinePlayerSpawn(StringHash32 roomName, StringHash32 postName) {
            Find.State(out TimeScheduler time, out ActorScheduler scheduler, out BuildingManifest manifest);
            Assert.True(time.IsInitializing, "Spawn state can only be adjusted on initialization");

            int roomIndex = BuildingLookup.GetRoomIndex(manifest, roomName);
            int postIndex = BuildingLookup.GetPostIndex(BuildingLookup.GetRoomInstance(manifest, roomIndex), postName);

            scheduler.SpawnLocation.RoomIndex = (byte) roomIndex;
            scheduler.SpawnLocation.PostIndex = (byte) postIndex;
        }

        #endregion // Player
    }
}