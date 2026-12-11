using BeauUtil;
using BeauUtil.Debugger;
using FieldDay.Scripting;
using UnityEngine;

namespace Airborne {
    static public class DialogueUtility {
       static public ScriptActor GetSpeaker(StringHash32 actorName) {
            ScriptActor actor = ScriptUtility.FindActor(actorName);
            // TODO: forward lookups to 
            return actor;
       }

        static public Transform GetBubbleAnchor(ScriptActor actor) {
            Assert.NotNullOrDestroyed(actor);
            if (actor.TryGetComponent(out SpeechBubbleAnchor anchor) && anchor.Anchor != null) {
                return anchor.Anchor;
            }
            return actor.transform;
        }
    }
}