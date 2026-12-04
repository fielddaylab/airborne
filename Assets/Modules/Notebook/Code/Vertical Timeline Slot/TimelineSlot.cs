using Airborne.Schedule;
using BeauUtil.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Airborne
{
    public class TimelineSlot : MonoBehaviour
    {
        public Graphic DataBG;
        public Graphic IconBG;
        public Image Icon;
        public VTSDataContainer DataContainer;
    }

    public static class TimelineSlotUtility
    {
        public static void SetLocationIconGroupVisible(TimelineSlot slot, bool visible)
        {
            slot.IconBG.enabled = slot.Icon.enabled = visible;
        }

        public static void PopulateDataCommon(TimelineSlot slot, VTSDataDisplayBase displayBase)
        {
            displayBase.transform.parent = slot.DataContainer.Root;
        }

        public static void PopulateResidentData(TimelineSlot slot, VTSDataDisplayBase displayBase, ResidentTimeBlock data)
        {
            PopulateDataCommon(slot, displayBase);
            VTSResidentDataDisplay residentDisplay = displayBase as VTSResidentDataDisplay;
        }

        public static void PopulateFeatureData(TimelineSlot slot, VTSDataDisplayBase displayBase, VTSFeatureData data)
        {
            PopulateDataCommon(slot, displayBase);
            VTSFeatureDataDisplay featureDisplay = displayBase as VTSFeatureDataDisplay;

            featureDisplay.Style.ReflectToggleState(featureDisplay.Toggle);
        }

        public static void PopulateMeterData(TimelineSlot slot, VTSDataDisplayBase displayBase, VTSMeterData data)
        {
            PopulateDataCommon(slot, displayBase);
            VTSMeterDataDisplay meterDisplay = displayBase as VTSMeterDataDisplay;
        }
    }
}
