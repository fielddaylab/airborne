using BeauUtil;
using BeauUtil.UI;
using FieldDay.Components;
using ScriptableBake;
using UnityEngine;
using TMPro;

namespace Airborne {
    public class TimelineChunk : BatchedComponent, IBaked {
        [HideInInspector] public StringHash32 Id;
        [HideInInspector] public int Index;
        
        public TextMeshProUGUI Text;
        public RectGraphic Outline;
        
        public Color32 DefaultOutlineColor;
        public Color32 HighlightOutlineColor;
        
#if UNITY_EDITOR

        int IBaked.Order { get { return -1001; } }

        bool IBaked.Bake(BakeFlags flags, BakeContext context) {
            Id = name;
            return true;
        }

#endif // UNITY_EDITOR
        
        
        public void EnableBlockHighlight() {
            if (Text) {
                Text.fontStyle |= FontStyles.Bold;
            }
            if (Outline) {
                Outline.color = HighlightOutlineColor;
            }
        }
        
        public void DisableBlockHighlight() {
            if (Text) {
                Text.fontStyle &= ~FontStyles.Bold;
            }
            
            if (Outline) {
                Outline.color = DefaultOutlineColor;
            }
        }
    }
}
