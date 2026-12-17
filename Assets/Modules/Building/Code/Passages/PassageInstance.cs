using Airborne.Map;
using Airborne.Pollutants;
using BeauUtil;
using BeauUtil.Debugger;
using FieldDay.Components;
using FieldDay.Scripting;
using ScriptableBake;
using System;
using UnityEngine;

namespace Airborne.Building {
    [RequireComponent(typeof(MapElementDescriptor))]
    public sealed class PassageInstance : ScriptActorComponent, IBaked {
        [HideInInspector] public StringHash32 Id;
        [HideInInspector] public int Index;
        [HideInInspector] public MapElementDescriptor MapElement;

        [Required] public RoomInstance Source;
        public RoomInstance Target;
        [Range(1, 24)] public int Rank = 1;
        public bool IsBidirectional = true;

#if UNITY_EDITOR

        private void Reset() {
            Source = GetComponentInParent<RoomInstance>();
        }

        int IBaked.Order { get { return -999; } }

        bool IBaked.Bake(BakeFlags flags, BakeContext context) {
            Id = StringHash32.First(ScriptUtility.ActorId(this), name);
            MapElement = GetComponent<MapElementDescriptor>();
            if (!Source) {
                Source = GetComponentInParent<RoomInstance>();
            }
            return true;
        }

#endif // UNITY_EDITOR
    }

    static public partial class PassageUtility {

    }
}