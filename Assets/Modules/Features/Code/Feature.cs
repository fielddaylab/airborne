using Airborne.Pollutants;
using FieldDay.Assets;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Airborne.Features
{
    public readonly struct Feature
    {
        public const int MaxTypes = 16;
    }


    public enum FeatureType : byte
    {
        None,
        Furnace,
        Stove,
        Electricity,
        SprayCan,
        Mold,
        Cigar,
        Fan,
        Purifier,
        HeatPump,
        SinkCabinet,
        SmokeVent,
        Incense,
        ThreeDPrinter,
        FreshPaint
    }

    [Flags]
    public enum FeatureMask : uint
    {
        None = 0,
        Furnace = 1 << FeatureType.Furnace,
        Stove = 1 << FeatureType.Stove,
        Electricity = 1 << FeatureType.Electricity,
        SprayCan = 1 << FeatureType.SprayCan,
        Mold = 1 << FeatureType.Mold,
        Cigar = 1 << FeatureType.Cigar,
        Fan = 1 << FeatureType.Fan,
        Purifier = 1 << FeatureType.Purifier,
        HeatPump = 1 << FeatureType.HeatPump,
        SinkCabinet = 1 << FeatureType.SinkCabinet,
        SmokeVent = 1 << FeatureType.SmokeVent,
        Incense = 1 << FeatureType.Incense,
        ThreeDPrinter = 1 << FeatureType.ThreeDPrinter,
        FreshPaint = 1 << FeatureType.FreshPaint
    }

    static public class FeatureNames
    {

    }

}
