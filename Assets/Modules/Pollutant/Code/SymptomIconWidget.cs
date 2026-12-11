using BeauUtil.Debugger;
using BeauUtil.Variants;
using FieldDay;
using FieldDay.Scenes;
using FieldDay.UI.Widgets;
using System;
using UnityEngine.UI;

namespace Airborne.Pollutants {
    public sealed class SymptomIconWidget : GuiDataIconWidget<Symptom> {
        #region Variant

        protected override Symptom FromVariant(Variant data) {
            return Symptom.ParseFromVariant(data);
        }

        protected override Variant ToVariant(Symptom data) {
            return Symptom.AsVariant(data);
        }

        #endregion // Variant

        public void ClearIconStatus(GuiWidgetUpdateFlags updateFlags = GuiWidgetUpdateFlags.Default) {
            SetIconStatus(SymptomIconStatusType.None, updateFlags);
        }

        public void SetIconStatus(SymptomIconStatusType status, GuiWidgetUpdateFlags updateFlags = GuiWidgetUpdateFlags.Default) {
            GuiWidgetStateFlags stateFlags = State;

            stateFlags &= ~GuiWidgetStateFlags.Mask_ValueStatus;
            stateFlags |= GetStateFlagForStatus(status);

            TryUpdateState(this, stateFlags, updateFlags);
        }

        static public SymptomIconStatusType GetStatusFromState(GuiWidgetStateFlags stateFlags) {
            if ((stateFlags & GuiWidgetStateFlags.IsConfirmedValue) != 0) {
                return SymptomIconStatusType.Confirmed;
            }
            if ((stateFlags & GuiWidgetStateFlags.IsUnknownValue) != 0) {
                return SymptomIconStatusType.Unknown;
            }
            if ((stateFlags & GuiWidgetStateFlags.IsInvalidValue) != 0) {
                return SymptomIconStatusType.Invalid;
            }
            return SymptomIconStatusType.None;
        }

        static public GuiWidgetStateFlags GetStateFlagForStatus(SymptomIconStatusType statusType) {
            switch(statusType) {
                case SymptomIconStatusType.Invalid:
                    return GuiWidgetStateFlags.IsInvalidValue;
                case SymptomIconStatusType.Unknown:
                    return GuiWidgetStateFlags.IsUnknownValue;
                case SymptomIconStatusType.Confirmed:
                    return GuiWidgetStateFlags.IsConfirmedValue;
                default:
                    return 0;
            }
        }
    }

    public enum SymptomIconStatusType : byte {
        None,
        Invalid,
        Unknown,
        Confirmed
    }
}