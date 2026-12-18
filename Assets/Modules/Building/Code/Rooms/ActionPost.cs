using System;
using BeauPools;
using BeauUtil;
using FieldDay.Components;
using FieldDay.Scripting;
using ScriptableBake;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif // UNITY_EDITOR

namespace Airborne.Building {
    /// <summary>
    /// Named location within a room.
    /// Indicates what action should be taken by residents when posted there.
    /// </summary>
    public sealed class ActionPost : BatchedComponent, IBaked {
        [HideInInspector] public StringHash32 Id;
        [HideInInspector] public int Index;
        [HideInInspector] public Vector2 Position;

        public ActionPostType Type;
        public ActionPostFlags Flags;
        public CharacterFacingDirection Facing;

#if UNITY_EDITOR

        private void OnDrawGizmos() {
            Gizmos.matrix = transform.localToWorldMatrix;
            
            switch(Type) {
                case ActionPostType.Item:
                    Gizmos.color = ColorBank.Green;
                    Gizmos.DrawSphere(default, 0.15f);
                    break;
                case ActionPostType.Resident:
                    Gizmos.color = ColorBank.Yellow;
                    Gizmos.DrawSphere(default, 0.2f);
                    break;
                case ActionPostType.Meter:
                    Gizmos.color = ColorBank.Navy;
                    Gizmos.DrawSphere(default, 0.15f);
                    break;
                case ActionPostType.PlayerSpawn:
                    Gizmos.color = ColorBank.CornflowerBlue;
                    Gizmos.DrawSphere(default, 0.2f);
                    break;
            }

            Handles.color = ColorBank.Black;
            Handles.matrix = Gizmos.matrix;
            Handles.zTest = UnityEngine.Rendering.CompareFunction.Always;
            Handles.Label(new Vector3(0, 0.5f, -1), name, EditorStyles.boldLabel);
        }

        int IBaked.Order { get { return -1001; } }

        bool IBaked.Bake(BakeFlags flags, BakeContext context) {
            Id = StringHash32.First(ScriptUtility.ActorId(this), name);
            Position = transform.position;
            return true;
        }

#endif // UNITY_EDITOR
    }

    public enum ActionPostType : uint {
        Resident,
        Item,
        Meter,
        PlayerSpawn
    }

    [Flags]
    public enum ActionPostFlags : uint {
        PrioritizeForMeters = 0x01
    }
}