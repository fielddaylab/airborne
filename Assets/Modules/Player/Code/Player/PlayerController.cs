using System;
using Airborne.Building;
using FieldDay.Scripting;
using FieldDay.UI;
using UnityEngine;

namespace Airborne.Player {
    public sealed class PlayerController : ScriptActorComponent {
        public WorldInputLayer Input;

        [Header("Movement")]
        public CharacterBody Body;
        public float MoveSpeed = 2;
        public LayerMask SolidMask;

        [NonSerialized] public Vector2 LookVector = Vector2.right;

        [NonSerialized] public Vector2 CachedPreviousPoint;
    }
}