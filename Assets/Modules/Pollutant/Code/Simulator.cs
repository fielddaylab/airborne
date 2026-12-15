// #define SIM_DIFFUSION_DEBUG

using System;
using System.Runtime.InteropServices;
using System.Text;
using Airborne.Building;
using BeauPools;
using BeauUtil;
using BeauUtil.Debugger;
using FieldDay.Collections;
using FieldDay.SharedState;

namespace Airborne.Pollutants {
    public sealed class Simulator : SharedStateComponent {
        // max number of connections (max passages * 2) must fit into 64 bits
        private const byte StaticAssert_ConnectionsIs64 = (BuildingConsts.MaxPassages * 2 <= 64 ? 0 : -1);
        private const byte StaticAssert_MaxFeaturesIs64 = (BuildingConsts.MaxFeatures <= 64 ? 0 : -1);

        public const byte NullIndex = 0xFF;
        
        // static data

        [NonSerialized] public PollutantLevels[] InitialRoomConditions;
        [NonSerialized] public SimulatedConnectionIndexPair[] PassageToConnectionMap;
        [NonSerialized] public SimulatedFeature[] FeatureAdjustmentMap;
        [NonSerialized] public BitSet64 FeatureDiffusionAccelerationMap;
        [NonSerialized] public int PollutantTypeCount;

        [NonSerialized] public SimulatedRoomNode[] Rooms;
        [NonSerialized] public SimulatedConnection[] Connections;
        [NonSerialized] public byte[] DiffusionOrder;

        // dynamic data

        [NonSerialized] public int TickCount;
        [NonSerialized] public BitSet64 EnabledConnections;
        [NonSerialized] public WorkList<QueuedAdjustment> AdjustmentQueue;
        [NonSerialized] public DoubleBuffered<PollutantLevels[]> RoomConditions;
        [NonSerialized] public BitSet32 ExtraDiffusionQueue;
    }

    public struct SimulatedRoomNode {
        public byte ConnectionsOffset;
        public byte ConnectionsLength;
    }

    public struct SimulatedConnection {
        // In the absence of compile-time asserts, this will suffice to alert us.
        private const byte StaticCheck_PassageIndexCanFitIn5Bits = (BuildingConsts.MaxPassages <= 32 ? 0 : -1);

        public byte RoomStart;
        public byte RoomEnd;
        public byte Rank;
        public byte PackedFlagsAndPassage; // 3 bits flags, 5 bits passage index
    }

    /// <summary>
    /// Static feature information. 5 bytes.
    /// </summary>
    public struct SimulatedFeature {
        public byte RoomIndex;
        public PollutantAdjustments Adjustments;
    }

    public struct QueuedAdjustment {
        public byte RoomIndex;
        public byte PollutantIndex;
        public sbyte Adjustment;
    }

    public enum SimulatedConnectionFlags : byte {
        DeletePollutants = 0x01,
        IsReversedPassage = 0x02,
        
        _Unused = 0x04
        // ONLY 3 ENTRIES ALLOWED
    }

    public struct SimulatedConnectionIndexPair {
        public byte ConnectionA;
        public byte ConnectionB;

        static public readonly SimulatedConnectionIndexPair Empty = new SimulatedConnectionIndexPair() {
            ConnectionA = Simulator.NullIndex,
            ConnectionB = Simulator.NullIndex
        };
    }

    public struct SimulationInputGraph {
        public SimulatedRoomNode[] Rooms;
        public SimulatedConnection[] Connections;
        public byte[] DiffusionOrder;
        public WorkList<QueuedAdjustment> Sources;
        public BitSet32 ExtraDiffusionQueue;

        public BitSet64 EnabledConnections;
        public int RoomCount;
        public int PollutantTypeCount;
    }

    public struct SimulationBuffers {
        public PollutantLevels[] InputLevels;
        public PollutantLevels[] OutputLevels;
    }

    static public partial class SimulatorUtility {
        #region Construction

        /// <summary>
        /// Allocates buffers for handling pollutants.
        /// </summary>
        static public void AllocatePollutantBuffers(Simulator simulator, int roomCount, int featureCount, int pollutantCount) {
            Assert.NotNullOrDestroyed(simulator);
            Assert.True(simulator.InitialRoomConditions == null, "Initial states have already been allocated");

            simulator.PollutantTypeCount = pollutantCount;
            simulator.InitialRoomConditions = new PollutantLevels[roomCount];
            simulator.FeatureAdjustmentMap = new SimulatedFeature[featureCount];

            simulator.RoomConditions.Current = new PollutantLevels[roomCount];
            simulator.RoomConditions.Back = new PollutantLevels[roomCount];

            simulator.AdjustmentQueue = new WorkList<QueuedAdjustment>(Unsafe.AlignUp32(featureCount + 16));
        }

        /// <summary>
        /// Allocates the simulation graph.
        /// </summary>
        static public unsafe void AllocateGraph(Simulator simulator, BuildingManifest manifest) {
            Assert.NotNullOrDestroyed(simulator);
            Assert.True(simulator.Rooms == null, "Graph has already been allocated");

            BuildingManifestCounts counts = BuildingLookup.CountObjects(manifest);

            simulator.Rooms = new SimulatedRoomNode[counts.RoomCount];
            simulator.PassageToConnectionMap = new SimulatedConnectionIndexPair[counts.PassageCount];

            for(int i = 0; i < counts.PassageCount; i++) {
                simulator.PassageToConnectionMap[i] = SimulatedConnectionIndexPair.Empty;
            }

            BuildPassageConnections(simulator, manifest, counts);
        }

        /// <summary>
        /// Constructs the graph of passage connections.
        /// </summary>
        static private unsafe void BuildPassageConnections(Simulator simulator, BuildingManifest manifest, BuildingManifestCounts counts) {
            TempConnection* tempConnectionBuffer = stackalloc TempConnection[counts.PassageCount * 2];
            int tempConnectionsAllocated = 0;

            for (int i = 0; i < counts.PassageCount; i++) {
                PassageInstance passage = manifest.Passages[i];
                if (passage.Source == null) {
                    Log.Warn("[SimulatorUtility] Passage '{0}' has null source!", passage.name);
                } else {
                    ref TempConnection writeConnection = ref tempConnectionBuffer[tempConnectionsAllocated++];
                    writeConnection.RoomStart = (byte) passage.Source.Index;
                    writeConnection.Rank = (byte) passage.Rank;
                    writeConnection.PassageIndex = (byte) i;
                    writeConnection.ConnectionIndex = (byte) (tempConnectionsAllocated - 1);

                    if (passage.Target == null) {
                        writeConnection.RoomEnd = Simulator.NullIndex;
                        writeConnection.Flags |= SimulatedConnectionFlags.DeletePollutants;
                        continue;
                    }

                    writeConnection.RoomEnd = (byte) passage.Target.Index;
                    writeConnection.Flags = default;

                    if (!passage.IsBidirectional) {
                        continue;
                    }

                    ref TempConnection flippedConnection = ref tempConnectionBuffer[tempConnectionsAllocated++];
                    flippedConnection = writeConnection;
                    flippedConnection.RoomStart = writeConnection.RoomEnd;
                    flippedConnection.RoomEnd = writeConnection.RoomStart;
                    flippedConnection.ConnectionIndex = (byte) (tempConnectionsAllocated - 1);
                    flippedConnection.Flags |= SimulatedConnectionFlags.IsReversedPassage;
                }
            }

            simulator.Connections = new SimulatedConnection[tempConnectionsAllocated];
            simulator.DiffusionOrder = new byte[tempConnectionsAllocated];

            Assert.True(tempConnectionsAllocated <= 256, "More than 256 connections!");

            if (tempConnectionsAllocated > 0) {
                // sort to group by room and order by rank
                Unsafe.Quicksort(tempConnectionBuffer, tempConnectionsAllocated, &TempConnection.CompareGroupRank);

                // partition and copy temp connections into output buffer
                fixed (SimulatedConnection* connectionOutput = simulator.Connections) {
                    SimulatedConnection* writeHead = connectionOutput;
                    TempConnection* readHead = tempConnectionBuffer;

                    int groupHead = -1;
                    int groupCount = 0;
                    int currentRoom = -1;
                    for (int connectionIndex = 0; connectionIndex < tempConnectionsAllocated; connectionIndex++) {
                        TempConnection temp = *readHead;
                        // remap instantiation index to connection index, for use later
                        (*readHead++).ConnectionIndex = (byte) connectionIndex;
                        *writeHead++ = ConvertToConnection(temp);

                        if (currentRoom != temp.RoomStart) {
                            Assert.True(temp.RoomStart > currentRoom, "Rooms are not sorted properly!");

                            // crossed boundary into next room, write out group info
                            if (groupCount > 0) {
                                Assert.True(currentRoom >= 0);
                                ref SimulatedRoomNode writeRoom = ref simulator.Rooms[currentRoom];
                                writeRoom.ConnectionsOffset = (byte) groupHead;
                                writeRoom.ConnectionsLength = (byte) groupCount;
                            }
                            currentRoom = temp.RoomStart;
                            groupHead = connectionIndex;
                            groupCount = 1;
                        } else {
                            groupCount++;
                        }

                        // write index into passage->connection pair map
                        WriteConnectionIndexToPassageMap(simulator.PassageToConnectionMap, (byte) connectionIndex, temp);
                    }

                    // write final group
                    if (groupCount > 0) {
                        Assert.True(currentRoom >= 0);
                        ref SimulatedRoomNode writeRoom = ref simulator.Rooms[currentRoom];
                        writeRoom.ConnectionsOffset = (byte) groupHead;
                        writeRoom.ConnectionsLength = (byte) groupCount;
                    }
                }

                // order by rank
                Unsafe.Quicksort(tempConnectionBuffer, tempConnectionsAllocated, &TempConnection.CompareRank);

                for (int i = 0; i < tempConnectionsAllocated; i++) {
                    simulator.DiffusionOrder[i] = tempConnectionBuffer[i].ConnectionIndex;
                }
            }
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct TempConnection {
            public byte RoomStart;
            public byte RoomEnd;
            public byte Rank;
            public SimulatedConnectionFlags Flags;

            // for sorting and writing connection indices back
            public byte PassageIndex;
            public byte ConnectionIndex;

            static public int CompareGroupRank(TempConnection a, TempConnection b) {
                int roomCompare = a.RoomStart - b.RoomStart;
                if (roomCompare != 0) {
                    return roomCompare;
                }

                int rankCompare = a.Rank - b.Rank;
                if (rankCompare != 0) {
                    return rankCompare;
                }

                int endCompare = a.RoomEnd - b.RoomEnd;
                if (endCompare != 0) {
                    return endCompare;
                }

                return a.ConnectionIndex - b.ConnectionIndex;
            }

            static public int CompareRank(TempConnection a, TempConnection b) {
                int rankCompare = a.Rank - b.Rank;
                if (rankCompare != 0) {
                    return rankCompare;
                }

                int roomCompare = a.RoomStart - b.RoomStart;
                if (roomCompare != 0) {
                    return roomCompare;
                }

                int endCompare = a.RoomEnd - b.RoomEnd;
                if (endCompare != 0) {
                    return endCompare;
                }

                return a.ConnectionIndex - b.ConnectionIndex;
            }
        }

        static private SimulatedConnection ConvertToConnection(TempConnection temp) {
            SimulatedConnection c;
            c.Rank = temp.Rank;
            c.PackedFlagsAndPassage = BitPack.Combine(
                BitPack.Pack8((byte) temp.Flags, 3, 0),
                BitPack.Pack8(temp.PassageIndex, 5, 3)
            );
            c.RoomStart = temp.RoomStart;
            c.RoomEnd = temp.RoomEnd;
            return c;
        }

        static private void WriteConnectionIndexToPassageMap(SimulatedConnectionIndexPair[] pairs, byte connectionIndex, in TempConnection connection) {
            ref SimulatedConnectionIndexPair pair = ref pairs[connection.PassageIndex];
            if (pair.ConnectionA == Simulator.NullIndex) {
                pair.ConnectionA = connectionIndex;
            } else {
                Assert.True(pair.ConnectionB == Simulator.NullIndex, "Cannot assign more than two connections per passage");
                pair.ConnectionB = connectionIndex;
            }
        }

        #endregion // Construction

        #region Initial State

        /// <summary>
        /// Resets initial states to 0.
        /// </summary>
        static public void ResetInitialStates(Simulator simulator) {
            Assert.NotNullOrDestroyed(simulator);
            Unsafe.Clear(simulator.InitialRoomConditions);
        }

        /// <summary>
        /// Copies the initial room states into the current simulation state.
        /// </summary>
        static public unsafe void ApplyInitialStates(Simulator simulator) {
            Assert.NotNullOrDestroyed(simulator);

            int roomCount = simulator.InitialRoomConditions.Length;

            fixed(PollutantLevels* initialPtr = simulator.InitialRoomConditions)
            fixed(PollutantLevels* targetPtr = simulator.RoomConditions.Current) {
                Unsafe.FastCopyArray(initialPtr, roomCount, targetPtr);
            }

            simulator.TickCount = 0;
        }

        #endregion // Initial State

        #region Features and Passages

        static public unsafe void ApplyPassageStates(Simulator simulator, BitSet32 enabledPassages) {
            Assert.NotNullOrDestroyed(simulator);

            int passageCount = simulator.PassageToConnectionMap.Length;
            for(int passageIndex = 0; passageIndex < passageCount; passageIndex++) {
                bool isEnabled = enabledPassages.IsSet(passageIndex);
                SimulatedConnectionIndexPair indexPair = simulator.PassageToConnectionMap[passageIndex];
                if (indexPair.ConnectionA != Simulator.NullIndex) {
                    simulator.EnabledConnections.Set(indexPair.ConnectionA, isEnabled);
                }
                if (indexPair.ConnectionB != Simulator.NullIndex) {
                    simulator.EnabledConnections.Set(indexPair.ConnectionB, isEnabled);
                }
            }
        }

        /// <summary>
        /// Accumulates the set of pollutant adjustments made per-feature.
        /// </summary>
        static public unsafe void AccumulateFeatureContributions(Simulator simulator, BitSet64 enabledFeatures) {
            Assert.NotNullOrDestroyed(simulator);

            simulator.AdjustmentQueue.Clear();
            simulator.ExtraDiffusionQueue.Clear();

            int featureCount = simulator.FeatureAdjustmentMap.Length;
            int pollutantCount = simulator.PollutantTypeCount;
            for(int featureIndex = 0; featureIndex < featureCount; featureIndex++) {
                if (!enabledFeatures.IsSet(featureIndex)) {
                    continue;
                }

                SimulatedFeature feature = simulator.FeatureAdjustmentMap[featureIndex];
                for(int p = 0; p < BuildingConsts.MaxPollutants; p++) {
                    sbyte adjust = feature.Adjustments[p];
                    if (adjust != 0) {
                        simulator.AdjustmentQueue.Add(new QueuedAdjustment() {
                            RoomIndex = feature.RoomIndex,
                            PollutantIndex = (byte) p,
                            Adjustment = adjust
                        });
                    }
                }

                if (simulator.FeatureDiffusionAccelerationMap.IsSet(featureIndex)) {
                    simulator.ExtraDiffusionQueue.Set(feature.RoomIndex);
                }
            }
        }

        #endregion // Features and Passages

        #region Simulation

        /// <summary>
        /// Runs the simulation.
        /// </summary>
        static public unsafe void Simulate(Simulator simulator) {
            Assert.NotNullOrDestroyed(simulator);

            SimulationBuffers buffers;
            buffers.OutputLevels = simulator.RoomConditions.Next();
            buffers.InputLevels = simulator.RoomConditions.Back;

            SimulationInputGraph input;
            input.Rooms = simulator.Rooms;
            input.Connections = simulator.Connections;
            input.DiffusionOrder = simulator.DiffusionOrder;
            input.Sources = simulator.AdjustmentQueue;
            input.ExtraDiffusionQueue = simulator.ExtraDiffusionQueue;
            input.EnabledConnections = simulator.EnabledConnections;
            input.PollutantTypeCount = simulator.PollutantTypeCount;
            input.RoomCount = simulator.Rooms.Length;

            StepSimulation(input, ref buffers);
            simulator.TickCount++;

            // TODO: clean up
        }

        /// <summary>
        /// Steps the simulation forward one tick.
        /// </summary>
        static private unsafe void StepSimulation(in SimulationInputGraph graph, ref SimulationBuffers buffers) {
            Unsafe.Clear(buffers.OutputLevels);

            fixed(PollutantLevels* outputLevelPtr = buffers.OutputLevels)
            fixed(PollutantLevels* inputLevelPtr = buffers.InputLevels) {
                Unsafe.FastCopyArray(inputLevelPtr, graph.RoomCount, outputLevelPtr);
            }

            // diffuse, emit, overflow
            PerformDiffusion(graph, ref buffers);
            EmitFromSources(buffers.OutputLevels, graph.Sources);
            HandleOverflows(graph, ref buffers);
        }

        static private unsafe void PerformDiffusion(in SimulationInputGraph graph, ref SimulationBuffers buffers) {
            using (Profiling.Time("Diffusion simulation", ProfileTimeUnits.Microseconds)) {
                // walk the graph in diffusion order (by rank, then room)
                for (int i = 0; i < graph.DiffusionOrder.Length; i++) {
                    int connectionIndex = graph.DiffusionOrder[i];
                    if (!graph.EnabledConnections.IsSet(connectionIndex)) {
                        continue;
                    }

                    DiffuseOverConnection(graph, ref buffers, connectionIndex);
                }

                foreach(var roomIndexBit in graph.ExtraDiffusionQueue) {
                    SimulatedRoomNode room = graph.Rooms[roomIndexBit];
                    if (room.ConnectionsLength <= 0) {
                        continue;
                    }

                    for(int i = 0; i < room.ConnectionsLength; i++) {
                        DiffuseOverConnection(graph, ref buffers, room.ConnectionsOffset + i);
                    }
                }
            }
        }

        static private unsafe void DiffuseOverConnection(in SimulationInputGraph graph, ref SimulationBuffers buffers, int connectionIndex) {
            SimulatedConnection connection = graph.Connections[connectionIndex];

            // when transferring, remove from input AND output
            // add ONLY to output
            // this will keep pollutants from skipping over nodes in one step

            ref PollutantLevels srcLevels = ref buffers.InputLevels[connection.RoomStart];
            ref PollutantLevels srcLevelsOutput = ref buffers.OutputLevels[connection.RoomStart];

            SimulatedConnectionFlags flags = (SimulatedConnectionFlags)BitPack.Unpack8(connection.PackedFlagsAndPassage, 3, 0);
            byte passageIndex = BitPack.Unpack8(connection.PackedFlagsAndPassage, 5, 3);

            if ((flags & SimulatedConnectionFlags.DeletePollutants) != 0) {
                for (int p = 0; p < graph.PollutantTypeCount; p++) {
                    if (srcLevels[p] > 0) {
                        srcLevels[p] -= 1;

                        Assert.True(srcLevelsOutput[p] > 0, "Source output levels too low");
                        srcLevelsOutput[p] -= 1;

#if SIM_DIFFUSION_DEBUG
                        Log.Msg("deleting 1 unit of pollutant {0} from room {1}", p, connection.RoomStart);
#endif // SIM_DIFFUSION_DEBUG
                    }
                }
            } else {
                ref PollutantLevels dstLevelsOutput = ref buffers.OutputLevels[connection.RoomEnd];

                for (int p = 0; p < graph.PollutantTypeCount; p++) {
                    if (srcLevels[p] >= dstLevelsOutput[p] + SimulationConsts.DiffusionDifferenceThreshold) {
                        srcLevels[p] -= 1;
                        dstLevelsOutput[p] += 1;

                        Assert.True(srcLevelsOutput[p] > 0, "Source output levels too low");
                        srcLevelsOutput[p] -= 1;

#if SIM_DIFFUSION_DEBUG
                        Log.Msg("moved 1 unit of pollutant {0} from room {1} to room {2}", p, connection.RoomStart, connection.RoomEnd);
#endif // SIM_DIFFUSION_DEBUG
                    }
                }
            }
        }

        static private unsafe void EmitFromSources(PollutantLevels[] roomLevels, WorkList<QueuedAdjustment> sources) {
            using (Profiling.Time("Emission simulation", ProfileTimeUnits.Microseconds)) {
                int sourceCount = sources.Count;
                fixed (QueuedAdjustment* sourcePtr = sources.InternalArray) {
                    // sorting this by room and pollutant will mean we're hitting our cached room data more frequently
                    Unsafe.Quicksort(sourcePtr, sourceCount, &SortAdjustmentsByRoomAndPollutant);

                    QueuedAdjustment* head = sourcePtr;

                    // apply changes
                    while (sourceCount-- > 0) {
                        QueuedAdjustment source = *head++;
                        ref byte level = ref roomLevels[source.RoomIndex][source.PollutantIndex];
                        level = (byte)Math.Max(level + source.Adjustment, 0);
                        Assert.True(level <= SimulationConsts.MaxPollutantLevel);

#if SIM_DIFFUSION_DEBUG
                        Log.Msg("added {0} units of pollutant {1} to room {2}", source.Adjustment, source.PollutantIndex, source.RoomIndex);
#endif // SIM_DIFFUSION_DEBUG
                    }
                }
            }
        }

        static private int SortAdjustmentsByRoomAndPollutant(QueuedAdjustment a, QueuedAdjustment b) {
            int roomDiff = a.RoomIndex - b.RoomIndex;
            int typeDiff = a.PollutantIndex - b.PollutantIndex;

            if (roomDiff != 0) {
                return roomDiff;
            }

            if (typeDiff != 0) {
                return typeDiff;
            }

            return 0;
        }

        static private unsafe void HandleOverflows(in SimulationInputGraph graph, ref SimulationBuffers buffers) {
            uint* visitedRoomMask = stackalloc uint[BuildingConsts.MaxPollutants];
            bool diffused;
            int cycleCount = 0;
            using (Profiling.Time("Overflow simulation", ProfileTimeUnits.Microseconds)) {
                do {
                    diffused = false;
                    for (int roomIdx = 0; roomIdx < graph.RoomCount; roomIdx++) {
                        uint roomBit = 1u << roomIdx;
                        ref PollutantLevels levels = ref buffers.OutputLevels[roomIdx];
                        SimulatedRoomNode roomNode = graph.Rooms[roomIdx];
                        int nextRoomIdx;
                        if (roomNode.ConnectionsLength > 0) {
                            nextRoomIdx = graph.Connections[roomNode.ConnectionsOffset].RoomEnd;
                        } else {
                            nextRoomIdx = -1;
                        }

                        for (int pollutantIdx = 0; pollutantIdx < BuildingConsts.MaxPollutants; pollutantIdx++) {
                            if ((visitedRoomMask[pollutantIdx] & roomBit) != 0) {
                                continue;
                            }
                            int toDiffuse = levels[pollutantIdx] - (int)SimulationConsts.OverflowThreshold;
                            if (toDiffuse <= 0) {
                                continue;
                            }

                            levels[pollutantIdx] = (byte)SimulationConsts.OverflowThreshold;
                            visitedRoomMask[pollutantIdx] |= roomBit;
                            diffused = true;

                            bool canDiffuseToNextRoom = nextRoomIdx >= 0 && (visitedRoomMask[pollutantIdx] & (1u << nextRoomIdx)) == 0;
                            if (canDiffuseToNextRoom) {
                                buffers.OutputLevels[nextRoomIdx][pollutantIdx] += (byte)toDiffuse;
                            }

#if SIM_DIFFUSION_DEBUG
                            if (canDiffuseToNextRoom) {
                                Log.Msg("diffused {0} overflow units of pollutant {1} from room {2} to {3}", toDiffuse, pollutantIdx, roomIdx, nextRoomIdx);
                            } else {
                                Log.Msg("removed {0} overflow units of pollutant {1} from room {2}", toDiffuse, pollutantIdx, roomIdx);
                            }
#endif // SIM_DIFFUSION_DEBUG
                        }
                    }
                    cycleCount++;
                } while (diffused);
            }

#if SIM_DIFFUSION_DEBUG
            Log.Msg("evaluated overflow in {0} cycles", cycleCount);
#endif // SIM_DIFFUSION_DEBUG
        }

        #endregion // Simulation

        #region Debugging

        static public void DumpPollutantLevels(PollutantLevels[] levels, StringHash32[] roomNames, StringHash32[] pollutantNames) {
            int pollutantCount = pollutantNames.Length;
            int roomCount = levels.Length;
            Assert.True(roomNames.Length == roomCount);

            using(PooledStringBuilder psb = PooledStringBuilder.CreateLarge()) {
                psb.Builder.Append("| ");
                AppendColumnRightPad(psb, "Room Name", 32);
                for(int p = 0; p < pollutantCount; p++) {
                    psb.Builder.Append(" | ");
                    AppendColumnRightPad(psb, pollutantNames[p].ToDebugString(), 16);
                }
                psb.Builder.Append(" |");
                int fullWidth = psb.Builder.Length;
                psb.Builder.Append("\n").Append('-', fullWidth);
                for(int i = 0; i < roomCount; i++) {
                    psb.Builder.Append("\n| ");
                    AppendColumnRightPad(psb, roomNames[i].ToDebugString(), 32);
                    for(int p = 0; p < pollutantCount; p++) {
                        psb.Builder.Append(" | ");
                        AppendColumnLeftPad(psb, levels[i][p].ToStringLookup(), 16);
                    }
                    psb.Builder.Append(" |");
                }
                psb.Builder.Append("\n").Append('-', fullWidth);

                Log.Msg(psb.Builder.Flush());
            }
        }

        static private void AppendColumnRightPad(StringBuilder sb, string value, int width) {
            int padding = width - Math.Min(value.Length, width);
            sb.Append(value, 0, width - padding);
            sb.Append(' ', padding);
        }

        static private void AppendColumnLeftPad(StringBuilder sb, string value, int width) {
            int padding = width - Math.Min(value.Length, width);
            sb.Append(' ', padding);
            sb.Append(value, 0, width - padding);
        }

        #endregion // Debuggin
    }

    static public class SimulationConsts {
        // In the absence of compile-time asserts, this will suffice to alert us.
        private const byte StaticCheck_DiffusionThresholdIsValid = (DiffusionDifferenceThreshold > 0 ? 0 : -1);
        private const byte StaticCheck_OverflowThresholdIsValid = (OverflowThreshold >= 3 ? 0 : -1);
        private const byte StaticCheck_MaximumIsValid = ((MaxPollutantLevel > OverflowThreshold && OverflowThreshold > DiffusionDifferenceThreshold) ? 0 : -1);

        public const uint MaxPollutantLevel = 15;
        public const uint OverflowThreshold = 4;
        public const uint DiffusionDifferenceThreshold = 2;
    }
}