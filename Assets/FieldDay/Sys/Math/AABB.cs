using BeauUtil;
using System;
using UnityEngine;
using System.Runtime.CompilerServices;
using Unity.IL2CPP.CompilerServices;

namespace FieldDay.Mathematics {
    [Serializable]
    public struct RectExtents {
        public float MinX;
        public float MinY;
        public float MaxX;
        public float MaxY;
    }

    static public class AABB {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static public float SqrDistToRect(float x, float y, float minX, float minY, float maxX, float maxY) {
            float dx = x - Math.Max(minX, Math.Min(x, maxX));
            float dy = y - Math.Max(minY, Math.Min(y, maxY));
            return dx * dx + dy * dy;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static public float SqrDistToRect(float x, float y, RectExtents extents) {
            return SqrDistToRect(x, y, extents.MinX, extents.MinY, extents.MaxX, extents.MaxY);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static public float SqrDistToRect(Vector2 point, RectExtents extents) {
            return SqrDistToRect(point.x, point.y, extents.MinX, extents.MinY, extents.MaxX, extents.MaxY);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static public bool ContainedInRect(float x, float y, float minX, float minY, float maxX, float maxY) {
            return x >= minX & x <= maxX & y >= minY & y <= maxY;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static public bool ContainedInRect(float x, float y, RectExtents extents) {
            return ContainedInRect(x, y, extents.MinX, extents.MinY, extents.MaxX, extents.MaxY);
        }

        #region Collections

        /// <summary>
        /// Returns the index of the first RectExtents containing the given point.
        /// </summary>
        [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
        [Il2CppSetOption(Option.NullChecks, false)]
        static public int ComputeContainingIndex(RectExtents[] extents, float x, float y) {
            int count = extents.Length;
            for (int i = 0; i < count; i++) {
                if (AABB.ContainedInRect(x, y, extents[i])) {
                    return i;
                }
            }
            return -1;
        }

        /// <summary>
        /// Returns the index of the RectExtents closest to given point.
        /// </summary>
        [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
        [Il2CppSetOption(Option.NullChecks, false)]
        static public int ComputeClosestIndex(RectExtents[] extents, float x, float y) {
            int count = extents.Length;
            if (count <= 0) {
                return -1;
            }

            int closestIndex = 0;
            float closestSqDist = AABB.SqrDistToRect(x, y, extents[0]);

            for (int i = 1; i < count; i++) {
                float distSq = SqrDistToRect(x, y, extents[i]);
                if (distSq < closestSqDist) {
                    closestSqDist = distSq;
                    closestIndex = i;
                }
            }
            return closestIndex;
        }

        #endregion // Collections
    }
}