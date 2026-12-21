using Airborne.Building;
using BeauPools;
using FieldDay;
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

        public static void ReplicateIconData(InteractableIcon copyFrom, InteractableIcon copyTo)
        {
            copyTo.PrimaryImage.sprite = copyFrom.PrimaryImage.sprite;
            copyTo.SecondaryImage.sprite = copyFrom.SecondaryImage != null ? copyFrom.SecondaryImage.sprite : null;
            copyTo.SecondaryImage.enabled = copyFrom.SecondaryImage != null ? copyFrom.SecondaryImage.enabled : false;
            copyTo.CanInitiateDrag = false;
            copyTo.PageCategory = copyFrom.PageCategory;
            copyTo.DataId = copyFrom.DataId;
            copyTo.TheoryDataType = copyFrom.TheoryDataType;
            if (copyFrom.TheoryDataType == BuildingObjectType.Passage && copyFrom.TryGetComponent(out MapPassage mapPassage))
            {
                copyTo.DataId = BuildingLookup.GetPassageId(Find.State<BuildingManifest>(), mapPassage.PassageIndex);
            }

            // generate sub-display for meters
            if (copyFrom.SubDisplay != null)
            {
                copyTo.SubDisplay.gameObject.SetActive(copyFrom.SubDisplay.gameObject.activeInHierarchy);
                copyTo.SubDisplay.FrameImg.sprite = copyFrom.SubDisplay.FrameImg.sprite;
                copyTo.SubDisplay.Label.color = copyFrom.SubDisplay.Label.color;
                copyTo.SubDisplay.Label.SetText(copyFrom.SubDisplay.Label.text);
                for (int i = 0; i < copyFrom.SubDisplay.Blocks.Length; i++)
                {
                    copyTo.SubDisplay.Blocks[i].Img.sprite = copyFrom.SubDisplay.Blocks[i].Img.sprite;
                    copyTo.SubDisplay.Blocks[i].Img.color = copyFrom.SubDisplay.Blocks[i].Img.color;
                }
            }
            else
            {
                copyTo.SubDisplay.gameObject.SetActive(false);
            }
        }
    }
}
