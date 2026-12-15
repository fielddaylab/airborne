using Airborne.Player;
using Airborne.Pollutants;
using Airborne.Schedule;
using BeauRoutine;
using BeauUtil;
using BeauUtil.Debugger;
using FieldDay;
using FieldDay.Components;
using FieldDay.Scenes;
using FieldDay.Scripting;
using ScriptableBake;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Airborne.Building
{
    [RequireComponent(typeof(Interactable))]
    public sealed class ForcedVent : ScriptActorComponent, IScenePreload
    {
        public PassageInstance LinkedPassage;
        [NonSerialized] public byte TargetRoomIndex;
        [NonSerialized] public int PassageIndex;

        IEnumerator<WorkSlicer.Result?> IScenePreload.Preload()
        {
            Find.State(out BuildingManifest manifest);
            //TargetRoomIndex = (byte)BuildingLookup.GetRoomIndexClosestToPoint(manifest, TargetPosition.position);
            if (LinkedPassage) PassageIndex = LinkedPassage.Index;

            TryGetComponent(out Interactable interactable);

            interactable.ContextComponent = this;
            interactable.ActionQuery = QueryInteractions;
            interactable.PostInteract = PostInteract;

            return null;
        }

        static private void QueryInteractions(Interactable interactable, TimeLoopType loopType)
        {
            ForcedVent forcedVent = (ForcedVent)interactable.ContextComponent;
            if (loopType == TimeLoopType.Mitigation)
            {
                Find.State(out BuildingState buildingState);
                bool isActive = buildingState.EnabledPassages.IsSet(forcedVent.PassageIndex);
                InteractionQuery.SetSecondaryAction(isActive ? InteractVerb.Close : InteractVerb.Open);
            }
        }

        static private void PostInteract(Interactable interactable, InteractVerb verb, StringHash32 context)
        {
            ForcedVent forcedVent = (ForcedVent)interactable.ContextComponent;
            switch (verb)
            {
                case InteractVerb.Close:
                case InteractVerb.Open:
                    ScheduleScript.OverridePassageState(forcedVent.LinkedPassage.Id, verb == InteractVerb.Open);
                    break;
            }
        }
    }

}