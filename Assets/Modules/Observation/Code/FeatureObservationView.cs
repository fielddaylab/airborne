using System;
using System.Collections.Generic;
using BeauUtil;
using FieldDay;
using FieldDay.Components;
using FieldDay.Scenes;
using FieldDay.UI.Widgets;
using UnityEngine;

namespace Airborne.Observation {
    public abstract class ObservationView : BatchedComponent, IScenePreload {
        public GuiButton CloseButton;
        
        [NonSerialized] public StringHash32 DataId;
        [NonSerialized] public PageCategoryId PageCategory;
        
        public IEnumerator<WorkSlicer.Result?> Preload() {
            CloseView();
            CloseButton.OnClick.AddListener(OnClose);
            return null;
        }
        
        public virtual void OpenView() {
            // Enabled/Disabled should be set before this (ObservationUtility)
            gameObject.SetActive(true);
        }
        
        public void CloseView() {
            gameObject.SetActive(false);
        }
        
        public void OnClose() {
            Find.State(out ObservationState obState);
            ObservationUtility.CloseObservation(obState);
            // CloseView() called in CloseObservation()
        }
    }
    
    public class FeatureObservationView : ObservationView {
        
        public GameObject EnabledView;
        public GameObject DisabledView;
        
        [NonSerialized] public int FeatureIndex = -1;
        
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