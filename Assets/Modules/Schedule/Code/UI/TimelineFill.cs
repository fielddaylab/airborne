using System.Collections;
using System.Collections.Generic;
using FieldDay;
using FieldDay.Components;
using UnityEngine;

namespace Airborne {
    public class TimelineFill : BatchedComponent {
        public RectTransform MaxWidthRect;
        public RectTransform FillRect;
        public RectTransform LineRect;
        
        // currently setup to be percentage-based 0.0 - 1.0
        public void SetFill(float percent) {
            percent = Mathf.Clamp(percent, 0F, 1F);
            
            if (FillRect) {
                //todo: Positioning.SetAnchorX();
                var newFill = percent * MaxWidthRect.rect.width;
                FillRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, newFill);
                FillRect.anchoredPosition = new Vector2(newFill / 2F + 1F, FillRect.anchoredPosition.y);
                // the +1 here is for a slight offset to better hide under the outlines (can be changed with final art)
            }
            if (LineRect) {
                LineRect.anchoredPosition = 
                    new Vector2(percent * MaxWidthRect.rect.width, LineRect.anchoredPosition.y);
            }
        }
    }
}
