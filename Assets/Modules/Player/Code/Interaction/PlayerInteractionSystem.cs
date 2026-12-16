using Airborne.Schedule;
using BeauPools;
using FieldDay;
using FieldDay.Collections;
using FieldDay.Debugging;
using FieldDay.Physics;
using FieldDay.Systems;
using UnityEngine;
using UnityEngine.Rendering;

namespace Airborne.Player {
    public sealed class PlayerInteractionSystem : SystemComponent {
        private const int MaxEvaluatedInteractables = 8;

        public override unsafe void RegisterSystems(ref SystemRegistrationTable ecs) {
            ecs.Register(&UpdateClosestInteractable,
                new SysUpdate(GameLoopPhase.Update, 10),
                new SysPermissions()
                    .Read<PlayerController>()
                    .ReadWrite<PlayerInteractor>()
                    .ReadShared<InputState>()
                    .ReadShared<TimeState>()
                );

            ecs.Register(&HandleInteractions,
                new SysUpdate(GameLoopPhase.Update, 15),
                new SysPermissions()
                    .Read<PlayerController>()
                    .ReadWrite<PlayerInteractor>()
                    .WriteShared<InteractionArbiter>()
                    .ReadShared<InputState>()
                    .ReadShared<TimeState>()
                );

            //if (Game.IsDevBuild) {
            //    ecs.Register(&DisplayInteractionDebugInfo,
            //        new SysUpdate(GameLoopPhase.DebugUpdate, 100),
            //        new SysPermissions()
            //            .Read<PlayerInteractor>());
            //}
        }

        static private unsafe void UpdateClosestInteractable(float dt) {
            Find.State(out InputState input, out TimeState time);

            var player = Find.FirstComponent<PlayerController>();
            var playerInteractor = Find.FirstComponent<PlayerInteractor>();
            if (!player) {
                return;
            }

            Interactable closestInteractable = null;

            if (PlayerUtility.CanPlayerInteract(player, time)) {

                Vector2 look = player.LookVector;
                look.y *= 0.404f;
                playerInteractor.InteractionVolume.offset = look * 0.2f;

                using(var colliders = TempReferenceBuffer<Collider2D>.Create(MaxEvaluatedInteractables))
                using (var interactables = TempReferenceBuffer<Interactable>.Create(MaxEvaluatedInteractables)) {
                    ContactFilter2D interactionFilter = default;
                    interactionFilter.SetLayerMask(playerInteractor.InteractionMask);
                    interactionFilter.useTriggers = true;

                    colliders.UpdateCount(playerInteractor.InteractionVolume.OverlapCollider(interactionFilter, colliders.InternalArray));
                    InteractionSelectionRecords records = default;
                    for (int i = 0; i < colliders.Count; i++) {
                        Interactable interactable = colliders[i].ResolveComponent<Interactable>();
                        if (interactable) {
                            ColliderDistance2D distStats = playerInteractor.InteractionVolume.Distance(colliders[i]);
                            records.Separations[interactables.Count] = distStats.distance;
                            records.Alignment[interactables.Count] = Vector2.Dot(player.LookVector, -distStats.normal);
                            interactables.Add(interactable);
                        }
                    }

                    if (interactables.Count > 0) {
                        // TODO: select based on distance, alignment
                        closestInteractable = interactables[0];
                    }
                }
            }

            if (playerInteractor.ClosestInteractable != closestInteractable) {
                playerInteractor.PrimaryAction = default;
                playerInteractor.SecondaryAction = default;

                if (playerInteractor.ClosestInteractable != null) {
                    // TODO: stop highlighting old closest
                }

                playerInteractor.ClosestInteractable = closestInteractable;
                if (closestInteractable) {
                    // TODO: start highlighting new closest
                    InteractionQuery.ListPotentialInteractions(playerInteractor, closestInteractable, time.LoopType);
                }
            }
            playerInteractor.ClosestInteractable = closestInteractable;
        }

        static private unsafe void HandleInteractions(float dt) {
            Find.State(out InputState input, out TimeState time);

            var player = Find.FirstComponent<PlayerController>();
            var playerInteractor = Find.FirstComponent<PlayerInteractor>();
            if (!player) {
                return;
            }

            if (PlayerUtility.CanPlayerInteract(player, time)) {
                if (playerInteractor.ClosestInteractable != null) {
                    if (playerInteractor.PrimaryAction.Verb != InteractVerb.None && (input.ActionKeys.ConsumePress(ActionKeys.Interact) || FlagSet.Consume(ref playerInteractor.QueuedActions, PlayerInteractor.QueuedInteractionFlags.Primary))) {
                        InteractionUtility.RequestInteractionFromPotential(playerInteractor.ClosestInteractable, playerInteractor.PrimaryAction);
                    } else if (playerInteractor.SecondaryAction.Verb != InteractVerb.None && (input.ActionKeys.ConsumePress(ActionKeys.SecondaryInteract) || FlagSet.Consume(ref playerInteractor.QueuedActions, PlayerInteractor.QueuedInteractionFlags.Secondary))) {
                        InteractionUtility.RequestInteractionFromPotential(playerInteractor.ClosestInteractable, playerInteractor.SecondaryAction);
                    }
                }
            }

            playerInteractor.QueuedActions = default;
        }

        static private unsafe void DisplayInteractionDebugInfo(float dt) {
            var playerInteractor = Find.FirstComponent<PlayerInteractor>();
            if (!playerInteractor) {
                return;
            }

            if (!playerInteractor.ClosestInteractable) {
                return;
            }

            using(var psb = PooledStringBuilder.Create()) {
                psb.Builder.Append("-- ").Append(playerInteractor.ClosestInteractable.Actor.Id.ToDebugString()).Append(" --");
                if (playerInteractor.PrimaryAction.Verb != InteractVerb.None) {
                    psb.Builder.Append("\n[E] ").Append(InteractionNames.Verb_Hashes_Script[(int)playerInteractor.PrimaryAction.Verb].ToDebugString());
                    if (!playerInteractor.PrimaryAction.Context.IsEmpty) {
                        psb.Builder.Append(" (").Append(playerInteractor.PrimaryAction.Context.ToDebugString()).Append(")");
                    }
                }
                if (playerInteractor.SecondaryAction.Verb != InteractVerb.None) {
                    psb.Builder.Append("\n[Z] ").Append(InteractionNames.Verb_Hashes_Script[(int)playerInteractor.SecondaryAction.Verb].ToDebugString());
                    if (!playerInteractor.SecondaryAction.Context.IsEmpty) {
                        psb.Builder.Append(" (").Append(playerInteractor.SecondaryAction.Context.ToDebugString()).Append(")");
                    }
                }
                DebugDraw.AddWorldText(playerInteractor.transform.position, psb, Color.yellow, 0, TextAnchor.UpperCenter, DebugTextStyle.BackgroundDarkOpaque);
            }
        }

        private unsafe struct InteractionSelectionRecords {
            public fixed float Separations[MaxEvaluatedInteractables];
            public fixed float Alignment[MaxEvaluatedInteractables];
        }
    }
}