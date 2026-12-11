using System;
using BeauRoutine;
using BeauUtil;
using BeauUtil.Debugger;
using FieldDay;
using FieldDay.SharedState;
using FieldDay.Systems;
using Unity.IL2CPP.CompilerServices;
using UnityEngine;

namespace Airborne.Building {
    public sealed class CameraFocusSystem : SystemComponent {
        public override unsafe void RegisterSystems(ref SystemRegistrationTable ecs) {
            ecs.Register(&Execute,
                new SysUpdate(GameLoopPhase.LateUpdate, 2000),
                new SysPermissions()
                    .ReadWriteShared<CameraFocusState>()
            );
        }

        static private void Execute(float dt) {
            Find.State(out CameraFocusState focus);
            CameraFocusUtility.MoveTowardsTarget(focus, dt);
        }
    }
}