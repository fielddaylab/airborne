using FieldDay.SharedState;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Airborne
{
    [Flags]
    public enum TheoryVisualUpdateFlags
    {
        None = 0,
        Pollutant = 1,
        Source = 1 << 1,
        Evidence = 1 << 2,
    }

    public class TheoryPage : SharedStateComponent
    {
        [NonSerialized] public TheoryVisualUpdateFlags UpdateFlags;

        public CanvasGroup EvidenceGroup;
    }
}
