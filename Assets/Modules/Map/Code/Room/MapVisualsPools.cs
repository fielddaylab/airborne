using BeauPools;
using FieldDay.SharedState;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Airborne
{
    public class MapVisualsPools : SharedStateComponent
    {
        [Serializable] public sealed class InteractableIconPool : SerializablePool<InteractableIcon> { }

        public InteractableIconPool InteractableIconPools;
    }

    // TODO: get data for object and populate InteractableIcon with it
}
