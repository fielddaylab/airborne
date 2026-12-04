using FieldDay;
using FieldDay.UI.Widgets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

namespace Airborne
{
    public class EnabledToggleStyle : GuiButton.Style
    {
        public Graphic BG;
        public Color OnColor, OffColor;
        public Graphic Slider;

        #region GuiButton.Style

        public override void OnClick(GuiButton button)
        {
            ReflectToggleState(button);
        }

        public override void UpdateInteractionState(GuiWidgetInteractableState state, GuiWidget source, GuiWidgetUpdateFlags flags)
        {

        }

        #endregion // GuiButton.Style

        public void SetColors(Color onColor, Color offColor)
        {
            OnColor = onColor;
            OffColor = offColor;
        }

        public void ReflectToggleState(GuiButton button)
        {
            if (button.GetToggleState())
            {
                // set to ON
                BG.color = OnColor;
                Slider.rectTransform.AlignToRightMiddle(-5);
            }
            else
            {
                // set to OFF
                BG.color = OffColor;
                Slider.rectTransform.AlignToLeftMiddle(5);
            }
        }
    }
}
