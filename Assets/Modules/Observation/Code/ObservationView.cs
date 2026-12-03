using System;
using System.Collections.Generic;
using BeauUtil;
using FieldDay.Components;
using FieldDay.Scenes;
using FieldDay.UI.Widgets;
using UnityEngine;

namespace Airborne.Observation {
    public class ObservationView : BatchedComponent, IScenePreload {
        public GuiButton CloseButton;
        public GameObject EnabledView;
        public GameObject DisabledView;
        
        public IEnumerator<WorkSlicer.Result?> Preload() {
            CloseView();
            CloseButton.OnClick.AddListener(CloseView);
            return null;
        }
        
        public void OpenView() {
            // Enabled/Disabled should be set before this (ObservationUtility)
            gameObject.SetActive(true);
        }

        public void CloseView() {
            gameObject.SetActive(false);
        }
        
        public void SetEnabledView() {
            // todo: this will likely be more complicated with animation/sfx
            EnabledView.SetActive(true);
            DisabledView.SetActive(false);
        }
        
        public void SetDisabledView() {
            DisabledView.SetActive(true);
            EnabledView.SetActive(false);
        }
    }
}