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
    }
}