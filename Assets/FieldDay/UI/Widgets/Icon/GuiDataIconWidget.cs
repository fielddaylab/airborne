using BeauUtil;
using BeauUtil.Variants;
using System;
using UnityEngine;

namespace FieldDay.UI.Widgets {
    [NonIndexed]
    public abstract class GuiDataIconWidget<TData> : GuiWidget, IGuiDataWidget<TData> {
        public abstract class Style : GuiWidgetDataStyle<TData> {
            public GuiDataIconWidget<TData> Widget { get; private set; }
            public override void Bind(GuiWidget source) {
                Widget = (GuiDataIconWidget<TData>)source;
            }
            public override void UpdateState(GuiWidgetStateFlags state, GuiWidgetStateFlags changed, GuiWidget source, GuiWidgetUpdateFlags flags) { }
        }

        [SerializeField, Required] private Style m_Style;

        [NonSerialized] private TData m_CurrentValue;

        protected override void Awake() {
            base.Awake();

            AssignBaseStyle(m_Style);
        }

        public TData Value {
            get { return m_CurrentValue; }
        }

        public void ResetValue(GuiWidgetUpdateFlags flags = GuiWidgetUpdateFlags.Default) {
            SetValue(default, flags);
        }

        public void SetValue(TData value, GuiWidgetUpdateFlags flags = GuiWidgetUpdateFlags.Default) {
            if ((flags & GuiWidgetUpdateFlags.Force) == 0 && CompareUtils.Equals(value, m_CurrentValue)) {
                return;
            }

            m_CurrentValue = value;
            m_Style?.Populate(value, this, flags);
        }

        #region Variants

        Variant IGuiDataWidget.GetVariantValue() {
            return ToVariant(m_CurrentValue);
        }

        void IGuiDataWidget.SetVariantValue(Variant variant, GuiWidgetUpdateFlags flags = GuiWidgetUpdateFlags.Default) {
            SetValue(FromVariant(variant), flags);
        }

        protected abstract Variant ToVariant(TData data);
        protected abstract TData FromVariant(Variant data);

        #endregion // Variants
    }
}