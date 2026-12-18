using Airborne.Inventory;
using Airborne.Map;
using Airborne.Player;
using Airborne.Schedule;
using BeauUtil;
using BeauUtil.Debugger;
using FieldDay;
using FieldDay.Components;
using FieldDay.Scenes;
using FieldDay.Scripting;
using ScriptableBake;
using System.Collections.Generic;
using UnityEngine;

namespace Airborne.Building {
    [RequireComponent(typeof(MapElementDescriptor))]
    public sealed class Resident : ScriptActorComponent, IBaked, IScenePreload {
        [HideInInspector] public StringHash32 Id;
        [HideInInspector] public int Index;
        [HideInInspector] public MapElementDescriptor MapElement;

        IEnumerator<WorkSlicer.Result?> IScenePreload.Preload() {
            if (TryGetComponent(out Interactable interactable)) {
                interactable.ContextComponent = this;
                interactable.ActionQuery = QueryInteractions;
                interactable.PostInteract = PostInteract;
            }
            return null;
        }

        #region Interactable

        static private void QueryInteractions(Interactable interactable, TimeLoopType loopType) {
            Resident resident = (Resident)interactable.ContextComponent;
            if (loopType == TimeLoopType.Investigation) {
                InteractionQuery.SetPrimaryAction(InteractVerb.Observe);
                InteractionQuery.SetSecondaryAction(InteractVerb.None);
            } else {
                InteractionQuery.SetPrimaryAction(InteractVerb.Talk);
            }
        }

        static private void PostInteract(Interactable interactable, InteractVerb verb, StringHash32 context) {
            Resident resident = (Resident)interactable.ContextComponent;

            switch (verb) {
                case InteractVerb.Observe: {
                    Assert.True(ScheduleScript.IsInvestigationPhase(), "Cannot observe during investigation phase");
                    ResidentUtility.MarkDetailsObservationForCurrentHour(resident, Find.State<InventoryState>(), Find.State<TimeState>());
                    Find.State(out Notebook notebook, out BuildingManifest buildingMan, out ActorScheduler scheduler, out TimeState state);
                    Find.State(out BuildingState buildState, out InventoryState inventory, out ScrubbableTimeState scrubState);
                    Find.State(out MapVisualsLookup mapVisualLookup, out MapVisualsState mapVisualState);
                    Find.State(out FilesUi filesCanvas);
                    NotebookUtility.OpenPage(notebook, buildingMan, scheduler, state, buildState, inventory, scrubState, mapVisualLookup, mapVisualState, filesCanvas, PageCategoryId.Resident, resident.Id);
                    NotebookUtility.RefreshTimeline();
                    break;
                }
            }
        }

        #endregion // Interactable

#if UNITY_EDITOR

        int IBaked.Order { get { return -1003; } }

        bool IBaked.Bake(BakeFlags flags, BakeContext context) {
            Id = StringHash32.First(ScriptUtility.ActorId(this), name);
            MapElement = GetComponent<MapElementDescriptor>();
            return true;
        }

#endif // UNITY_EDITOR
    }

    static public partial class ResidentUtility {
        /// <summary>
        /// Marks a resident as observed.
        /// </summary>
        static public bool MarkDetailsObservationForCurrentHour(Resident resident, InventoryState inventoryState, TimeState timeState) {
            ref byte hourBits = ref inventoryState.Residents[resident.Index].ObservedSymptomOrDialogueMask;
            byte currentHourMask = (byte)(1u << timeState.CurrentHourIndex);
            if ((hourBits & currentHourMask) == 0) {
                hourBits |= currentHourMask;
                inventoryState.DirtyBits |= InventoryDirtyFlags.Residents;
                return true;
            }

            return false;
        }
    }
}