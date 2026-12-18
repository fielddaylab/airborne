using Airborne.Player;
using Airborne.Pollutants;
using Airborne.Schedule;
using BeauRoutine;
using BeauUtil;
using BeauUtil.Debugger;
using FieldDay;
using FieldDay.Components;
using FieldDay.Scenes;
using FieldDay.Scripting;
using ScriptableBake;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Airborne.Building {
    [RequireComponent(typeof(Interactable))]
    public sealed class Doorway : ScriptActorComponent, IScenePreload {
        [Required] public Transform TargetPosition;
        public PassageInstance LinkedPassage;

        [NonSerialized] public byte TargetRoomIndex;
        [NonSerialized] public int PassageIndex;
        [NonSerialized] public InteractionIconOverride MoveIconOverride;

        IEnumerator<WorkSlicer.Result?> IScenePreload.Preload() {
            Find.State(out BuildingManifest manifest);
            TargetRoomIndex = (byte)BuildingLookup.GetRoomIndexClosestToPoint(manifest, TargetPosition.position);
            if (LinkedPassage) {
                PassageIndex = LinkedPassage.Index;
            }

            Vector2 movedDirectionVector = (TargetPosition.position - transform.position).normalized;
            MoveIconOverride = InteractionUtility.GetIconOverrideForDirection(movedDirectionVector);

            TryGetComponent(out Interactable interactable);

            interactable.ContextComponent = this;
            interactable.ActionQuery = QueryInteractions;
            interactable.IconQuery = QueryIcon;
            interactable.PostInteract = PostInteract;
            return null;
        }

        static private void QueryInteractions(Interactable interactable, TimeLoopType loopType) {
            Doorway door = (Doorway)interactable.ContextComponent;
            InteractionQuery.SetPrimaryAction(InteractVerb.Enter);
            
            if (loopType == TimeLoopType.Investigation) {
                InteractionQuery.SetSecondaryAction(InteractVerb.None);
            } else if (door.PassageIndex >= 0) {
                PassageUtility.GenerateMitigationActions(door.LinkedPassage);
            }
        }

        static private InteractionIconOverride QueryIcon(Interactable interactable, InteractVerb verb, StringHash32 context) {
            Doorway door = (Doorway) interactable.ContextComponent;

            switch (verb) {
                case InteractVerb.Enter:
                    return door.MoveIconOverride;
                case InteractVerb.Open:
                    return InteractionIconOverride.OpenDoor;
                case InteractVerb.Close:
                    return InteractionIconOverride.ClosedDoor;
                default:
                    return InteractionIconOverride.Inherit;
            }
        }

        static private void PostInteract(Interactable interactable, InteractVerb verb, StringHash32 context) {
            Doorway door = (Doorway)interactable.ContextComponent;
            if (door.LinkedPassage && PassageUtility.HandleActions(door.LinkedPassage, verb, context)) {
                return;
            }

            switch(verb) {
                case InteractVerb.Enter: {
                    Find.State(out BuildingState building);
                    building.Player.RoomIndex = door.TargetRoomIndex;
                    BuildingUtility.TransitionActiveRoom(Find.State<RoomFocusState>(), door.TargetRoomIndex, door.TargetPosition);
                    break;
                }
            }
        }
    }
}