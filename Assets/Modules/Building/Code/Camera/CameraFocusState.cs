using System;
using BeauRoutine;
using BeauUtil;
using BeauUtil.Debugger;
using FieldDay.SharedState;
using Unity.IL2CPP.CompilerServices;
using UnityEngine;

namespace Airborne.Building {
    public sealed class CameraFocusState : SharedStateComponent {
        public float FollowStrength = 4;
        [Required] public Camera Camera;
        [Required] public Transform CameraRoot;

        [NonSerialized] public Transform CurrentTarget;
        [NonSerialized] public CameraRail CurrentRail;
    }

    static public class CameraFocusUtility {
        /// <summary>
        /// Sets the target Transform for the focusing camera.
        /// </summary>
        static public void SetFocus(CameraFocusState state, Transform target) {
            Assert.NotNullOrDestroyed(state);
            state.CurrentTarget = target;
        }

        /// <summary>
        /// Sets the current rail (bounds + size) for the focusing camera.
        /// </summary>
        static public void SetRail(CameraFocusState state, CameraRail rail) {
            Assert.NotNullOrDestroyed(state);
            state.CurrentRail = rail;

            if (rail) {
                state.Camera.orthographicSize = rail.ClipHeight / 2;
            }
        }

        /// <summary>
        /// Returns the position the focusing camera should be moving towards.
        /// </summary>
        static public Vector2 ComputeDesiredPosition(CameraFocusState state) {
            Assert.NotNullOrDestroyed(state);

            Vector2 position;
            if (state.CurrentTarget != null) {
                position = state.CurrentTarget.position;
            } else {
                position = state.CameraRoot.position;
            }

            if (state.CurrentRail) {
                position = ClampPositionToRail(position, state.CurrentRail);
            }

            return position;
        }

        /// <summary>
        /// Returns the current position of the focusing camera.
        /// </summary>
        static public Vector2 GetCurrentPosition(CameraFocusState state) {
            Assert.NotNullOrDestroyed(state);
            return state.CameraRoot.position;
        }

        /// <summary>
        /// Clamps the given position to the given rail.
        /// </summary>
        [Il2CppSetOption(Option.NullChecks, false)]
        static public Vector2 ClampPositionToRail(Vector2 position, CameraRail rail) {
            Assert.NotNullOrDestroyed(rail);
            Vector2 offset = rail.transform.position;
            float minX = Math.Min(rail.PointA.x, rail.PointB.x);
            float maxX = Math.Max(rail.PointA.x, rail.PointB.x);
            float minY = Math.Min(rail.PointA.y, rail.PointB.y);
            float maxY = Math.Max(rail.PointA.y, rail.PointB.y);
            position.x = offset.x + Math.Min(Math.Max(position.x - offset.x, minX), maxX);
            position.y = offset.y + Math.Min(Math.Max(position.y - offset.y, minY), maxY);
            return position;
        }

        /// <summary>
        /// Snaps the camera focus to its current target.
        /// </summary>
        static public void SnapToTarget(CameraFocusState state) {
            Assert.NotNullOrDestroyed(state);

            Vector2 desiredPosition = ComputeDesiredPosition(state);
            
            Vector3 rootPos = state.CameraRoot.position;
            rootPos.x = desiredPosition.x;
            rootPos.y = desiredPosition.y;
            state.CameraRoot.position = rootPos;
        }

        /// <summary>
        /// Moves the camera focus towards its current target.
        /// </summary>
        static public void MoveTowardsTarget(CameraFocusState state, float deltaTime) {
            Assert.NotNullOrDestroyed(state);

            Vector2 current = GetCurrentPosition(state);
            Vector2 target = ComputeDesiredPosition(state);
            Vector2 nextPos;

            const float epsilonSq = (1f / 64) * (1f / 64);

            float sqDist = Vector2.SqrMagnitude(target - current);
            if (sqDist < epsilonSq) {
                nextPos = target;
            } else {
                float lerp = TweenUtil.Lerp(state.FollowStrength, deltaTime);
                nextPos = Vector2.LerpUnclamped(current, target, lerp);
                if (state.CurrentRail) {
                    nextPos = ClampPositionToRail(nextPos, state.CurrentRail);
                }
            }

            Vector3 rootPos = state.CameraRoot.position;
            rootPos.x = nextPos.x;
            rootPos.y = nextPos.y;
            state.CameraRoot.position = rootPos;
        }
    }
}