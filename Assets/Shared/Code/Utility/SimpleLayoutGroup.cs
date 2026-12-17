
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Airborne
{
    public class SimpleLayoutGroup : MonoBehaviour
    {
        public enum LayoutDirection
        {
            Horizontal,
            Vertical
        }

        public LayoutDirection Direction = LayoutDirection.Horizontal;
        public float Spacing = 10f;

        public RectTransform Root;

        [NonSerialized] public List<RectTransform> ActiveChildren = new List<RectTransform>();

        [ContextMenu("Rebuild Layout")]
        public void RebuildLayout()
        {
            ActiveChildren.Clear();

            foreach (RectTransform child in Root)
            {
                if (child.gameObject.activeInHierarchy)
                {
                    ActiveChildren.Add(child);
                }
            }

            int count = ActiveChildren.Count;

            bool horizontal = Direction == LayoutDirection.Horizontal;

            float totalSize = 0f;

            foreach (RectTransform child in ActiveChildren)
            {
                totalSize += horizontal
                    ? child.rect.width
                    : child.rect.height;
            }

            totalSize += Spacing * (count - 1);

            float currentPosition = -totalSize / 2f;

            foreach (RectTransform child in ActiveChildren)
            {
                float childSize = horizontal
                    ? child.rect.width
                    : child.rect.height;

                currentPosition += childSize / 2f;

                Vector2 position = child.anchoredPosition;

                if (horizontal)
                    position.x = currentPosition;
                else
                    position.y = -currentPosition;

                child.anchoredPosition = position;

                currentPosition += childSize / 2f + Spacing;
            }
        }
    }
}