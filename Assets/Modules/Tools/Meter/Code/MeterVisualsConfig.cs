using FieldDay.Assets;
using FieldDay.SharedState;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Airborne
{
    [CreateAssetMenu(menuName = "Airborne/Meter Visuals Config")]
    public class MeterVisualsConfig : GlobalAsset
    {
        public Sprite MeterEmpty;
        public Sprite MeterFilled;

        public Sprite UnknownMeterIcon;
    }
}
