using FieldDay.UI.Widgets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Airborne
{
    public class Toggle : MonoBehaviour
    {
        [SerializeField] private GuiButton Button;

        public Graphic BG;
        public Graphic Slider;

        private void Start()
        {
            Button.OnClick.AddListener(() => { Debug.Log("Toggle clicked"); });
        }
    }
}
