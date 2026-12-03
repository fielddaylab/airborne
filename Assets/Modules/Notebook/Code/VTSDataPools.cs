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
    }
}
