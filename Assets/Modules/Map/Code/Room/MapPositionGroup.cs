using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Airborne
{
    public class MapPositionGroup : MonoBehaviour
    {
        public Transform[] Positions;
        [HideInInspector] public byte FilledState; // 0 if empty, 1 if filled
    }

    public static class MapPositionUtility
    {
        public static void SetBitFilled(MapPositionGroup group, int bitIndex)
        {
            group.FilledState |= (byte)(1 << bitIndex);
        }

        public static void SetBitEmpty(MapPositionGroup group, int bitIndex)
        {
            group.FilledState &= (byte)~(1 << bitIndex);

        }

        public static int FirstEmptyIndex(MapPositionGroup group)
        {
            for (int i = 0; i < group.Positions.Length; i++)
            {
                if ((group.FilledState & (1 << i)) == 0)
                {
                    return i;
                }
            }
            return -1;
        }
    }
}
