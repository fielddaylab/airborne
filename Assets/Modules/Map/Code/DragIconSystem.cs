using Airborne.Building;
using Airborne.Inventory;
using Airborne.Scenario;
using Airborne.Schedule;
using Airborne.Theory;
using BeauUtil;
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
                    .ReadShared<Notebook>()
                    .ReadShared<BuildingManifest>()
                    .ReadShared<ActorScheduler>()
                    .ReadShared<TimeState>()
                    .ReadShared<BuildingState>()
                    .ReadShared<InventoryState>()
                    .ReadShared<ScrubbableTimeState>()
                    .ReadShared<MapVisualsLookup>()
                    .ReadShared<MapVisualsState>()
                    .ReadWriteShared<TheoryState>()
                    .ReadWriteShared<BuildingScenario>()
                    .ReadWriteShared<TimeScheduler>()
                    .ReadShared<FilesUi>()
            );
        }

        static private void ProcessWork(float deltaTime)
        {
            Find.State(out DragIconState dragState);
            Find.State(out Notebook notebookState);
            Find.State(out BuildingManifest buildingManifest);
            Find.State(out ActorScheduler actorScheduler);
            Find.State(out TimeState timeState);
            Find.State(out BuildingState buildingState);
            Find.State(out InventoryState inventory);
            Find.State(out ScrubbableTimeState scrubTimeState);
            Find.State(out MapVisualsLookup visualsLookup);
            Find.State(out MapVisualsState visualsState);
            Find.State(out TheoryState theoryState);
            Find.State(out BuildingScenario scenario);
            Find.State(out TimeScheduler timeRange);
            Find.State(out FilesUi filesCanvas);

            int currHour = scrubTimeState.Scrubbing ? scrubTimeState.CurrentHourIndex : timeState.CurrentHourIndex;

            if (notebookState.CurrCategoryId == PageCategoryId.Theory)
            {
                ProcessTheoryMode(dragState, theoryState, buildingManifest, inventory, scenario, timeRange, currHour);
            }
            else
            {
                ProcessDefaultMode(notebookState, dragState, buildingManifest, actorScheduler, timeState, buildingState, inventory, scrubTimeState, visualsLookup, visualsState, filesCanvas);
            }
        }

        static private void ProcessDefaultMode(Notebook notebookState,
                                               DragIconState dragState,
                                               BuildingManifest buildingManifest,
                                               ActorScheduler actorScheduler,
                                               TimeState timeState,
                                               BuildingState buildingState,
                                               InventoryState inventory,
                                               ScrubbableTimeState scrubTimeState,
                                               MapVisualsLookup visualsLookup,
                                               MapVisualsState visualsState,
                                               FilesUi filesCanvas)
        {
            // click opens relevant page with vertical timeline
            // on click button
            if (Game.Input.IsMousePressed(MouseButton.Left))
            {
                // check if interactable icon which can be dragged
                InteractableIcon hitIcon = null;
                var pointer = new PointerEventData(EventSystem.current);
                pointer.position = Input.mousePosition;
                EventSystem.current.RaycastAll(pointer, dragState.RaycastResults);

                for (int i = 0; i < dragState.RaycastResults.Count; i++)
                {
                    var hitObject = dragState.RaycastResults[i].gameObject;
                    if (((1 << hitObject.gameObject.layer) & dragState.InteractionMask) != 0)
                    {
                        // block anything below the unkown overlay
                        var hitOverlay = dragState.RaycastResults[i].gameObject.GetComponent<MapUnknownOverlay>();
                        if (hitOverlay != null)
                        {
                            // blocked by overlay
                            break;
                        }

                        hitIcon = dragState.RaycastResults[i].gameObject.GetComponentInParent<InteractableIcon>();
                        if (hitIcon == null) { continue; }

                        // found interactable (does not require draggable)
                        break;
                    }
                }

                if (hitIcon != null)
                {
                    // get info from clicked icon
                    PageCategoryId id = hitIcon.PageCategory;
                    StringHash32 specifier = hitIcon.DataId;

                    NotebookUtility.OpenPage(notebookState, buildingManifest, actorScheduler, timeState, buildingState, inventory, scrubTimeState, visualsLookup, visualsState, filesCanvas, id, specifier);
                }
            }
        }

        static private void ProcessTheoryMode(DragIconState dragState,
                                              TheoryState theoryState,
                                              BuildingManifest manifest,
                                              InventoryState inventory,
                                              BuildingScenario scenario,
                                              TimeScheduler timeRange,
                                              int currHour)
        {
            // on click button
            if (Game.Input.IsMousePressed(MouseButton.Left))
            {
                // check if interactable icon which can be dragged
                InteractableIcon hitIcon = null;
                var pointer = new PointerEventData(EventSystem.current);
                pointer.position = Input.mousePosition;
                EventSystem.current.RaycastAll(pointer, dragState.RaycastResults);

                for (int i = 0; i < dragState.RaycastResults.Count; i++)
                {
                    var hitObject = dragState.RaycastResults[i].gameObject;
                    if (((1 << hitObject.gameObject.layer) & dragState.InteractionMask) != 0)
                    {
                        // block anything below the unkown overlay
                        var hitOverlay = dragState.RaycastResults[i].gameObject.GetComponent<MapUnknownOverlay>();
                        if (hitOverlay != null)
                        {
                            // blocked by overlay
                            break;   
                        }

                        hitIcon = dragState.RaycastResults[i].gameObject.GetComponentInParent<InteractableIcon>();
                        if (hitIcon == null) { continue; }

                        if (hitIcon.CanInitiateDrag)
                        {
                            // found interactable
                            break;
                        }
                        else
                        {
                            hitIcon = null;
                        }
                    }
                }

                if (hitIcon != null)
                {
                    // release current drag
                    DragUtility.ReleaseDrag(dragState);

                    // generate a pooled icon
                    DragUtility.GeneratePooledIcon(dragState, out var newIcon);
                    DragUtility.ReplicateIconData(hitIcon, newIcon);

                    // start a new drag
                    DragUtility.RegisterDrag(dragState, newIcon);
                }
            }

            // if dragging, move the current icon to mouse position
            if (dragState.CurrentDrag != null)
            {
                bool cursorOnCanvas = Game.Input.IsPointerOverCanvas();
                bool cursorValid = CursorUtility.IsCursorWithinVirtualViewport() && !cursorOnCanvas;

                // 4. Convert screen point to local point inside the parent RectTransform
                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    dragState.ContainerRect,
                    Input.mousePosition,
                    Game.Gui.PrimaryCamera,
                    out Vector2 localPoint))
                {
                    dragState.CurrentDrag.Rect.anchoredPosition = localPoint;
                }
            }

            // on release
            if (Game.Input.IsMouseUp(MouseButton.Left) && dragState.CurrentDrag != null)
            {
                // check for a slot under the dragged object bounds
                var pointer = new PointerEventData(EventSystem.current);
                bool foundSlot = false;

                // cast to center first
                DragReceiver closestReceiver = null;
                pointer.position = Input.mousePosition;
                EventSystem.current.RaycastAll(pointer, dragState.RaycastResults);
                for (int i = 0; i < dragState.RaycastResults.Count; i++)
                {
                    var hitObject = dragState.RaycastResults[i].gameObject;
                    if (((1 << hitObject.gameObject.layer) & dragState.InteractionMask) != 0)
                    {
                        var hitReceiver = dragState.RaycastResults[i].gameObject.GetComponent<DragReceiver>();
                        if (hitReceiver == null) { continue; }

                        // found slot
                        foundSlot = true;
                        closestReceiver = hitReceiver;
                        break;
                    }
                }

                // cast to corners if not found yet and pick closest
                float closestDist = Mathf.Infinity;
                if (!foundSlot)
                {
                    Vector3[] corners = new Vector3[4];
                    dragState.CurrentDrag.Rect.GetWorldCorners(corners);
                    for (int c = 0; c < corners.Length; c++)
                    {
                        pointer.position = Input.mousePosition + corners[c];
                        EventSystem.current.RaycastAll(pointer, dragState.RaycastResults);

                        for (int i = 0; i < dragState.RaycastResults.Count; i++)
                        {
                            var hitObject = dragState.RaycastResults[i].gameObject;
                            if (((1 << hitObject.gameObject.layer) & dragState.InteractionMask) != 0)
                            {
                                var hitReceiver = dragState.RaycastResults[i].gameObject.GetComponent<DragReceiver>();
                                if (hitReceiver == null) { continue; }

                                float distFromCenter = Vector2.Distance(hitReceiver.Rect.position, Input.mousePosition);
                                if (distFromCenter < closestDist)
                                {
                                    // found slot
                                    foundSlot = true;
                                    closestReceiver = hitReceiver;
                                    closestDist = distFromCenter;
                                    break;
                                }
                            }
                        }
                    }
                }

                // if hit
                if (closestReceiver != null)
                {
                    // request insert into slot
                    DragUtility.RequestInsertIntoReceiver(theoryState, manifest, inventory, scenario, timeRange, closestReceiver, dragState.CurrentDrag, currHour);
                }

                // regardless of hit, release
                DragUtility.ReleaseDrag(dragState);
            }
        }
    }
}
