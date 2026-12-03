using UnityEngine;
using FieldDay.Debugging;
using BeauUtil;



#if UNITY_EDITOR
using UnityEditor;
#endif // UNITY_EDITOR

namespace Airborne.Building {
    public sealed class CameraRail : MonoBehaviour {
        public float ClipHeight = 12;

        [Header("Range")]
        public Vector2 PointA;
        public Vector2 PointB;

#if UNITY_EDITOR
        private void OnDrawGizmos() {
            Gizmos.color = Color.red.WithAlpha(0.3f);

            Vector3 size = new Vector3(ClipHeight * 4 / 3, ClipHeight, 0);
            
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawWireCube(PointA, size);

            if (PointA != PointB) {
                Gizmos.DrawWireCube(PointB, size);
                Gizmos.color = ColorBank.Yellow.WithAlpha(0.5f);
                Gizmos.DrawLine(PointA, PointB);
            }
        }

        private void OnDrawGizmosSelected() {
            if (!DebugFlags.IsSelected(gameObject)) {
                return;
            }

            Gizmos.color = Color.red.WithAlpha(0.3f);

            Vector3 size = new Vector3(ClipHeight * 4 / 3, ClipHeight, 0);

            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawCube(PointA, size);
            if (PointA != PointB) {
                Gizmos.DrawCube(PointB, size);
                Gizmos.color = ColorBank.Yellow.WithAlpha(1f);
                Gizmos.DrawLine(PointA, PointB);
            }
        }
#endif // UNITY_EDITOR
    }
}