using System;
using BeauUtil;
using FieldDay.Components;
using ScriptableBake;
using UnityEngine;

namespace Airborne.Building {
    public class RoomRenderElement : BatchedComponent, IBaked {
        [HideInInspector] public StringHash32 Id;
        [HideInInspector] public int Index;
        
        [NonSerialized] public RenderElementState State;
        
        public readonly CastableEvent<RenderElementState> OnStateChange = new CastableEvent<RenderElementState>();
        
#if UNITY_EDITOR

        int IBaked.Order { get { return -1001; } }

        bool IBaked.Bake(BakeFlags flags, BakeContext context) {
            Id = name;
            return true;
        }

#endif // UNITY_EDITOR
        
        public void OnRoomEnabled() {
            OnStateChange.Invoke(State);
        }

        public void OnRoomDisabled() {
            OnStateChange.Invoke(RenderElementState.Disabled);
        }
    }

    public enum RenderElementState {
        Enabled,
        NotAnimating,
        Disabled
    }
}