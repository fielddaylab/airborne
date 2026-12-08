using BeauUtil;
using BeauUtil.UI;
using FieldDay.Components;
using ScriptableBake;
using UnityEngine;
using TMPro;

namespace Airborne {
    public class TimelineChunk : BatchedComponent {
        
        public TextMeshProUGUI Text;
        public RectGraphic Outline;
        
        public Color32 DefaultOutlineColor;
        public Color32 HighlightOutlineColor;
        
        
        public void EnableHourHighlight() {
            if (Text) {
                Text.fontStyle |= FontStyles.Bold;
            }
            if (Outline) {
                Outline.color = HighlightOutlineColor;
            }
        }
        
        public void DisableHourHighlight() {
            if (Text) {
                Text.fontStyle &= ~FontStyles.Bold;
            }
            
            if (Outline) {
                Outline.color = DefaultOutlineColor;
            }
        }
    }
}
