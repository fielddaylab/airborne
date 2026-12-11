using FieldDay.Assets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Airborne
{
    [CreateAssetMenu(menuName = "Airborne/Mitigation Results Visuals Config")]
    public class MitigationResultsVisualsConfig : GlobalAsset
    {
        public Sprite GoodStar;
        public Sprite EmptyStar;

        public Color ActiveColor;
        public Color InactiveColor;
    }
}