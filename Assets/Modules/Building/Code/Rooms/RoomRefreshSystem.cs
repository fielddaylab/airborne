using Airborne.Pollutants;
using BeauUtil;
using BeauUtil.Debugger;
using FieldDay;
using FieldDay.Collections;
using FieldDay.Scenes;
using FieldDay.Systems;
using FieldDay.UI;
using System;
using System.Collections.Generic;

namespace Airborne.Building {
    public sealed class RoomRefreshSystem : SystemComponent {
        public override unsafe void RegisterSystems(ref SystemRegistrationTable ecs) {
            ecs.Register(&Update,
                new SysUpdate(FieldDay.GameLoopPhase.LateUpdate, -799),
                new SysPermissions()
                    .ReadWriteShared<RoomFocusState>()
                    .ReadShared<BuildingState>()
                    .ReadShared<BuildingManifest>()
                    .Read<Resident>());
        }

        static private void Update(float dt) {
            Find.State(out RoomFocusState roomState, out BuildingState buildingState, out BuildingManifest manifest);
            var ambientCanvas = Find.Panel<ResidentAmbientCanvas>();

            if (FlagSet.Consume(ref roomState.DirtyFlags, RoomDirtyFlags.ResidentAmbient)) {
                ResidentDialogueUtility.ClearAllCanvasBlocks(ambientCanvas);
                ResidentDialogueUtility.AllocateCanvasBlocksForRoom(ambientCanvas, buildingState, manifest, roomState.ActiveRoomIndex);
            }
        }
    }
}