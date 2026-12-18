using BeauUtil.Debugger;
using FieldDay;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Airborne
{
    public class VerticalTimeline : MonoBehaviour, IRegistrationCallbacks
    {
        // 8 slots arranged (indices 0-7) corresponding to 10 AM to 5 PM
        public TimelineSlot[] Slots;

        public void OnDeregister()
        {

        }

        public void OnRegister()
        {
            // Ensure correct number of slots
            Assert.True(Slots.Length == 8);
        }
    }

    public static class VerticalTimelineUtility
    {
        public static void SetVisible(VerticalTimeline timeline, bool visible)
        {
            timeline.gameObject.SetActive(visible);
        }
    }
}
