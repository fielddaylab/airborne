using FieldDay;
using FieldDay.UI.Animation;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Airborne
{
    public class FaderController : MonoBehaviour
    {
        [SerializeField] private Graphic Fader;

        public void Show()
        {
            Fader.gameObject.SetActive(true);
        }

        public void Hide()
        {
            Fader.gameObject.SetActive(false);
        }
    }
}
