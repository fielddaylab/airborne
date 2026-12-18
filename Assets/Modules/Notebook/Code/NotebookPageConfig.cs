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
        Meter,
        Pollutant,
        Theory,
        Goal,
        Items,
        Clues
    }

    public class NotebookPageConfig : MonoBehaviour
    {
        public PageCategoryId PageCategoryId;
        public NotebookPageFlags Flags;

        public GameObject Visuals;

        public string PrimaryHeader;
        public string SecondaryHeader;

        public CanvasGroup FilesGroup;
        public CanvasGroup WorldGroup;
    }
}
