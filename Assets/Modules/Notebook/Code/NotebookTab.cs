using UnityEngine;
using Airborne.Pollutants;
using TMPro;
using UnityEngine.UI;
using FieldDay.UI.Widgets;
using System;

namespace Airborne
{
    public class NotebookTab : MonoBehaviour
    {
        public TMP_Text Label;
        //public Graphic Icon;

        public PageCategoryId CurrPage;
        public GuiButton ClickGroup;
        [NonSerialized]public GameObject ActiveIndicator;
    }
}