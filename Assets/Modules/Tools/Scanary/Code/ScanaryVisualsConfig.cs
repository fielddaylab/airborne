using FieldDay.Assets;
using FieldDay.SharedState;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Airborne
{
    [CreateAssetMenu(menuName = "Airborne/Scanary Visuals Config")]
    public class ScanaryVisualsConfig : GlobalAsset
    {
        public Sprite ScanaryAlive;
        public Sprite ScanaryDead;
    }
}