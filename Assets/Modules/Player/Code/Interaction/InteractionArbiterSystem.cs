using BeauUtil;
using FieldDay;
using FieldDay.Analytics;
using FieldDay.Collections;
using FieldDay.Scripting;
using FieldDay.SharedState;
using FieldDay.Systems;
using Leaf.Runtime;

namespace Airborne.Player {
    /// <summary>
    /// Requested interaction.
    /// </summary>
    public sealed class InteractionArbiterSystem : SystemComponent {
        public override unsafe void RegisterSystems(ref SystemRegistrationTable ecs) {
            ecs.Register(&ProcessRequests,
                new SysUpdate(GameLoopPhase.Update, 1000),
                new SysPermissions()
                    .ReadWriteShared<InteractionArbiter>()
                    .ReadWrite<ScriptActor>()
            );
        }

        static private void ProcessRequests(float dt) {
            Find.State(out InteractionArbiter arbiter);

            if (arbiter.Active.Target) {
                if (arbiter.Active.Thread.IsRunning()) {
                    return;
                }

                ActiveInteraction active = arbiter.Active;
                arbiter.Active = default;

                if (!InteractionQuery.ConsumeCancel()) {
                    active.Target.PostInteract?.Invoke(active.Target, active.Verb, active.Context);
                }
            }

            if (arbiter.Request.Target) {
                InteractRequest request = arbiter.Request;
                arbiter.Request = default;

                arbiter.Active = InteractionUtility.ProcessInteraction(request);
            }
        }
    }
}