using Airborne.Schedule;
using FieldDay;
using FieldDay.Systems;

namespace Airborne.Building {
    public sealed class ResidentAmbientCanvasSystem : SystemComponent {
        public override unsafe void RegisterSystems(ref SystemRegistrationTable ecs) {
            ecs.Register(&Execute,
                new SysUpdate(GameLoopPhase.LateUpdate, 10000),
                new SysPermissions()
                    .ReadShared<TimeState>());
        }

        static private void Execute(float dt) {
            Find.State(out TimeState timeState);

            var ambientCanvas = Find.GuiModule<ResidentAmbientCanvas>();
            bool shouldBeVisible = (timeState.PauseFlags & (TimePauseFlags.Cutscene | TimePauseFlags.HeaderDialogue | TimePauseFlags.WorldDialogue)) == 0;

            if (ambientCanvas.ShouldBeVisible != shouldBeVisible) {
                ambientCanvas.ShouldBeVisible = shouldBeVisible;
                ambientCanvas.FadeCanvas.alpha = shouldBeVisible ? 1 : 0;
            }
        }
    }
}