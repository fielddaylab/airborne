using Airborne.Building;
using BeauUtil;
using UnityEngine;
using UnityEngine.UI;

namespace Airborne
{
    public enum PassageType
    {
        Window,
        Door,
        StairsUp,
        StairsDown,
        Vent
    }

    public class MapPassage : MonoBehaviour
    {
        public int PassageIndex;
        public Image BG;
        public Image Icon;
        public PassageType PassageType;
        public InteractableIcon Interactable;
        public bool IsSrc; // versus IsTarget
    }

    public static class MapPassageUtility
    {
        public static string SRC_POSTFIX = "-SRC";
        public static string TARGET_POSTFIX = "-TRGT";

        public static void SplitPassageIntoUniqueIds(BuildingManifest buildingManifest, int passageIndex, out StringHash32 srcId, out StringHash32 targetId)
        {
            StringHash32 passageId = BuildingLookup.GetPassageId(buildingManifest, passageIndex);
            srcId = passageId.Concat(SRC_POSTFIX);
            targetId = passageId.Concat(TARGET_POSTFIX);
        }
    }
}
