using Airborne.Building;
using Airborne.Schedule;
using BeauRoutine;
using BeauUtil;
using BeauUtil.Debugger;
using FieldDay;
using FieldDay.UI.Widgets;
using UnityEngine;
using UnityEngine.UI;

namespace Airborne
{
    public class TimelineSlot : MonoBehaviour
    {
        public Image DataBG;
        public Graphic IconBG;
        public Image RightIcon; // Room Icon
        public VTSDataContainer DataContainer;
    }

    public static class TimelineSlotUtility
    {
        public static void SetLocationIconGroupVisible(TimelineSlot slot, bool visible)
        {
            slot.IconBG.enabled = slot.RightIcon.enabled = visible;
        }

        public static void PopulateDataCommon(TimelineSlot slot, VTSDataDisplayBase displayBase)
        {
            displayBase.transform.parent = slot.DataContainer.Root;
            displayBase.Rect.offsetMin = Vector2.zero;
            displayBase.Rect.offsetMax = Vector2.zero;
        }

        public static void SetDisplayVisibleCommon(TimelineSlot slot, VTSDataDisplayBase displayBase, bool isVisible)
        {
            var slotVisualsConfig = Find.GlobalAsset<VTSVisualsConfig>();
            slot.DataBG.sprite = isVisible ? slotVisualsConfig.SlotFilled : slotVisualsConfig.SlotEmpty;

            if (isVisible) 
            {
                VTSDataDisplayUtility.ShowDisplay(displayBase);
            }
            else 
            { 
                VTSDataDisplayUtility.HideDisplay(displayBase); 
            }
        }

        public static void PopulateResidentData(TimelineSlot slot, VTSDataDisplayBase displayBase, VTSResidentData data, int residentIndex, int hourIndex)
        {
            PopulateDataCommon(slot, displayBase);
            VTSResidentDataDisplay residentDisplay = displayBase as VTSResidentDataDisplay;
            
            residentDisplay.Icon.enabled = false;
            residentDisplay.Text.enabled = false;

            if (data.HasObservedSymptom)
            {
                // check for symptom
                if (data.Symptom.Type != Pollutants.SymptomType.None)
                {
                    residentDisplay.Icon.enabled = true;
                    residentDisplay.Text.enabled = true;
                    residentDisplay.Icon.color = Color.black;

                    var symptomVisualsConfig = Find.GlobalAsset<SymptomVisualsConfig>();
                    var symptomVisualsEntry = symptomVisualsConfig.GetEntry(data.Symptom.Type);
                    residentDisplay.Icon.sprite = symptomVisualsEntry.Icon;
                    residentDisplay.Text.SetText(symptomVisualsEntry.DisplayLabel);
                }
                // check for quote
                else if (!data.ScriptNode.IsEmpty)
                {
                    residentDisplay.Icon.enabled = true;
                    residentDisplay.Text.enabled = true;
                    residentDisplay.Icon.color = Color.white;

                    var iconsConfig = Find.GlobalAsset<SharedIconsConfig>();
                    residentDisplay.Icon.sprite = iconsConfig.DialogueBubble;

                    Find.State(out ResidentDialogueCache cache);
                    var cachedDialogueEntry = cache.ResidentTimelines[residentIndex][hourIndex];
                    var dialogue = cache.StringEntries[cachedDialogueEntry.DialogueIndex];
                    residentDisplay.Text.SetText(dialogue);
                }
            }

            // hide by default, only show if player has recorded data / been at location at that time
            SetDisplayVisibleCommon(slot, displayBase, data.HasObservedResident);

            // set room icon (wait for RoomInstance to be fully defined)
            RoomInstance room = Find.State<BuildingManifest>().Rooms[data.RoomIndex];
            slot.RightIcon.sprite = room.MapElement.DefaultIcon;
            slot.RightIcon.enabled = data.HasObservedResident;
        }

        public static void PopulateFeatureData(TimelineSlot slot, VTSDataDisplayBase displayBase, VTSFeatureData data)
        {
            PopulateDataCommon(slot, displayBase);
            VTSFeatureDataDisplay featureDisplay = displayBase as VTSFeatureDataDisplay;

            Find.State(out BuildingManifest manifest);
            FeatureInstance feature = BuildingLookup.GetFeatureInstance(manifest, BuildingLookup.GetFeatureIndex(manifest, data.FeatureId));
            
            featureDisplay.Toggle.SetToggleState(data.IsEnabled, GuiWidgetUpdateFlags.SkipCallbacks);
            featureDisplay.Style.ReflectToggleState(featureDisplay.Toggle, feature.MapElement.ActiveStateColors.On, feature.MapElement.ActiveStateColors.Off);
            featureDisplay.LeftIcon.sprite = featureDisplay.Toggle.GetToggleState() ? feature.MapElement.ActiveStateIcons.On : feature.MapElement.ActiveStateIcons.Off;

            SetDisplayVisibleCommon(slot, displayBase, !data.IsHiddenOrNotDefined);

            // set room icon (wait for RoomInstance to be fully defined)
            RoomInstance room = Find.State<BuildingManifest>().Rooms[data.RoomIndex];
            slot.RightIcon.sprite = room.MapElement.DefaultIcon;
        }

        public static void PopulateMeterData(TimelineSlot slot, VTSDataDisplayBase displayBase, VTSMeterData data)
        {
            PopulateDataCommon(slot, displayBase);
            VTSMeterDataDisplay meterDisplay = displayBase as VTSMeterDataDisplay;

            for (int i = 0; i < meterDisplay.Meter.Blocks.Length; i++)
            {
                MeterUtility.SetMeterBlock(meterDisplay.Meter.Blocks[i], i < data.Measurement, data.Color);
            }

            // hide by default, only show if player has recorded data / been at location at that time
            SetDisplayVisibleCommon(slot, displayBase, !data.IsHiddenOrNotDefined);

            // set room icon (wait for RoomInstance to be fully defined)
            RoomInstance room = Find.State<BuildingManifest>().Rooms[data.RoomIndex];
            slot.RightIcon.sprite = room.MapElement.DefaultIcon;
        }

        public static void UpdateFeatureToggle(StringHash32 featureId, VTSDataDisplayBase displayBase, bool newLog) {
            VTSFeatureDataDisplay featureDisplay = displayBase as VTSFeatureDataDisplay;
            Assert.NotNull(featureDisplay, "Invalid VTSDataDisplay");
            featureDisplay.Toggle.SetToggleState(newLog);

            Find.State(out BuildingManifest manifest);
            FeatureInstance feature = BuildingLookup.GetFeatureInstance(manifest, BuildingLookup.GetFeatureIndex(manifest, featureId));
            featureDisplay.Style.ReflectToggleState(featureDisplay.Toggle, feature.MapElement.ActiveStateColors.On, feature.MapElement.ActiveStateColors.Off);
        }

        public static void UpdateMeter(StringHash32 meterId, VTSDataDisplayBase displayBase, int newLog) {
            VTSMeterDataDisplay meterDisplay = displayBase as VTSMeterDataDisplay;
            Assert.NotNull(meterDisplay, "Invalid VTSDataDisplay");

            Find.State(out BuildingManifest manifest, out BuildingState buildingState);
            int meterIndex = BuildingLookup.GetMeterIndex(manifest, meterId);
            RuntimeMeterState meter = buildingState.Meters[meterIndex];
            UIMeterUtility.SetMeterValue(meterDisplay.Meter, newLog, meter.PollutantIndex);
        }
    }
}
