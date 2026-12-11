using BeauUtil;
using BeauUtil.Debugger;
using BeauUtil.Variants;
using FieldDay;
using FieldDay.Scenes;
using FieldDay.UI.Widgets;
using System;
using UnityEngine.UI;

namespace Airborne.Pollutants {
    public sealed class SymptomIconWidgetStyle : SymptomIconWidget.Style {
        [Required] public Image BG;
        [Required] public Image Icon;
        public Image StateIcon;

        public bool ShowEmptySlot;

        private void Awake() {
            if (StateIcon) {
                StateIcon.enabled = false;
            }
        }

        public override void Populate(in Symptom data, GuiWidget source, GuiWidgetUpdateFlags flags) {
            Find.GlobalAsset(out SymptomVisualsConfig symptomVisuals);
            
            if (data.Type == SymptomType.None) {
                Icon.enabled = false;
                if (ShowEmptySlot) {
                    BG.sprite = symptomVisuals.SlotBackground;
                    BG.enabled = true;
                } else {
                    BG.enabled = false;
                }
                return;
            }

            BG.sprite = data.Severity == SymptomSeverity.Major ? symptomVisuals.MajorBackground : symptomVisuals.MinorBackground;
            BG.enabled = true;

            SymptomVisualMetadata symptomMetadata = symptomVisuals.GetEntry(data.Type);
            Icon.sprite = symptomMetadata.Icon;
            Icon.enabled = true;

            // TODO: update tooltips?
        }

        public override void UpdateState(GuiWidgetStateFlags state, GuiWidgetStateFlags changed, GuiWidget source, GuiWidgetUpdateFlags flags) {
            if ((changed & GuiWidgetStateFlags.Mask_ValueStatus) == 0) {
                return;
            }

            if (!StateIcon) {
                return;
            }

            SymptomIconStatusType statusIcon = SymptomIconWidget.GetStatusFromState(state);
            if (statusIcon == SymptomIconStatusType.None) {
                StateIcon.enabled = false;
            } else {
                Find.GlobalAsset(out SymptomVisualsConfig symptomVisuals);

                switch (statusIcon) {
                    case SymptomIconStatusType.Confirmed:
                        StateIcon.sprite = symptomVisuals.ConfirmedMark;
                        break;
                    case SymptomIconStatusType.Invalid:
                        StateIcon.sprite = symptomVisuals.InvalidMark;
                        break;
                    case SymptomIconStatusType.Unknown:
                        StateIcon.sprite = symptomVisuals.UnknownMark;
                        break;
                }
                StateIcon.enabled = true;
            }
        }
    }
}