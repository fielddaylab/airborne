using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FieldDay.SharedState;
using UnityEngine.UI;
using TMPro;

namespace Airborne
{
    public class Notebook : SharedStateComponent
    {
        [SerializeField] private Image HeaderIcon;
        [SerializeField] private TMP_Text HeaderText;
    }
}
