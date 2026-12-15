using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FieldDay;
using BeauUtil.Debugger;
using Airborne.Pollutants;
using FieldDay.SharedState;
using System;

namespace Airborne
{
    public class ScanaryState : SharedStateComponent
    {
        [NonSerialized] public int CurrTick;
        [NonSerialized] public int CurrRoomIndex;
        public SpriteRenderer Sprite;
    }

    public static class ScanaryUtility
    {
        public static void SetScanary(ScanaryState scanary, ScanaryVisualsConfig config, Simulator simulator)
        {
            Assert.NotNullOrDestroyed(simulator);
            Assert.True(scanary.CurrRoomIndex >= 0 && scanary.CurrRoomIndex < simulator.RoomConditions.Current.Length);

            ref PollutantLevels levels = ref simulator.RoomConditions.Current[scanary.CurrRoomIndex];
            for (int p = 0; p < simulator.PollutantTypeCount; p++) {
                if (levels[p] > 0) {
                    scanary.Sprite.sprite = config.ScanaryDead;
                    return;
                }
            }
            scanary.Sprite.sprite = config.ScanaryAlive;
        }
    }
}