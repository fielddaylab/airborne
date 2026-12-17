using Airborne.Pollutants;
using BeauUtil;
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
        // keep this in parallel with FeatureType
        static public readonly StringHash32[] Type_Hashes = new StringHash32[] {
            StringHash32.CaseInsensitive("None"),
            StringHash32.CaseInsensitive("Furnace"),
            StringHash32.CaseInsensitive("Stove"),
            StringHash32.CaseInsensitive("Electricity"),
            StringHash32.CaseInsensitive("SprayCan"),
            StringHash32.CaseInsensitive("Mold"),
            StringHash32.CaseInsensitive("Cigar"),
            StringHash32.CaseInsensitive("Fan"),
            StringHash32.CaseInsensitive("Purifier"),
            StringHash32.CaseInsensitive("HeatPump"),
            StringHash32.CaseInsensitive("SinkCabinet"),
            StringHash32.CaseInsensitive("SmokeVent"),
            StringHash32.CaseInsensitive("Incense"),
            StringHash32.CaseInsensitive("ThreeDPrinter"),
            StringHash32.CaseInsensitive("FreshPaint"),
        };

        static public readonly StringHash32[] Type_Hashes_Script = new StringHash32[] {
            "None",
            "Furnace",
            "Stove",
            "Electricity",
            "SprayCan",
            "Mold",
            "Cigar",
            "Fan",
            "Purifier",
            "HeatPump",
            "SinkCabinet",
            "SmokeVent",
            "Incense",
            "ThreeDPrinter",
            "FreshPaint",
        };
    }

}
