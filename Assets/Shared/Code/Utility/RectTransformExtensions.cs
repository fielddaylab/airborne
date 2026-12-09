using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Airborne
{
    public static class RectTransformExtensions
    {
        public static void SetPivotWithoutMoving(this RectTransform rectTransform, Vector2 newPivot)
        {
            Vector2 size = rectTransform.rect.size;
            Vector2 deltaPivot = rectTransform.pivot - newPivot;
            Vector3 deltaPosition = new Vector3(
                deltaPivot.x * size.x * rectTransform.localScale.x,
                deltaPivot.y * size.y * rectTransform.localScale.y
            );

            rectTransform.pivot = newPivot;
            rectTransform.localPosition -= deltaPosition;
        }

        public static void AlignToRightMiddle(this RectTransform rectTransform, float xOffset = 0)
        {
            // 1. Set anchors to Right-Middle (1, 0.5)
            rectTransform.anchorMin = new Vector2(1f, 0.5f);
            rectTransform.anchorMax = new Vector2(1f, 0.5f);

            // 2. Set pivot to Right-Middle (1, 0.5)
            rectTransform.pivot = new Vector2(1f, 0.5f);

            // 3. Reset anchoredPosition so the right edge sits flush with the parent's right edge
            rectTransform.anchoredPosition = new Vector2(xOffset, 0);
        }

        public static void AlignToLeftMiddle(this RectTransform rectTransform, float xOffset = 0)
        {
            // 1. Set anchors to Left-Middle (0, 0.5)
            rectTransform.anchorMin = new Vector2(0f, 0.5f);
            rectTransform.anchorMax = new Vector2(0f, 0.5f);

            // 2. Set pivot to Left-Middle (0, 0.5)
            rectTransform.pivot = new Vector2(0f, 0.5f);

            // 3. Reset anchoredPosition so the left edge sits flush with the parent's left edge
            rectTransform.anchoredPosition = new Vector2(xOffset, 0);
        }
    }
}
