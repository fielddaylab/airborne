using Airborne.Building;
using Airborne.Pollutants;
using Airborne.Scenario;
using Airborne.Schedule;
using BeauUtil;
using BeauUtil.Debugger;
using FieldDay;
using FieldDay.Scripting;
using Leaf.Runtime;

namespace Airborne.Pollutants {
    static public class SimulatorScript {
        #region Pollutants

        /// <summary>
        /// Sets the initial level of the given pollutant for a given room.
        /// </summary>
        [LeafMember("SetInitialPollutant")]
        static public void SetInitialPollutant(StringHash32 roomName, StringHash32 pollutantName, int level) {
            Find.State(out Simulator simulator, out BuildingScenario scenario, out BuildingManifest manifest);
            Assert.True(simulator.InitialRoomConditions != null);

            int roomIndex = BuildingLookup.GetRoomIndex(manifest, roomName);
            int pollutantIndex = ScenarioUtility.GetPollutantIndex(scenario, pollutantName);

            Assert.True(level >= 0 && level < SimulationConsts.MaxPollutantLevel, "Pollutant level {0} out of range", level);
            simulator.InitialRoomConditions[roomIndex][pollutantIndex] = (byte) level;
        }

        #endregion // Pollutants

        #region State Queries

        /// <summary>
        /// Returns the current level of a given pollutant in the given room.
        /// </summary>
        [LeafMember("GetPollutantLevel")]
        static public int GetRoomPollutantLevel(StringHash32 roomName, StringHash32 pollutantName) {
            Find.State(out Simulator simulator, out BuildingScenario scenario, out BuildingManifest manifest);
            Assert.True(simulator.RoomConditions.Current != null);

            int roomIndex = BuildingLookup.GetRoomIndex(manifest, roomName);
            int pollutantIndex = ScenarioUtility.GetPollutantIndex(scenario, pollutantName);

            return simulator.RoomConditions.Current[roomIndex][pollutantIndex];
        }

        /// <summary>
        /// Returns the current level of a given pollutant across all rooms.
        /// </summary>
        [LeafMember("GetTotalPollutantLevel")]
        static public int GetTotalPollutantLevel(StringHash32 pollutantName) {
            Find.State(out Simulator simulator, out BuildingScenario scenario);
            Assert.True(simulator.RoomConditions.Current != null);

            int pollutantIndex = ScenarioUtility.GetPollutantIndex(scenario, pollutantName);
            int roomCount = simulator.RoomConditions.Current.Length;

            int count = 0;
            for(int i = 0; i < roomCount; i++) {
                count += simulator.RoomConditions.Current[i][pollutantIndex];
            }

            return count;
        }

        #endregion // State Queries
    }
}