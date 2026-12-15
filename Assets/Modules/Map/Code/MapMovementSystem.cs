using FieldDay;
using FieldDay.Systems;
using UnityEngine;

namespace Airborne
{
    public sealed class MapMovementSystem : SystemComponent
    {
        public override unsafe void RegisterSystems(ref SystemRegistrationTable ecs)
        {
            ecs.Register(&UpdateMapMovement,
                new SysUpdate(GameLoopPhase.Update, 10),
                new SysPermissions()
                    .ReadWriteShared<MapVisualsState>()
                    .ReadShared<InputState>()
                    .ReadShared<FilesUi>()
            );
        }

        private static void UpdateMapMovement(float deltaTime)
        {
            Find.State(out MapVisualsState mapState, out InputState input, out FilesUi filesUi);

            if (!filesUi.IsOpen) { return; }

            Vector2 moveDir = input.NavAnalogNormalized;
            if (moveDir.sqrMagnitude <= 0) { return; }

            RectTransform map = mapState.MapContent;
            Vector2 position = map.anchoredPosition;
            position -= moveDir * mapState.PanSpeed * deltaTime;

            map.anchoredPosition = ClampMapPosition(position, mapState.MapViewport, map);
        }

        private static Vector2 ClampMapPosition(Vector2 position, RectTransform viewport, RectTransform content)
        {
            Vector2 viewportSize = viewport.rect.size;
            Vector2 contentSize = content.rect.size;
            float panRange = 0.2f;

            float minX = Mathf.Min(0, (viewportSize.x - contentSize.x) * panRange);
            float maxX = Mathf.Max(0, (contentSize.x - viewportSize.x) * panRange);

            float minY = Mathf.Min(0, (viewportSize.y - contentSize.y) * panRange);
            float maxY = Mathf.Max(0, (contentSize.y - viewportSize.y) * panRange);

            position.x = Mathf.Clamp(position.x, minX, maxX);
            position.y = Mathf.Clamp(position.y, minY, maxY);

            return position;
        }
    }
}