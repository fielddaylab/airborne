using Airborne.Player;
using BeauUtil;
using BeauUtil.Debugger;
using FieldDay.Components;
using FieldDay.Scripting;
using System;
using UnityEngine;

namespace Airborne.Building {
    [RequireComponent(typeof(Interactable))]
    public class MeterInstance : ScriptActorComponent {
        [HideInInspector] public int Index;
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