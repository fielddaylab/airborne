using BeauUtil;
using FieldDay.Scenes;
using FieldDay.UI;
using FieldDay.UI.Widgets;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Airborne.Schedule {
    public sealed class PhaseChangePanel : SharedPanel, IScenePreload {
        public Canvas Canvas;
        public TMP_Text Header;
        public CanvasGroup Fader;

        IEnumerator<WorkSlicer.Result?> IScenePreload.Preload() {
            Canvas.enabled = false;
            Header.alpha = 0;
            Fader.alpha = 0;
            return null;
        }

        public override void Show() {
            Canvas.enabled = true;
            Header.alpha = 1;
            Fader.alpha = 1;
        }

        public override void Hide() {
            Canvas.enabled = false;
        }
    }
}