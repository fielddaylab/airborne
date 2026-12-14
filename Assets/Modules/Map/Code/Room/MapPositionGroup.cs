using BeauUtil;
using BeauUtil.Debugger;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Airborne
{
    public class MapPositionGroup : MonoBehaviour
    {
        public Transform[] Positions;
    }

    public static class MapPositionUtility
    {
        public static void LayOut(MapPositionGroup group, MapVisualsState visualsState, List<StringHash32> toLayOut)
        {
            for (int i = 0; i < toLayOut.Count; i++)
            {
                var interactable = visualsState.ObjectLookup[toLayOut[i]];

                interactable.transform.parent = group.Positions[i];
                interactable.Rect.anchoredPosition = Vector3.zero;
                interactable.Rect.localScale = Vector3.one;
            }
        }
    }
}
