using Airborne.Building;
using Airborne.Inventory;
using Airborne.Scenario;
using Airborne.Schedule;
using Airborne.Theory;
using FieldDay;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Airborne
{
    public enum TheorySlotType
    {
        None,
        Claim,
        Evidence
    }

    public class DragReceiver : MonoBehaviour
    {
        public RectTransform Rect;
        public BuildingObjectType AcceptedDataType;
        public TheorySlotType SlotType;
        public int SlotIndex;

        [HideInInspector] public bool IsLocked;

        public Image SlotBG;

        public InteractableIcon Display;

        public CanvasGroup Fader;
    }

    public static partial class DragUtility
    {
        public static void RequestInsertIntoReceiver(TheoryState theoryState,
                                                     BuildingManifest manifest,
                                                     InventoryState inventory,
                                                     BuildingScenario scenario,
                                                     TimeScheduler timeRange,
                                                     DragReceiver receiver,
                                                     InteractableIcon toInsert,
                                                     int currHour)
        {
            // apply data if dragged data is accepted in this slot
            if (toInsert.TheoryDataType != receiver.AcceptedDataType) { return; }
            if (receiver.IsLocked) { return; }

            // populate receiver
            DragUtility.ReplicateIconData(toInsert, receiver.Display);

            // differentiate between source slot and evidence slots
            if (receiver.SlotType == TheorySlotType.Claim)
            {
                if (receiver.SlotIndex == 1) // 0 = pollutant slot index, 1 = source slot index
                {
                    TheoryCreationUtility.SelectSource(theoryState, inventory, manifest, InteractableIconUtility.GetIndexOfInteractable(manifest, toInsert));
                    Find.State(out TheoryPage theoryPage);
                    theoryPage.UpdateFlags |= TheoryVisualUpdateFlags.Source;
                }
            }
            else
            {
                // Load data into TheoryState question data at correct slot
                var questionData = theoryState.SubmittedTheoryAnswers[theoryState.SelectedQuestionIndex];

                // modify question data
                int objIndex = InteractableIconUtility.GetIndexOfInteractable(manifest, toInsert);
                var evidenceData = TheoryEvidence.Create(receiver.AcceptedDataType, objIndex, currHour);

                TheoryCreationUtility.SetEvidence(theoryState, toInsert.TheoryDataType, scenario, objIndex, currHour, theoryState.SelectedQuestionIndex, receiver.SlotIndex, manifest, inventory, timeRange);

                questionData[receiver.SlotIndex] = evidenceData;
                theoryState.SubmittedTheoryAnswers[theoryState.SelectedQuestionIndex] = questionData;
            }
        }

        public static void SetAcceptedDataType(DragReceiver receiver, BuildingObjectType dataType)
        {
            receiver.AcceptedDataType = dataType;
        }

        public static void SetReceiverBGColor(DragReceiver receiver, Color color)
        {
            receiver.SlotBG.color = color;
        }
    }
}
