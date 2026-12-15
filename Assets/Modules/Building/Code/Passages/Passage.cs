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
using UnityEngine;

namespace Airborne.Building {
    [RequireComponent(typeof(Interactable))]
    public sealed class Passage : MonoBehaviour {
        [Required] public PassageInstance Instance;
        [NonSerialized] public bool IsOpen;

        public void SetPassageOpenState(bool open)
        {
            IsOpen = open;
        }

        public bool IsPassageBidirectional() => Instance.IsBidirectional;
    }

}