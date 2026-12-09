#if UNITY_2021_2_OR_NEWER && !BEAUUTIL_DISABLE_FUNCTION_POINTERS
#define SUPPORTS_FUNCTION_POINTERS
#endif // UNITY_2021_2_OR_NEWER

using BeauUtil;
using BeauUtil.Debugger;
using BeauUtil.UI;
using BeauUtil.Variants;
using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FieldDay.UI.Widgets {
    public sealed class GuiButton : GuiWidget, IGuiDataWidget {
        public enum ButtonBehavior {
            Button,
            Toggle
        }

        public struct ToggleEvent {
            public GuiButton Button;
            public bool State;
            public GuiWidgetUpdateFlags UpdateFlags;

            static unsafe ToggleEvent() {
#if SUPPORTS_FUNCTION_POINTERS
                CastableArgument.RegisterConverter<ToggleEvent, bool>(&CastToBool);
                CastableArgument.RegisterConverter<ToggleEvent, GuiButton>(&CastToGuiButton);
#else
                CastableArgument.RegisterConverter<ToggleEvent, bool>(CastToBool);
                CastableArgument.RegisterConverter<ToggleEvent, GuiButton>(CastToGuiButton);
#endif // SUPPORTS_FUNCTION_POINTERS
            }

            static private bool CastToBool(ToggleEvent inEventData) {
                return inEventData.State;
            }

            static private GuiButton CastToGuiButton(ToggleEvent inEventData) {
                return inEventData.Button;
            }
        }

        public abstract class Style : MonoBehaviour, IGuiWidgetStyle, IGuiWidgetInteractiveStyle {
            public GuiButton Widget { get; private set; }

            public virtual void Bind(GuiWidget source) {
                Widget = (GuiButton) source;
            }

            public abstract void OnClick(GuiButton button);
            public abstract void UpdateInteractionState(GuiWidgetInteractableState state, GuiWidget source, GuiWidgetUpdateFlags flags);
            public virtual void UpdateState(GuiWidgetStateFlags state, GuiWidgetStateFlags changed, GuiWidget source, GuiWidgetUpdateFlags flags) { }
        }

        [SerializeField] private Style m_Style;
        [SerializeField] private ButtonBehavior m_Behavior;
        [SerializeField, ShowIfField("m_Behavior")] private bool m_DefaultToggleValue;

        [NonSerialized] private GuiWidgetInteractableState m_InteractableState;
        [NonSerialized] private bool m_WasClicked = false;
        [NonSerialized] private Variant m_DataVariant;

        private CastableEvent<ToggleEvent> m_OnToggleChanged;

        public PointerListener.PointerEvent OnClick {
            get { return CursorHint.onClick; }
        }

        public PointerListener.PointerEvent OnPress {
            get { return CursorHint.onPointerDown; }
        }

        public PointerListener.PointerEvent OnRelease {
            get { return CursorHint.onPointerUp; }
        }

        public bool ConsumeClick() {
            bool former = m_WasClicked;
            m_WasClicked = false;
            return former;
        }

        public bool IsPressed() {
            return CursorHint.IsPointerDown();
        }

        protected override void Awake() {
            base.Awake();

            if (m_Style) {
                AssignBaseStyle(m_Style);

                CursorHint.onPointerDown.Register(HandleCursorEvent);
                CursorHint.onPointerUp.Register(HandleCursorEvent);
                CursorHint.onPointerEnter.Register(HandleCursorEvent);
                CursorHint.onPointerExit.Register(HandleCursorEvent);
            }
            
            CursorHint.onClick.Register(HandleCursorClick);

            TryUpdateInteractableState(this, ref m_InteractableState, m_Style, GuiWidgetUpdateFlags.Initialization);

            if (m_DefaultToggleValue) {
                SetToggleState(true, GuiWidgetUpdateFlags.SkipCallbacks | GuiWidgetUpdateFlags.Initialization);
            }
        }

        protected override void OnDisable() {
            m_WasClicked = false;
            base.OnDisable();
        }

        protected override void UpdateState(GuiWidgetStateFlags state, GuiWidgetStateFlags change, GuiWidgetUpdateFlags flags = GuiWidgetUpdateFlags.Default) {
            CursorHint.enabled = (state & GuiWidgetStateFlags.PauseInteractions) == 0;
            if (CanvasGraphic) {
                CanvasGraphic.raycastTarget = (state & GuiWidgetStateFlags.PauseInteractions) == 0;
            }

            TryUpdateInteractableState(this, ref m_InteractableState, m_Style);
        }

        #region Toggle

        /// <summary>
        /// Returns the current toggle state.
        /// </summary>
        public bool GetToggleState() {
            return (State & GuiWidgetStateFlags.IsToggleOn) != 0;
        }

        /// <summary>
        /// Sets the current toggle state.
        /// Will invoke OnToggleChanged if GuiWidgetUpdateFlags.SkipCallbacks is not passed in.
        /// </summary>
        public bool SetToggleState(bool toggleState, GuiWidgetUpdateFlags flags = GuiWidgetUpdateFlags.Default) {
            if (TryUpdateState(this, Bits.Set(State, GuiWidgetStateFlags.IsToggleOn, toggleState), flags)) {
                if ((flags & GuiWidgetUpdateFlags.SkipCallbacks) == 0 && m_OnToggleChanged != null) {
                    m_OnToggleChanged.Invoke(new ToggleEvent() {
                        Button = this,
                        State = toggleState,
                        UpdateFlags = flags
                    });
                }
                return true;
            }
            return false;
        }

        /// <summary>
        /// Does this GuiButton have toggle callbacks?
        /// </summary>
        public bool HasToggleCallbacks() {
            return m_OnToggleChanged != null && m_OnToggleChanged.Count > 0;
        }

        /// <summary>
        /// Toggle change event callback.
        /// </summary>
        public CastableEvent<ToggleEvent> OnToggleChanged {
            get {
                if (m_OnToggleChanged == null) {
                    m_OnToggleChanged = new CastableEvent<ToggleEvent>();
                }
                return m_OnToggleChanged;
            }
        }

        #endregion // Toggle

        #region IGuiDataWidget

        public Variant GetVariantValue() {
            return m_DataVariant;
        }

        public void SetVariantValue(Variant variant, GuiWidgetUpdateFlags flags = GuiWidgetUpdateFlags.Default) {
            m_DataVariant = variant;
        }

        public void ResetValue(GuiWidgetUpdateFlags flags = GuiWidgetUpdateFlags.Default) {
            m_DataVariant = default;
        }

        #endregion // IGuiDataWidget

        static private readonly Action<PointerListener.EventData> HandleCursorClick = (data) => {
            GuiButton button = Resolve(data);
            button.m_WasClicked = true;
            if (button.m_Style) {
                button.m_Style.OnClick(button);
            }
            if (button.m_Behavior == ButtonBehavior.Toggle) {
                button.SetToggleState(!button.GetToggleState());
            }
        };

        static private readonly Action<PointerListener.EventData> HandleCursorEvent = (data) => {
            GuiButton button = Resolve(data);
            TryUpdateInteractableState(button, ref button.m_InteractableState, button.m_Style);
        };

        /// <summary>
        /// Retrieves the GuiButton referenced by the given event data.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static public GuiButton Resolve(PointerListener.EventData data) {
            Assert.True(data.Source is CursorHint, "Pointer data did not originate from a CursorHint");
            CursorHint cursor = Unsafe.FastCast<CursorHint>(data.Source);

            Assert.True(cursor.Owner is GuiButton, "Cursor hint is not owned by a GuiButton");
            GuiButton button = Unsafe.FastCast<GuiButton>(cursor.Owner);

            return button;
        }

        /// <summary>
        /// Retrieves the value assigned to the GuiButton referenced by the given event data.
        /// </summary>
        static public Variant GetData(PointerListener.EventData data) {
            GuiButton button = Resolve(data);
            return button.GetVariantValue();
        }
    }
}