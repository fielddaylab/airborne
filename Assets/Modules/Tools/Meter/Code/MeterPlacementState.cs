using Airborne.Building;
using Airborne.Inventory;
using BeauUtil;
using BeauUtil.Debugger;
using FieldDay.SharedState;
using System;
using UnityEngine;

namespace Airborne.Tools {
    public sealed class MeterPlacementState : SharedStateComponent {
        [NonSerialized] public bool MeterPlacementRequested;
        [NonSerialized] public int RequestedMeterRoomIndex;
        [NonSerialized] public int RequestedMeterPollutantIndex;
        [NonSerialized] public Vector2 RequestedMeterPosition;
    }

    static public partial class MeterPlacementUtility {
        /// <summary>
        /// Finds the closest unused meter post within the given room.
        /// </summary>
        static public int FindBestMeterPostInRoom(BuildingManifest manifest, BuildingState buildingState, int roomIndex, Vector2 closestToPoint) {
            BitSet32 meterPosts = BuildingLookup.ComputePostsWithType(manifest.Rooms[roomIndex], ActionPostType.Meter);
            BitSet32 occupiedPostsInRoom = ComputeUsedMeterPostsInRoom(buildingState.Meters, roomIndex);
            int postIndex = BuildingLookup.FindClosestPost(manifest.Rooms[roomIndex], meterPosts & ~occupiedPostsInRoom, closestToPoint);
            Assert.True(postIndex >= 0, "No more available posts in room {0}!", roomIndex);
            return postIndex;
        }

        /// <summary>
        /// Computes a mask of used meter post indicies in the given room.
        /// </summary>
        static public BitSet32 ComputeUsedMeterPostsInRoom(RuntimeMeterState[] meters, int roomIndex) {
            BitSet32 occupiedPostsInRoom = default;

            for (int i = 0; i < meters.Length; i++) {
                var placement = meters[i];
                if (placement.RoomIndex == roomIndex) {
                    occupiedPostsInRoom.Set(placement.PostIndex);
                }
            }

            return occupiedPostsInRoom;
        }

        /// <summary>
        /// Computes a mask of used pollutant meters in the given room.
        /// </summary>
        static public byte ComputeUsedPollutantMetersInRoom(RuntimeMeterState[] meters, int roomIndex) {
            byte pollutantMask = default;

            for (int i = 0; i < meters.Length; i++) {
                var placement = meters[i];
                if (placement.RoomIndex == roomIndex) {
                    pollutantMask |= (byte) (1 << placement.PollutantIndex);
                }
            }

            return pollutantMask;
        }

        /// <summary>
        /// Copies the contents of a runtime meter to inventory.
        /// </summary>
        static public void CopyRuntimeMeterToInventory(RuntimeMeterState src, ref MeterPlacementRecord dest) {
            dest.RoomIndex = src.RoomIndex;
            dest.PostIndex = src.PostIndex;
            dest.PollutantIndex = src.PollutantIndex;
        }

        /// <summary>
        /// Copies the contents of an inventory meter to runtime.
        /// </summary>
        static public void CopyInventoryMeterToRuntime(MeterPlacementRecord src, ref RuntimeMeterState dest) {
            dest.RoomIndex = src.RoomIndex;
            dest.PostIndex = src.PostIndex;
            dest.PollutantIndex = src.PollutantIndex;
        }
    }
}