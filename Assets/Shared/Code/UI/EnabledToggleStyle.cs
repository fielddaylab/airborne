using Airborne.Features;
using BeauUtil;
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
        public Graphic Slider;

        #region GuiButton.Style

        public override void OnClick(GuiButton button)
        {
        }

        public override void UpdateInteractionState(GuiWidgetInteractableState state, GuiWidget source, GuiWidgetUpdateFlags flags)
        {

        }

        #endregion // GuiButton.Style

        public void InitVisuals(GuiButton button, ref Color onColor, ref Color offColor)
        {
            ReflectToggleState(button, ref onColor, ref offColor);
        }

        public void ReflectToggleState(GuiButton button, ref Color onColor, ref Color offColor)
        {
            if (button.GetToggleState())
            {
                // set to ON
                BG.color = onColor;
                Slider.rectTransform.AlignToRightMiddle(-5);
            }
            else
            {
                // set to OFF
                BG.color = offColor;
                Slider.rectTransform.AlignToLeftMiddle(5);
            }
        }
    }
}
