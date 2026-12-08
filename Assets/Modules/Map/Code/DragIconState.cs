using BeauPools;
using FieldDay.SharedState;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Airborne
{
    public class DragIconState : SharedStateComponent
    {
        public LayerMask InteractionMask;

        [Serializable] public sealed class DragIconPool : SerializablePool<InteractableIcon> { }
        public DragIconPool IconPool;

        public Canvas DragCanvas;

        public RectTransform ContainerRect;

        [HideInInspector] public InteractableIcon CurrentDrag;
        [HideInInspector] public List<RaycastResult> RaycastResults = new List<RaycastResult>();
    }

    public static partial class DragUtility
    {
        public static void ReleaseDrag(DragIconState state)
        {
            if (state.CurrentDrag == null) { return; }

            state.IconPool.Free(state.CurrentDrag);
            state.CurrentDrag = null;
        }

        public static void GeneratePooledIcon(DragIconState state, out InteractableIcon generated)
        {
            generated = state.IconPool.Alloc();
        }

        public static void RegisterDrag(DragIconState state, InteractableIcon newDrag)
        {
            state.CurrentDrag = newDrag;
        }
    }
}
