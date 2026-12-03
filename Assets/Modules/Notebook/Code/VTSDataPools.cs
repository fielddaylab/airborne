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
        [Serializable] public sealed class ResidentDataPool : SerializablePool<VTSDataBase> { }
        [Serializable] public sealed class FeatureDataPool : SerializablePool<VTSDataBase> { }
        [Serializable] public sealed class MeterDataPool : SerializablePool<VTSDataBase> { }

        public ResidentDataPool ResidentPool;
        public FeatureDataPool FeaturePool;
        public MeterDataPool MeterPool;
    }


    public static class VTSDataPoolsUtility
    {
        public static void LookupPoolFromFlags(VTSDataPools pools, NotebookPageFlags flags, out SerializablePool<VTSDataBase> pool)
        {
            if ((flags & NotebookPageFlags.Resident) != 0)
            {
                pool = pools.ResidentPool;
            }
            else if ((flags & NotebookPageFlags.Feature) != 0)
            {
                pool = pools.FeaturePool;
            }
            else if ((flags & NotebookPageFlags.Meter) != 0)
            {
                pool = pools.MeterPool;
            }
            else
            {
                Debug.LogError("[VTSDataPools] No pool found with lookup of flags " + flags);
                pool = null;
            }
        }

        public static void ClearPoolAllocs(VTSDataPools dataPools, Notebook notebook)
        {
            SerializablePool<VTSDataBase> pool = null;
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
            SerializablePool<VTSDataBase> pool = null;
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
