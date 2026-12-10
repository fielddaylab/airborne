using Airborne.Pollutants;
using Airborne.Scenario;
using BeauUtil;
using BeauUtil.Debugger;
using BeauUtil.Tags;
using FieldDay;
using FieldDay.Collections;
using FieldDay.Components;
using FieldDay.Scripting;
using FieldDay.SharedState;
using Leaf;
using Leaf.Runtime;
using System;
using System.Collections;
using System.Text;
using UnityEngine;

namespace Airborne.Building {
    [RequireComponent(typeof(Resident))]
    public sealed class ResidentAmbientDialogue : BatchedComponent {
        
    }

    static public partial class ResidentDialogueUtility {
        #region Forwarding

        static private StringBuilder s_TempForwardedTarget;
        static private byte s_TempPollutantMask;

        static private void HandleTextForwarding(ScriptThread thread, TagString text, LeafLineInfo lineInfo) {
            s_TempForwardedTarget.Clear();
            s_TempForwardedTarget.Append(text.RichText);
        }

        static private readonly ScriptForwardTextDelegate CachedForwardingDelegate = HandleTextForwarding;

        #endregion // Forwarding

        static public void PopulateAmbientDialogue(in RuntimeResidentState residentState, ref RuntimeResidentDialogState dialogueState) {
            dialogueState.AmbientText.Clear();
            dialogueState.PollutantMask = 0;

            if (!residentState.ScriptNode.IsEmpty) {
                s_TempForwardedTarget = dialogueState.AmbientText;
                s_TempPollutantMask = 0;

                LeafThreadHandle handle = ScriptUtility.SpawnThread(residentState.ScriptNode, null, ScriptThreadRunOptions.SuppressImmediateTick);
                Assert.True(handle.IsRunning(), "Unable to spawn node '{0}'", residentState.ScriptNode);
                ScriptThread thread = handle.GetThread<ScriptThread>();
                thread.ForwardTextTo(CachedForwardingDelegate, true);
                thread.ForceTick();
                Assert.True(!handle.IsRunning(), "Thread did not finish in a single tick!");

                s_TempForwardedTarget = null;
                dialogueState.PollutantMask = s_TempPollutantMask;
            }
        }

        [LeafMember("IndicatePollutant")]
        static private void IndicatePollutant(StringHash32 pollutantName) {
            Find.State(out BuildingScenario scenario);
            int index = ScenarioUtility.GetPollutantIndex(scenario, pollutantName);
            s_TempPollutantMask = (byte) (s_TempPollutantMask | index);
        }
    }
}