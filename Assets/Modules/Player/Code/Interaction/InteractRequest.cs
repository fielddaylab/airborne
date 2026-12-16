using Airborne.Schedule;
using BeauUtil;
using BeauUtil.Debugger;
using FieldDay;
using FieldDay.Analytics;
using FieldDay.Scripting;
using Leaf.Runtime;
using System;
using System.Collections;

namespace Airborne.Player {
    /// <summary>
    /// Interaction data packet.
    /// Verb, involved actors, and context.
    /// </summary>
    public struct InteractRequest {
        public Interactable Target;
        public InteractVerb Verb;
        public StringHash32 ContextId;
    }

    public enum InteractVerb {
        None,
        
        Use,
        Look,
        Give,
        Open,
        Close,
        Enter,
        Talk,
        Observe,
        PickUp
    }

    static public partial class InteractionUtility {
        public const int MaxVerbs = 10;


        #region Parsing

        static public InteractVerb ParseVerb(StringSlice verbName) {
            StringHash32 fastHash = StringHash32.FastCaseInsensitive(verbName);
            if (fastHash.IsEmpty) {
                return InteractVerb.None;
            }

            int index = ArrayUtils.IndexOf(InteractionNames.Verb_Hashes, fastHash);
            Assert.True(index >= 0, "Invalid verb '{0}'", verbName);
            return (InteractVerb)index;
        }

        #endregion // Parsing

        #region Requests

        static public void RequestInteraction(InteractRequest request) {
            Find.State(out InteractionArbiter arbiter);
            Assert.True(arbiter.Request.Target == null, "Cannot request multiple interactions in one frame");
            arbiter.Request = request;
        }

        static public void RequestInteractionFromPotential(Interactable interactable, PotentialInteraction potentialInteraction) {
            InteractRequest request;
            request.Verb = potentialInteraction.Verb;
            request.Target = interactable;
            request.ContextId = potentialInteraction.Context;
            RequestInteraction(request);
        }

        static public void RequestInteractionFromComponent(Interactable interactable, InteractVerb verb, StringHash32 contextId) {
            InteractRequest request;
            request.Verb = verb;
            request.Target = interactable;
            request.ContextId = contextId;
            RequestInteraction(request);
        }

        #endregion // Requests

        static public ActiveInteraction ProcessInteraction(InteractRequest request) {
            ScriptActor targetActor = request.Target.Actor;
            InteractionQuery.ConsumeCancel();

            request.Target.PreInteract?.Invoke(request.Target, request.Verb, request.ContextId);

            if (InteractionQuery.ConsumeCancel()) {
                return default;
            }

            LeafThreadHandle thread = InvokeScriptInteraction(request);

            if (InteractionQuery.ConsumeCancel()) {
                return default;
            }

            if (!thread.IsRunning()) {
                request.Target.PostInteract?.Invoke(request.Target, request.Verb, request.ContextId);
                return default;
            }

            ActiveInteraction interaction;
            interaction.Context = request.ContextId;
            interaction.Verb = request.Verb;
            interaction.Target = request.Target;
            interaction.Thread = thread;
            return interaction;
        }

        static private LeafThreadHandle InvokeScriptInteraction(InteractRequest request) {
            ScriptActor targetActor = request.Target.Actor;

            using (var t = TempVarTable.Alloc()) {
                t.Set("context", request.ContextId);
                t.Set("target", request.Target);
                t.Set("verb", InteractionNames.Verb_Hashes_Script[(int)request.Verb]);

                if (targetActor) {
                    t.Set("targetClass", targetActor.ClassName);
                }

                LeafThreadHandle thread = ScriptUtility.Trigger(InteractionNames.Verb_TriggerHashes[(int)request.Verb], targetActor, t);
                if (!thread.IsRunning()) {
                    thread = ScriptUtility.Trigger("OnInteract", targetActor, t);
                }

                return thread;
            }
        }
    }

    static public class InteractionNames {
        // keep this in parallel with InteractionVerb
        static public readonly StringHash32[] Verb_Hashes = new StringHash32[] {
            StringHash32.CaseInsensitive("None"),
            StringHash32.CaseInsensitive("Use"),
            StringHash32.CaseInsensitive("Look"),
            StringHash32.CaseInsensitive("Give"),
            StringHash32.CaseInsensitive("Open"),
            StringHash32.CaseInsensitive("Close"),
            StringHash32.CaseInsensitive("Enter"),
            StringHash32.CaseInsensitive("Talk"),
            StringHash32.CaseInsensitive("Observe"),
            StringHash32.CaseInsensitive("PickUp"),
        };

        static public readonly StringHash32[] Verb_Hashes_Script = new StringHash32[] {
            "None",
            "Use",
            "Look",
            "Give",
            "Open",
            "Close",
            "Enter",
            "Talk",
            "Observe",
            "PickUp",
        };

        static public readonly StringHash32[] Verb_TriggerHashes = new StringHash32[] {
            "",
            "OnUse",
            "OnLook",
            "OnGive",
            "OnOpen",
            "OnClose",
            "OnEnter",
            "OnTalk",
            "OnObserve",
            "OnPickUp",
        };
    }
}