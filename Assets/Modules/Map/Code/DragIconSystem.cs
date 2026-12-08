using FieldDay;
using FieldDay.HID;
using FieldDay.Systems;

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Airborne
{
    public class DragIconSystem : SystemComponent
    {
        public override unsafe void RegisterSystems(ref SystemRegistrationTable ecs)
        {
            ecs.Register(&ProcessWork,
                new SysUpdate(GameLoopPhase.Update, 0),
                new SysPermissions()
                    .ReadWriteShared<DragIconState>()
            );
        }

        static private void ProcessWork(float deltaTime)
        {
            Find.State(out DragIconState dragState);

            // on click button
            if (Game.Input.IsMousePressed(MouseButton.Left))
            {
                // check if interactable icon which can be dragged
                InteractableIcon hitIcon = null;
                EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current), dragState.RaycastResults);
                for (int i = 0; i < dragState.RaycastResults.Count; i++)
                {
                    hitIcon = dragState.RaycastResults[i].gameObject.GetComponent<InteractableIcon>();
                    if (hitIcon == null) { continue; }

                    if ((((1 << hitIcon.gameObject.layer) & dragState.InteractionMask) != 0)
                        && hitIcon.CanInitiateDrag)
                    {
                        // found interactable
                        break;
                    }
                }

                if (hitIcon != null)
                {
                    // release current drag
                    DragUtility.ReleaseDrag(dragState);

                    // generate a pooled icon
                    DragUtility.GeneratePooledIcon(dragState, out var newIcon);

                    // start a new drag
                    DragUtility.RegisterDrag(dragState, newIcon);
                }
            }

            // if dragging, move the current icon to mouse position
            if (dragState.CurrentDrag != null)
            {
                bool cursorOnCanvas = Game.Input.IsPointerOverCanvas();
                bool cursorValid = CursorUtility.IsCursorWithinVirtualViewport() && !cursorOnCanvas;

                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    dragState.DragCanvas.transform as RectTransform,
                    Input.mousePosition,
                    Camera.main,
                    out Vector2 localPoint))
                {
                    dragState.CurrentDrag.Rect.anchoredPosition = localPoint;
                }
            }

            // TODO: on release, check for a slot under the dragged object bounds
            // if hit, request insert into slot
            // regardless of hit, release
        }
    }
}
