using BeauUtil;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Airborne
{
    [Flags]
    public enum NotebookPageFlags
    {
        None = 0,
        Timeline = 1,
        Resident = 1 << 1,
        Feature = 1 << 2,
        Meter = 1 << 3,
        Pollutant = 1 << 4,
        Theory = 1 << 5,
    }

    public struct NotebookHeader
    {
        public Sprite Sprite;
        public string PrimaryHeader;
        public string SecondaryHeader;
    }

    public enum PageCategoryId
    {
        None,
        Resident,
        Feature,
        Meter
    }

    public class NotebookPageConfig : MonoBehaviour
    {
        public PageCategoryId PageCategoryId;
        public NotebookPageFlags Flags;
    }
}
