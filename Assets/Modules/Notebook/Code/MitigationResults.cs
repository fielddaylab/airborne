using BeauUtil.Debugger;
using FieldDay;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Airborne
{
    public class MitigationResults : MonoBehaviour, IRegistrationCallbacks
    {
        public MitigationGoalSlot[] Slots;

        public void OnDeregister()
        {

        }

        public void OnRegister()
        {
            // Ensure correct number of slots
            Assert.True(Slots.Length == 5);
        }
    }

    public static class MitigationResultsUtility
    {
        //
    }
}
