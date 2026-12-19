#if UNITY_EDITOR || DEVELOPMENT || DEVELOPMENT_BUILD
#define SIM_VALIDATE_DETERMINISM
#endif // UNITY_EDITOR || DEVELOPMENT || DEVELOPMENT_BUILD

using Airborne.Building;
using Airborne.Inventory;
using Airborne.Pollutants;
using Airborne.Schedule;
using BeauUtil;
using BeauUtil.Debugger;
using FieldDay;
using FieldDay.Collections;
using FieldDay.Scripting;
using FieldDay.Systems;
using Leaf.Runtime;
using System.Collections;
using UnityEngine.UIElements;

namespace Airborne.Scenario {
    static public class TimeChangeRoutines {
        /// <summary>
        /// Rewind effect implementation.
        /// </summary>
        static public IEnumerator ExecuteRewindEffect(TimeRewindMode rewindMode) {
            Find.State(out SimulationCache cache, out Simulator sim, out BuildingState building, out BuildingManifest manifest);
            Find.State(out ActorScheduler scheduler, out TimeState timeState, out BuildingScenario scenario, out InventoryState inv);
            Find.State(out RoomFocusState roomFocus);

            building.PauseVisualUpdates = true;
            timeState.PauseFlags |= TimePauseFlags.Transitioning;

            PhaseChangePanel phaseChange = Find.Panel<PhaseChangePanel>();
            phaseChange.Show();
            phaseChange.Header.SetText("REWINDING...");
            yield return 0.5f;

            // TODO: rewind player

            phaseChange.Hide();

            yield return PreloadHour(timeState, building);
            building.PauseVisualUpdates = false;
            roomFocus.DirtyFlags |= RoomDirtyFlags.ResidentAmbient | RoomDirtyFlags.TimeChanged;
            yield return null;

            TimeUtility.QueueLoopStart(timeState);

            timeState.PauseFlags &= ~TimePauseFlags.Transitioning;
        }

        /// <summary>
        /// Transition between hours effect.
        /// </summary>
        static public IEnumerator ExecuteHourLoadEffect(TimeLoadMode loadMode) {
            Find.State(out SimulationCache cache, out Simulator sim, out BuildingState building, out BuildingManifest manifest);
            Find.State(out ActorScheduler scheduler, out TimeState timeState, out BuildingScenario scenario, out InventoryState inv);
            Find.State(out RoomFocusState roomFocus);

            building.PauseVisualUpdates = true;
            timeState.PauseFlags |= TimePauseFlags.Transitioning;

            // TODO: play effect
            yield return 0.5f;

            yield return PreloadHour(timeState, building);
            building.PauseVisualUpdates = false;
            roomFocus.DirtyFlags |= RoomDirtyFlags.ResidentAmbient | RoomDirtyFlags.TimeChanged;
            yield return null;

            timeState.PauseFlags &= ~TimePauseFlags.Transitioning;
            TriggerHourStart(timeState);
        }

        static public IEnumerator ExecuteLoopEndffect(TimeLoopType loopType) {
            Find.State(out SimulationCache cache, out Simulator sim, out BuildingState building, out BuildingManifest manifest);
            Find.State(out ActorScheduler scheduler, out TimeState timeState, out BuildingScenario scenario, out InventoryState inv);

            PhaseChangePanel phaseChange = Find.Panel<PhaseChangePanel>();
            phaseChange.Show();
            phaseChange.Header.SetText("TIME'S UP");
            yield return null;

            TriggerLoopEnd(timeState);
        }

        static public IEnumerator ExecuteLoopStartEffect(TimeLoopType loopType) {
            Find.State(out SimulationCache cache, out Simulator sim, out BuildingState building, out BuildingManifest manifest);
            Find.State(out ActorScheduler scheduler, out TimeState timeState, out BuildingScenario scenario, out InventoryState inv);

            timeState.PauseFlags |= TimePauseFlags.Transitioning;

            PhaseChangePanel phaseChange = Find.Panel<PhaseChangePanel>();
            phaseChange.Show();
            phaseChange.Header.SetText("INVESTIGATION");
            yield return 0.5f;

            TriggerLoopStart(timeState);

            yield return null;

            phaseChange.Hide();

            PollutantPageUtility.UpdateMeterPlacementVisuals(Find.State<PollutantPage>());

            timeState.PauseFlags &= ~TimePauseFlags.Transitioning;
            TriggerHourStart(timeState);
        }

        #region Small Operations

        static private IEnumerator PreloadHour(TimeState timeState, BuildingState building) {
            using (var t = TempVarTable.Alloc()) {
                t.Set("hourIndex", timeState.CurrentHourIndex);
                t.Set("loopType", timeState.LoopType == TimeLoopType.Investigation ? "Investigation" : "Mitigation");
                ScriptUtility.Invoke("PreloadHour", t);
            }

            while(ScriptUtility.CountFunctionThreads() > 0) {
                yield return null;
            }

            while (Game.Files.AnyHighPriorityRequestsLoading()) {
                yield return null;
            }

            ScenarioUtility.ExecuteResidentScripts(building);
        }

        static private void TriggerHourStart(TimeState timeState) {
            using (var t = TempVarTable.Alloc()) {
                t.Set("hourIndex", timeState.CurrentHourIndex);
                t.Set("loopType", timeState.LoopType == TimeLoopType.Investigation ? "Investigation" : "Mitigation");
                ScriptUtility.Trigger("OnHourStart", t);
            }
        }

        static private void TriggerLoopStart(TimeState timeState) {
            using (var t = TempVarTable.Alloc()) {
                t.Set("loopType", timeState.LoopType == TimeLoopType.Investigation ? "Investigation" : "Mitigation");
                ScriptUtility.Trigger("OnLoopStart", t);
            }
        }

        static private void TriggerLoopEnd(TimeState timeState) {
            using (var t = TempVarTable.Alloc()) {
                t.Set("loopType", timeState.LoopType == TimeLoopType.Investigation ? "Investigation" : "Mitigation");
                ScriptUtility.Trigger("OnLoopEnd", t);
            }
        }

        #endregion // Small Operations
    }
}