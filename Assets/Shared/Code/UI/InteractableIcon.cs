using Airborne.Building;
using Airborne.Inventory;
using BeauRoutine;
using BeauUtil;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Airborne
{
    public class InteractableIcon : MonoBehaviour
    {
        public RectTransform Rect;
        public Image PrimaryImage;
        public Image SecondaryImage;
        public bool CanInitiateDrag;

        public PageCategoryId PageCategory;
        public StringHash32 DataId;
        public BuildingObjectType TheoryDataType;

        public UIMeterDisplay SubDisplay;
    }

    public static class InteractableIconUtility
    {
        public static int GetIndexOfInteractable(BuildingManifest manifest, InteractableIcon interactable)
        {
            // look up index according to type
            if ((interactable.TheoryDataType == BuildingObjectType.Room))
            {
                return BuildingLookup.GetRoomIndex(manifest, interactable.DataId);
            }
            if ((interactable.TheoryDataType == BuildingObjectType.Resident))
            {
                return BuildingLookup.GetResidentIndex(manifest, interactable.DataId);
            }
            if ((interactable.TheoryDataType == BuildingObjectType.Feature))
            {
                return BuildingLookup.GetFeatureIndex(manifest, interactable.DataId);
            }
            if ((interactable.TheoryDataType == BuildingObjectType.Passage))
            {
                return BuildingLookup.GetPassageIndex(manifest, interactable.DataId);
            }
            if ((interactable.TheoryDataType == BuildingObjectType.Item))
            {
                // NOTE: currently no map objects for items
                return BuildingLookup.GetItemIndex(manifest, interactable.DataId);
            }
            if ((interactable.TheoryDataType == BuildingObjectType.Clue))
            {
                // NOTE: currently no map objects for items
                return BuildingLookup.GetClueIndex(manifest, interactable.DataId);
            }
            if ((interactable.TheoryDataType == BuildingObjectType.Meter))
            {
                // Meter id to meter index
                return BuildingLookup.GetMeterIndex(manifest, interactable.DataId);
            }

            return -1;
        }

        public static void SetMainDisplayActive(InteractableIcon interactable, bool active, bool usesSecondary = true)
        {
            interactable.PrimaryImage.SetAlpha(active ? 1 : 0);
            // interactable.PrimaryImage.enabled = active;
            if (interactable.SecondaryImage != null) {
                interactable.SecondaryImage.enabled = active && usesSecondary;
            }
        }

        public static void SetSubDisplayActive(InteractableIcon interactable, bool active)
        {
            if (interactable.SubDisplay == null) { return; }

            interactable.SubDisplay.Group.alpha = active ? 1 : 0;
            interactable.SubDisplay.Group.blocksRaycasts = active;
            interactable.SubDisplay.Group.interactable = active;
        }
    }
}
