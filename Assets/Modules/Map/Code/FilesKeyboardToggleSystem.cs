using FieldDay;
using FieldDay.Systems;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Airborne
{
    public class FilesKeyboardToggleSystem : SystemComponent
    {
        public override unsafe void RegisterSystems(ref SystemRegistrationTable ecs)
        {
            ecs.Register(&ProcessWork,
                new SysUpdate(GameLoopPhase.Update, 50),
                new SysPermissions()
                    .ReadWriteShared<FilesUi>()
            );
        }

        static private void ProcessWork(float deltaTime)
        {
            Find.State(out FilesUi filesState);

            if (Game.Input.IsKeyPressed(KeyCode.Tab))
            {
                filesState.IsOpen = !filesState.IsOpen;
                CaseFilesUtility.SyncVisuals(filesState);
            }
        }
    }
}
