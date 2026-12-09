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

        public static void GetSlotAtTime(VerticalTimeline timeline, int time, out TimelineSlot slot)
        {
            int index = 0;

            // 10 AM - 12 PM, indices 0-2
            if (time >= 10)
            {
                index = time - 10;
            }
            // 1 PM - 5 PM, indices 3-7
            else
            {
                index = time + 2;
            }

            slot = timeline.Slots[index];
        }
    }
}
