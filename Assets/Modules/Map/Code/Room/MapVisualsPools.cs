using BeauPools;
using FieldDay.SharedState;
using System;

namespace Airborne
{
    public class MapVisualsPools : SharedStateComponent
    {
        [Serializable] public sealed class InteractableIconPool : SerializablePool<InteractableIcon> { }

        public InteractableIconPool InteractableIconPools;
    }

    // TODO: get data for object and populate InteractableIcon with it
}
