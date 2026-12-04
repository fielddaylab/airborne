using Airborne.Features;
using Airborne.Schedule;
using BeauUtil.UI;
using FieldDay;
using FieldDay.Scripting;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.VersionControl;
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

            // TODO:
            // check for symptom
            if (data.Symptom.Type != Pollutants.SymptomType.None)
            {
                var symptomVisualsConfig = Find.GlobalAsset<SymptomVisualsConfig>();
                var symptomVisualsEntry = symptomVisualsConfig.GetEntry(data.Symptom.Type);
                residentDisplay.Icon.sprite = symptomVisualsEntry.Icon;
                residentDisplay.Text.SetText(symptomVisualsEntry.Text);
            }
            // check for quote
            else if (!data.ScriptNode.IsEmpty)
            {
                var iconsConfig = Find.GlobalAsset<SharedIconsConfig>();
                residentDisplay.Icon.sprite = iconsConfig.DialogueBubble;
                // TODO: set text
                // residentDisplay.Text.SetText(ScriptUtility.? using data.ScriptNode);
            }


            // TODO: hide by default, only show if player has recorded data / been at location at that time

        }

        public static void PopulateFeatureData(TimelineSlot slot, VTSDataDisplayBase displayBase, VTSFeatureData data)
        {
            PopulateDataCommon(slot, displayBase);
            VTSFeatureDataDisplay featureDisplay = displayBase as VTSFeatureDataDisplay;

            var asset = Find.NamedAsset<FeatureDefinition>(data.FeatureId);
            featureDisplay.Style.ReflectToggleState(featureDisplay.Toggle, ref asset.OnColor, ref asset.OffColor);
            featureDisplay.LeftIcon.sprite = featureDisplay.Toggle.GetToggleState() ? asset.OnIcon : asset.OffIcon;

            // TODO: hide by default, only show if player has recorded data / been at location at that time
        }

        public static void PopulateMeterData(TimelineSlot slot, VTSDataDisplayBase displayBase, VTSMeterData data)
        {
            PopulateDataCommon(slot, displayBase);
            VTSMeterDataDisplay meterDisplay = displayBase as VTSMeterDataDisplay;

            for (int i = 0; i < meterDisplay.Meter.Blocks.Length; i++)
            {
                MeterUtility.SetMeterBlock(meterDisplay.Meter.Blocks[i], i < data.Measurement);
            }

            // TODO: hide by default, only show if player has recorded data / been at location at that time
        }
    }
}
