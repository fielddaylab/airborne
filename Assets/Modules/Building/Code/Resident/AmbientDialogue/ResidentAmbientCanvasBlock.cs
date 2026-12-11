using Airborne.Pollutants;
using BeauUtil;
using BeauUtil.Debugger;
using FieldDay;
using FieldDay.Components;
using FieldDay.UI;
using System;
using System.Text;
using TMPro;
using UnityEngine;

namespace Airborne.Building {
    public sealed class ResidentAmbientCanvasBlock : BatchedComponent {
        public RectTransformPinned Pin;
        public SymptomIconWidget SymptomDisplay;

        [Header("Text")]
        public RectTransform TextGroup;
        public TMP_Text TextDisplay;
        public LayoutSizeGroup TextLayout;

        [NonSerialized] public Resident CachedResident;
    }

    static public partial class ResidentDialogueUtility {
        static public void PinCanvasBlockToResident(ResidentAmbientCanvasBlock block, Resident resident) {
            Assert.NotNullOrDestroyed(block);
            Assert.NotNullOrDestroyed(resident);

            block.CachedResident = resident;
            block.Pin.Pin(DialogueUtility.GetBubbleAnchor(resident.Actor));
            block.gameObject.SetActive(true);
        }

        static public void ClearCanvasBlock(ResidentAmbientCanvasBlock block) {
            Assert.NotNullOrDestroyed(block);
            Assert.NotNull(block.CachedResident, "Block was already cleared");

            block.Pin.Unpin();
            block.CachedResident = null;
            block.gameObject.SetActive(false);
        }

        static public void PopulateCanvasBlock(ResidentAmbientCanvasBlock canvasBlock, StringBuilder text, Symptom symptom) {
            Assert.NotNullOrDestroyed(canvasBlock);
            Assert.NotNull(text);
            
            canvasBlock.TextGroup.gameObject.SetActive(text.Length > 0);
            if (text.Length > 0) {
                canvasBlock.TextDisplay.SetText(text);
                Positioning.ResizeToPreferred(canvasBlock.TextDisplay);
                canvasBlock.TextLayout.Sync();
            }

            canvasBlock.SymptomDisplay.gameObject.SetActive(symptom.Type != SymptomType.None);
            canvasBlock.SymptomDisplay.SetValue(symptom);
        }
    }
}