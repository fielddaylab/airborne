using Airborne.Pollutants;
using FieldDay;
using FieldDay.UI.Widgets;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Airborne
{
    public class NotebookTab : MonoBehaviour
    {
        public TMP_Text Label;
        public Graphic Icon;
        public GuiButton ClickGroup;

        public GameObject TabContent;
    }
}