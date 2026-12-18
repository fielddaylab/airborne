using System;
using System.Collections.Generic;
using Airborne.Building;
using Airborne.Inventory;
using Airborne.Pollutants;
using Airborne.Schedule;
using Airborne.Theory;
using BeauUtil;
using BeauUtil.Debugger;
using FieldDay;
using FieldDay.Assets;
using FieldDay.Debugging;
using FieldDay.Scenes;
using FieldDay.Scripting;
using FieldDay.SharedState;
using Leaf;
using ScriptableBake;
using UnityEngine;

namespace Airborne.Scenario {
    /// <summary>
    /// Description of scenario-specific data (i.e. pollutants, meter count)
    /// </summary>
    [SharedReadOnly]
    public sealed class BuildingScenario : SharedStateComponent, IBaked, IScenePreload {
        [AssetName(typeof(PollutantDefinition))] public StringHash32[] Pollutants;
        [Range(0, BuildingConsts.MaxMeters)] public int MaxMeters = 4;
        public TheoryQuestionType[] TheoryQuestions;
        public int RequiredSymptomObservationCount;

        [NonSerialized] public PollutantDefinition[] CachedPollutantAssets;

        IEnumerator<WorkSlicer.Result?> IScenePreload.Preload() {
            CachedPollutantAssets = new PollutantDefinition[Pollutants.Length];
            for(int i = 0; i < Pollutants.Length; i++) {
                CachedPollutantAssets[i] = Find.NamedAsset<PollutantDefinition>(Pollutants[i]);
            }
            return null;
        }

#if UNITY_EDITOR

        int IBaked.Order { get { return -10000; } }

        bool IBaked.Bake(BakeFlags flags, BakeContext context) {
            bool changed = false;
            if (Pollutants.Length > BuildingConsts.MaxPollutants) {
                Array.Resize(ref Pollutants, BuildingConsts.MaxPollutants);
                Log.Warn("[BuildingScenario] Scenario in '{0}' had too many pollutants assigned!", context.Scene.name);
                changed = true;
            }
            if (TheoryQuestions.Length > TheoryConsts.MaxQuestions) {
                Array.Resize(ref TheoryQuestions, TheoryConsts.MaxQuestions);
                Log.Warn("[BuildingScenario] Scenario in '{0}' had too many theory questions assigned!", context.Scene.name);
                changed = true;
            }

            return changed;
        }

#endif // UNITY_EDITOR
    }
}