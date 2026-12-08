using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Airborne
{
    public class DragReceiver : MonoBehaviour
    {
        public RectTransform Rect;
    }

    public static partial class DragUtility
    {
        public static void RequestInsertIntoReceiver(DragReceiver receiver, InteractableIcon toInsert)
        {
            // TODO: apply data if dragged data is accepted in this slot
        }
    }
}
