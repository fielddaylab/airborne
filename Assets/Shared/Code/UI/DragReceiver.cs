using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Airborne
{
    public class DragReceiver : MonoBehaviour
    {
        public RectTransform Rect;
        public TheoryDataType AcceptedDataType;

        [HideInInspector] public bool IsLocked;

        public InteractableIcon Display;
    }

    public static partial class DragUtility
    {
        public static void RequestInsertIntoReceiver(DragReceiver receiver, InteractableIcon toInsert)
        {
            // apply data if dragged data is accepted in this slot
            if (toInsert.TheoryDataType != receiver.AcceptedDataType) { return; }
            if (receiver.IsLocked) { return; }


        }

        public static void SetAcceptedDataType(DragReceiver receiver, TheoryDataType dataType)
        {
            receiver.AcceptedDataType = dataType;
        }
    }
}
