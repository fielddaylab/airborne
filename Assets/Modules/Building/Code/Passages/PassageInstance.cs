using Airborne.Map;
using Airborne.Player;
using Airborne.Pollutants;
using Airborne.Schedule;
using BeauUtil;
using BeauUtil.Debugger;
using FieldDay;
using FieldDay.Components;
using FieldDay.Scripting;
using ScriptableBake;
using System;
using UnityEngine;

namespace Airborne.Building {
    [RequireComponent(typeof(MapElementDescriptor))]
    public sealed class PassageInstance : ScriptActorComponent, IBaked {
        [HideInInspector] public StringHash32 Id;
        [HideInInspector] public int Index;
        [HideInInspector] public MapElementDescriptor MapElement;

        [Required] public RoomInstance Source;
        public RoomInstance Target;
        [Range(1, 24)] public int Rank = 1;
        public bool IsBidirectional = true;
        public PassageFlags Flags;

#if UNITY_EDITOR

        private void Reset() {
            Source = GetComponentInParent<RoomInstance>();
        }

        int IBaked.Order { get { return -999; } }

        bool IBaked.Bake(BakeFlags flags, BakeContext context) {
            Id = StringHash32.First(ScriptUtility.ActorId(this), name);
            MapElement = GetComponent<MapElementDescriptor>();
            if (!Source) {
                Source = GetComponentInParent<RoomInstance>();
            }
            if (!Target) {
                IsBidirectional = false;
                Flags &= ~PassageFlags.RequireBothRoomsForReveal;
            }
            return true;
        }

#endif // UNITY_EDITOR
    }

    [Flags]
    public enum PassageFlags {
        RequireBothRoomsForReveal = 0x1
    }

    static public partial class PassageUtility {
        static public void GenerateMitigationActions(PassageInstance passage) {
            Find.State(out BuildingState buildingState);
            if (buildingState.LockedPassages.IsSet(passage.Index)) {
                InteractionQuery.SetPrimaryAction(InteractVerb.Look);
                return;
            }

            bool isEnabled = buildingState.EnabledPassages[passage.Index];
            if (isEnabled) {
                InteractionQuery.SetPrimaryAction(InteractVerb.Close);
            } else {
                InteractionQuery.SetPrimaryAction(InteractVerb.Open);
            }
        }

        static public bool HandleActions(PassageInstance passage, InteractVerb verb, StringHash32 contextId) {
            if (verb == InteractVerb.Open || verb == InteractVerb.Close) {
                Find.State(out BuildingState building, out ActorScheduler scheduler, out TimeState time);
                if (!building.LockedPassages.IsSet(passage.Index)) {
                    ScheduleScript.OverridePassageState(passage.Id, verb == InteractVerb.Open);
                }
                return true;
            }

            return false;
        }
    }
}