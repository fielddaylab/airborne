using BeauRoutine;
using BeauUtil;
using FieldDay.Analytics;
using FieldDay.Collections;
using FieldDay.Scripting;
using FieldDay.SharedState;
using Leaf.Runtime;

namespace Airborne.Player {
    /// <summary>
    /// Maintains a queue of interaction requests.
    /// </summary>
    public sealed class InteractionArbiter : SharedStateComponent {
        public InteractRequest Request = default;
        public ActiveInteraction Active = default;
    }

    public struct ActiveInteraction {
        public Interactable Target;
        public InteractVerb Verb;
        public StringHash32 Context;
        
        public LeafThreadHandle Thread;
    }
}