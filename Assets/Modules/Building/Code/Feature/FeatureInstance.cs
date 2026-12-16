using Airborne.Map;
using Airborne.Player;
using Airborne.Pollutants;
using Airborne.Schedule;
using BeauUtil;
using FieldDay;
using FieldDay.Assets;
using FieldDay.Components;
using FieldDay.Scenes;
using ScriptableBake;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Airborne.Building {
    [RequireComponent(typeof(MapElementDescriptor))]
    public sealed class FeatureInstance : BatchedComponent, IScenePreload, IBaked {
        [Serializable]
        public struct Adjustment {
            [AssetName(typeof(PollutantDefinition))] public StringHash32 Pollutant;
            [Range(-2, 2)] public int Change;
        }
        
        [HideInInspector] public StringHash32 Id;
        [HideInInspector] public int Index;
        [HideInInspector] public MapElementDescriptor MapElement;
        [HideInInspector] public RoomInstance ParentRoom;

        public FeatureFlags Flags;
        public Adjustment[] Contributions;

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
            MapElement = GetComponent<MapElementDescriptor>();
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
        IsSource = 0x01,
        IsPlayerPlaced = 0x02,
        IsMitigation = 0x04,
        AccelerateDiffusion = 0x08,
    }
}