using FieldDay.Assets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Airborne
{
    [CreateAssetMenu(menuName = "Airborne/Notebook UI Config")]
    public class NotebookUiConfig : GlobalAsset
    {
        public Sprite ToggleOn;
        public Sprite ToggleOff;

        public Color TheoryQuestionDefaultColor;
        public Color TheoryQuestionSubmittedColor;
        public Color TheoryEvidenceSlotDefaultColor;
        public Color TheoryEvidenceSlotSubmittedColor;
    }
}