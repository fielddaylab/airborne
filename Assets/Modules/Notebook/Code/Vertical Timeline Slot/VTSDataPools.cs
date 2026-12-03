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
        [Serializable] public sealed class ResidentDataPool : SerializablePool<VTSDataDisplayBase> { }
        [Serializable] public sealed class FeatureDataPool : SerializablePool<VTSDataDisplayBase> { }
        [Serializable] public sealed class MeterDataPool : SerializablePool<VTSDataDisplayBase> { }

        public ResidentDataPool ResidentPool;
        public FeatureDataPool FeaturePool;
        public MeterDataPool MeterPool;
    }


    public static class VTSDataPoolsUtility
    {
        public static void LookupPoolFromCategory(VTSDataPools pools, PageCategoryId category, out SerializablePool<VTSDataDisplayBase> pool)
        {
            if (category == PageCategoryId.Resident)
            {
                pool = pools.ResidentPool;
            }
            else if (category == PageCategoryId.Feature)
            {
                pool = pools.FeaturePool;
            }
            else if (category == PageCategoryId.Meter)
            {
                pool = pools.MeterPool;
            }
            else
            {
                Debug.LogError("[VTSDataPools] No pool found with lookup of flags " + category);
                pool = null;
            }
        }

        public static void ClearPoolAllocs(VTSDataPools dataPools, Notebook notebook)
        {
            SerializablePool<VTSDataDisplayBase> pool = null;
            switch (notebook.CurrCategoryId)
            {
                case PageCategoryId.Resident:
                    pool = dataPools.ResidentPool;
                    break;
                case PageCategoryId.Feature:
                    pool = dataPools.FeaturePool;
                    break;
                case PageCategoryId.Meter:
                    pool = dataPools.MeterPool;
                    break;
                default:
                    break;
            }

            for (int i = 0; i < notebook.CurrDataAllocations.Count; i++)
            {
                pool.Free(notebook.CurrDataAllocations[i]);
            }
            notebook.CurrDataAllocations.Clear();
        }

        public static void CreatePoolAllocs(VTSDataPools dataPools, Notebook notebook, PageCategoryId pageCategoryId)
        {
            SerializablePool<VTSDataDisplayBase> pool = null;
            switch (pageCategoryId)
            {
                case PageCategoryId.Resident:
                    pool = dataPools.ResidentPool;
                    break;
                case PageCategoryId.Feature:
                    pool = dataPools.FeaturePool;
                    break;
                case PageCategoryId.Meter:
                    pool = dataPools.MeterPool;
                    break;
                default:
                    break;
            }

            for (int i = 0; i < notebook.VerticalTimeline.Slots.Length; i++)
            {
                notebook.CurrDataAllocations.Add(pool.Alloc());
            }
        }
    }
}
