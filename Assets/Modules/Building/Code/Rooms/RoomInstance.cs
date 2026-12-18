using System;
using Airborne.Map;
using BeauUtil;
using BeauUtil.Debugger;
using FieldDay.Components;
using FieldDay.Scripting;
using ScriptableBake;
using TinyIL;
using UnityEngine;

namespace Airborne.Building {
    [RequireComponent(typeof(MapElementDescriptor))]
    public sealed class RoomInstance : ScriptActorComponent, IBaked {
        #region Auto-generated

        [HideInInspector] public StringHash32 Id;
        [HideInInspector] public int Index;
        [HideInInspector] public MapElementDescriptor MapElement;

        [HideInInspector] public ActionPost[] Posts;
        [HideInInspector] public RoomRenderElement[] RenderElements;

        [HideInInspector] public BitSet32 PassageMask;
        [HideInInspector] public BitSet64 FeatureMask;

        #endregion // Auto-generated

        [Required] public CameraRail CameraBounds;

#if UNITY_EDITOR

        int IBaked.Order { get { return -1001; } }

        bool IBaked.Bake(BakeFlags flags, BakeContext context) {
            Id = StringHash32.First(ScriptUtility.ActorId(this), name);
            MapElement = GetComponent<MapElementDescriptor>();

            if (!CameraBounds) {
                CameraBounds = GetComponentInChildren<CameraRail>(true);
            }

            Posts = GetComponentsInChildren<ActionPost>(true);
            Array.Sort(Posts, (a, b) => a.Id.CompareTo(b.Id));
            for(int i = 0; i < Posts.Length; i++) {
                Posts[i].Index = i;
            }

            RenderElements = GetComponentsInChildren<RoomRenderElement>(true);
            Array.Sort(RenderElements, (a, b) => a.Id.CompareTo(b.Id));

            PassageMask = default;
            FeatureMask = default;
            return true;
        }

#endif // UNITY_EDITOR
    }

    static public partial class BuildingLookup {
        #region Post Name Resolution

        static public int GetPostIndex(RoomInstance room, StringHash32 postName) {
            Assert.NotNullOrDestroyed(room);
            for(int i = 0; i < room.Posts.Length; i++) {
                var post = room.Posts[i];
                if (post.Id == postName) {
                    return i;
                }
            }
            Assert.Fail("Post '{0}' not present in room '{1}'", postName, room.Id);
            return -1;
        }

        static public StringHash32 GetPostName(RoomInstance room, int postIndex) {
            Assert.NotNullOrDestroyed(room);
            Assert.True(postIndex >= 0 && postIndex < room.Posts.Length, "Post index {0} is out of range");
            return room.Posts[postIndex].Id;
        }

        static public ActionPost GetPostInstance(RoomInstance room, int postIndex) {
            Assert.NotNullOrDestroyed(room);
            Assert.True(postIndex >= 0 && postIndex < room.Posts.Length, "Post index {0} is out of range");
            return room.Posts[postIndex];
        }

        #endregion // Post Name Resolution

        /// <summary>
        /// Computes a mask of all posts with the given type.
        /// </summary>
        static public BitSet32 ComputePostsWithType(RoomInstance room, ActionPostType postType) {
            BitSet32 mask = default;

            ActionPost[] posts = room.Posts;
            int postCount = posts.Length;
            for (int i = 0; i < postCount; i++) {
                ActionPost post = posts[i];
                mask.Set(i, post.Type == postType);
            }

            return mask;
        }

        /// <summary>
        /// Finds the closest post to the given point among the given set.
        /// </summary>
        static public int FindClosestPost(RoomInstance room, BitSet32 availablePosts, Vector2 closestToPoint) {
            ActionPost[] posts = room.Posts;
            
            int closestIndex = -1;
            float closestIndexSqrDist = float.MaxValue;
            foreach (var postIndex in availablePosts) {
                ActionPost post = posts[postIndex];

                Vector2 vec = post.Position - closestToPoint;
                vec.y *= BuildingConsts.FakeViewTiltYMult;
                float distSqr = Vector2.SqrMagnitude(vec);
                if (distSqr < closestIndexSqrDist) {
                    closestIndex = postIndex;
                    closestIndexSqrDist = distSqr;
                }
            }

            return closestIndex;
        }

        /// <summary>
        /// Snaps a transform to the given room and post along the XY plane.
        /// </summary>
        static public Vector2 GetPostPosition(BuildingManifest manifest, int roomIndex, int postIndex) {
            RoomInstance room = BuildingLookup.GetRoomInstance(manifest, roomIndex);
            ActionPost post = BuildingLookup.GetPostInstance(room, postIndex);
            return post.Position;
        }
    }

    static public partial class BuildingUtility {
        /// <summary>
        /// Snaps a transform to the given room and post along the XY plane.
        /// </summary>
        static public void SnapObjectToPost(Transform transform, BuildingManifest manifest, int roomIndex, int postIndex) {
            Vector3 newPos = BuildingLookup.GetPostPosition(manifest, roomIndex, postIndex);
            newPos.z = transform.position.z;
            transform.position = newPos;
        }

        /// <summary>
        /// Snaps a transform to the given room and post along the XY plane.
        /// </summary>
        static public void SnapObjectToPost(Transform transform, BuildingManifest manifest, int roomIndex, int postIndex, out ActionPost post) {
            Vector3 newPos = BuildingLookup.GetPostPosition(manifest, roomIndex, postIndex);
            newPos.z = transform.position.z;
            transform.position = newPos;
            post = manifest.Rooms[roomIndex].Posts[postIndex];
        }
    }
}