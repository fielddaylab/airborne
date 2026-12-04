using BeauUtil;
using FieldDay;
using FieldDay.Components;
using FieldDay.Scenes;
using ScriptableBake;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Airborne.Building {
    public sealed class FeatureInstance : BatchedComponent, IScenePreload, IBaked {
        [HideInInspector] public StringHash32 Id;
        [HideInInspector] public int Index;

        public IEnumerator<WorkSlicer.Result?> Preload() {
            var renderElement = GetComponent<RoomRenderElement>();
            if (renderElement) {
                renderElement.OnStateChange.Register(OnStateChange);
            }
            return null;
        }

#if UNITY_EDITOR

        int IBaked.Order { get { return -1001; } }

        bool IBaked.Bake(BakeFlags flags, BakeContext context) {
            Id = name;
            return true;
        }

#endif // UNITY_EDITOR

        void OnStateChange(RenderElementState state) {
            if (state == RenderElementState.Disabled) {
                gameObject.SetActive(false);
            }
            else {
                gameObject.SetActive(true);
            }
        }
    }

    [Flags]
    public enum FeatureFlags : uint {
        IsSource = 0x01
    }
}