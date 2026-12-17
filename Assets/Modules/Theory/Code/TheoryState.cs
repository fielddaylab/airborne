#if (UNITY_EDITOR && !IGNORE_UNITY_EDITOR) || DEVELOPMENT_BUILD
#define DEVELOPMENT
#endif // (UNITY_EDITOR && !IGNORE_UNITY_EDITOR) || DEVELOPMENT_BUILD

using Airborne.Building;
using Airborne.Inventory;
using Airborne.Schedule;
using BeauUtil;
using BeauUtil.Debugger;
using FieldDay;
using FieldDay.Collections;
using FieldDay.SharedState;
using System;

namespace Airborne.Theory {
    public sealed class TheoryState : SharedStateComponent {
        [NonSerialized] public int SelectedPollutantIndex = -1;
        [NonSerialized] public int SelectedSourceIndex = -1;

        [NonSerialized] public TheoryQuestionData[] TheoryQuestions;
        [NonSerialized] public byte ConfirmedTheoryQuestionsMask;

        [NonSerialized] public TheoryQuestionData[] SubmittedTheoryAnswers; // pending or checked (not empty)
        public int SelectedQuestionIndex;
    }
}