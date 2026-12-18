using Airborne.Observation;
using Airborne.Player;
using BeauUtil;
using BeauUtil.Debugger;
using FieldDay.Components;
using FieldDay.Scenes;
using FieldDay.Scripting;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Airborne.Building {
    [RequireComponent(typeof(Interactable), typeof(Observable))]
    public class MeterInstance : ScriptActorComponent, IScenePreload {
        [HideInInspector] public StringHash32 Id;
        [HideInInspector] public int Index;

        IEnumerator<WorkSlicer.Result?> IScenePreload.Preload() {
            var interactable = GetComponent<Interactable>();
            interactable.ContextComponent = this;
            interactable.PostInteract = CompleteInteractions;
            return null;
        }

        static private void CompleteInteractions(Interactable interactable, InteractVerb verb, StringHash32 contextId) {
            MeterInstance meter = (MeterInstance)interactable.ContextComponent;
            switch(verb) {
                case InteractVerb.Observe: {
                    ObservationUtility.OpenObservation(meter.GetComponent<Observable>());
                    break;
                }
            }
        }
    }

    static public partial class BuildingUtility {
        /// <summary>
        /// Allocates the meter at the given index.
        /// </summary>
        static public MeterInstance AllocateMeter(BuildingManifest manifest, int meterIndex, RuntimeMeterState meterState) {
            Assert.True(meterIndex >= 0 && meterIndex < manifest.Meters.Length, "Meter index {0} out of range", meterIndex);

            MeterInstance meter = manifest.Meters[meterIndex];
            Assert.True(meter.transform.parent == manifest.MeterPool, "Meter {0} has already been allocated!");

            meter.transform.SetParent(null, false);
            SnapObjectToPost(meter.transform, manifest, meterState.RoomIndex, meterState.PostIndex);
            // TODO: configure appearance
            meter.gameObject.SetActive(true);

            return meter;
        }

        /// <summary>
        /// Frees all MeterInstances back to the pool.
        /// </summary>
        static public void FreeAllMeters(BuildingManifest manifest) {
            for(int i = 0; i < manifest.Meters.Length; i++) {
                MeterInstance meter = manifest.Meters[i];
                meter.gameObject.SetActive(false);
                meter.transform.SetParent(manifest.MeterPool);
            }
        }
    }
}