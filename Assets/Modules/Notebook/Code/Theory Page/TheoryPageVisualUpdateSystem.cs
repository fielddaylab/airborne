using Airborne.Building;
using Airborne.Inventory;
using Airborne.Schedule;
using Airborne.Theory;
using FieldDay;
using FieldDay.Systems;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static BeauUtil.Batch;

namespace Airborne
{
    public class TheoryPageVisualUpdateSystem : SystemComponent
    {
        public override unsafe void RegisterSystems(ref SystemRegistrationTable ecs)
        {
            ecs.Register(&ProcessWork,
                new SysUpdate(GameLoopPhase.Update, 100),
                new SysPermissions()
                    .ReadShared<TheoryState>()
                    .ReadWriteShared<TheoryPage>()
            );
        }

        static private void ProcessWork(float deltaTime)
        {
            Find.State(out TheoryState theoryState);
            Find.State(out TheoryPage theoryPage);

            if (theoryPage.UpdateFlags == 0) { return; }

            if ((theoryPage.UpdateFlags & TheoryVisualUpdateFlags.Pollutant) != 0) {
                // refresh pollutant

                ReevaluateEvidenceSectionVisible(theoryState, theoryPage);
            }
            if ((theoryPage.UpdateFlags & TheoryVisualUpdateFlags.Source) != 0)
            {
                // refresh source

                ReevaluateEvidenceSectionVisible(theoryState, theoryPage);
            }
            if ((theoryPage.UpdateFlags & TheoryVisualUpdateFlags.Evidence) != 0)
            {
                // refresh evidence

            }

            // clear update flags
            theoryPage.UpdateFlags = 0;
        }

        private static void ReevaluateEvidenceSectionVisible(TheoryState theoryState, TheoryPage theoryPage)
        {
            bool isVisible = theoryState.SelectedPollutantIndex != -1 && theoryState.SelectedSourceIndex != -1;

            theoryPage.EvidenceGroup.alpha = isVisible ? 1 : 0;
            theoryPage.EvidenceGroup.blocksRaycasts = isVisible;
            theoryPage.EvidenceGroup.interactable = isVisible;
        }
    }
}
