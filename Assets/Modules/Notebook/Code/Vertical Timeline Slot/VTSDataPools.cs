using BeauPools;
using BeauUtil;
using FieldDay;
using FieldDay.SharedState;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Airborne
{
    /// <summary>
    /// Maps page flags to data prefabs
    /// </summary>
    public class VTSDataPools : SharedStateComponent
    {
        [Serializable] public sealed class ResidentDataPool : SerializablePool<VTSResidentDataDisplay> { }
        [Serializable] public sealed class FeatureDataPool : SerializablePool<VTSFeatureDataDisplay> { }
        [Serializable] public sealed class MeterDataPool : SerializablePool<VTSMeterDataDisplay> { }

        public ResidentDataPool ResidentPool;
        public FeatureDataPool FeaturePool;
        public MeterDataPool MeterPool;
    }


    public static class VTSDataPoolsUtility
    {
        public static void ClearResidentPoolAllocs(VTSDataPools dataPools, Notebook notebook)
        {
            for (int i = 0; i < notebook.CurrResidentDataAllocations.Count; i++)
            {
                dataPools.ResidentPool.Free(notebook.CurrResidentDataAllocations[i]);
            }
            notebook.CurrResidentDataAllocations.Clear();
        }

        public static void ClearFeaturePoolAllocs(VTSDataPools dataPools, Notebook notebook)
        {
            for (int i = 0; i < notebook.CurrFeatureDataAllocations.Count; i++)
            {
                dataPools.FeaturePool.Free(notebook.CurrFeatureDataAllocations[i]);
            }
            notebook.CurrFeatureDataAllocations.Clear();
        }

        public static void ClearMeterPoolAllocs(VTSDataPools dataPools, Notebook notebook)
        {
            for (int i = 0; i < notebook.CurrMeterDataAllocations.Count; i++)
            {
                dataPools.MeterPool.Free(notebook.CurrMeterDataAllocations[i]);
            }
            notebook.CurrMeterDataAllocations.Clear();
        }

        public static void CreatePoolAllocs(VTSDataPools dataPools, Notebook notebook, PageCategoryId pageCategoryId)
        {
            switch (pageCategoryId)
            {
                case PageCategoryId.Resident:
                    for (int i = 0; i < notebook.VerticalTimeline.Slots.Length; i++)
                    {
                        notebook.CurrResidentDataAllocations.Add(dataPools.ResidentPool.Alloc());
                    }
                    break;
                case PageCategoryId.Feature:
                    for (int i = 0; i < notebook.VerticalTimeline.Slots.Length; i++)
                    {
                        notebook.CurrFeatureDataAllocations.Add(dataPools.FeaturePool.Alloc());
                    }
                    break;
                case PageCategoryId.Meter:
                    for (int i = 0; i < notebook.VerticalTimeline.Slots.Length; i++)
                    {
                        notebook.CurrMeterDataAllocations.Add(dataPools.MeterPool.Alloc());
                    }
                    break;
                default:
                    break;
            }


        }
    }
}
