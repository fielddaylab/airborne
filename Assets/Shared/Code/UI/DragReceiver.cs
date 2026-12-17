using Airborne.Building;
using Airborne.Theory;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Airborne
{
    public class DragReceiver : MonoBehaviour
    {
        public RectTransform Rect;
        public BuildingObjectType AcceptedDataType;
        public int SlotIndex;

        [HideInInspector] public bool IsLocked;

        public Image SlotBG;

        public InteractableIcon Display;

        public CanvasGroup Fader;
    }

    public static partial class DragUtility
    {
        public static void RequestInsertIntoReceiver(TheoryState theoryState, BuildingManifest manifest, DragReceiver receiver, InteractableIcon toInsert, int currHour)
        {
            // apply data if dragged data is accepted in this slot
            if (toInsert.TheoryDataType != receiver.AcceptedDataType) { return; }
            if (receiver.IsLocked) { return; }

            // TODO: use TheoryCreationUtility for SetEvidence, SetSource

            // TODO: differentiate between source slot and evidence slots (currently just works for evidence slots)

            // populate receiver
            DragUtility.ReplicateIconData(toInsert, receiver.Display);

            // Load data into TheoryState question data at correct slot
            var questionData = theoryState.SubmittedTheoryAnswers[theoryState.SelectedQuestionIndex];

            // modify question data
            int objIndex = InteractableIconUtility.GetIndexOfInteractable(manifest, toInsert);
            var evidenceData = TheoryEvidence.Create(receiver.AcceptedDataType, objIndex, currHour);

            questionData[receiver.SlotIndex] = evidenceData;
            theoryState.SubmittedTheoryAnswers[theoryState.SelectedQuestionIndex] = questionData;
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
