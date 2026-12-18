using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Airborne.Scenario;
using BeauUtil;
using BeauUtil.Debugger;
using FieldDay;
using FieldDay.Mathematics;
using FieldDay.Scripting;
using FieldDay.SharedState;
using ScriptableBake;
using TinyIL;
using Unity.IL2CPP.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Airborne.Building {
    /// <summary>
    /// Manifest of all rooms, residents, features, and passages.
    /// </summary>
    [SharedReadOnly]
    public sealed class BuildingManifest : SharedStateComponent, IBaked {
        [SerializeField, EditModeOnly] private MeterInstance m_MeterPrefab;
        
        [EditModeOnly] public Transform MeterPool;

        [HideInInspector] public RectExtents[] RoomBounds;

        [HideInInspector] public StringHash32[] RoomNames;
        [HideInInspector] public StringHash32[] ResidentNames;
        [HideInInspector] public StringHash32[] FeatureNames;
        [HideInInspector] public StringHash32[] PassageNames;
        [HideInInspector] public StringHash32[] ItemNames;
        [HideInInspector] public StringHash32[] ClueNames;
        [HideInInspector] public StringHash32[] MeterNames;

        [HideInInspector] public RoomInstance[] Rooms;
        [HideInInspector] public Resident[] Residents;
        [HideInInspector] public FeatureInstance[] Features;
        [HideInInspector] public PassageInstance[] Passages;
        [HideInInspector] public ItemInstance[] Items;
        [HideInInspector] public ClueInstance[] Clues;
        [HideInInspector] public MeterInstance[] Meters;

        // Hash of all name tables.
        // Will be used to validate save data and if content changed between saves.
        [HideInInspector] public uint NamesHash;

#if UNITY_EDITOR

        int IBaked.Order { get { return 1001; } }

        bool IBaked.Bake(BakeFlags flags, BakeContext context) {
            BuildNameTable(context.Scene, BuildingConsts.MaxRooms, out RoomNames, out Rooms, (a) => a.Id, (a, i) => a.Index = i);
            BuildNameTable(context.Scene, BuildingConsts.MaxResidents, out ResidentNames, out Residents, (a) => a.Id, (a, i) => a.Index = i);
            BuildNameTable(context.Scene, BuildingConsts.MaxFeatures, out FeatureNames, out Features, (a) => a.Id, (a, i) => a.Index = i);
            BuildNameTable(context.Scene, BuildingConsts.MaxPassages, out PassageNames, out Passages, (a) => a.Id, (a, i) => a.Index = i);
            BuildNameTable(context.Scene, BuildingConsts.MaxItems, out ItemNames, out Items, (a) => a.Id, (a, i) => a.Index = i);
            BuildNameTable(context.Scene, BuildingConsts.MaxClues, out ClueNames, out Clues, (a) => a.Id, (a, i) => a.Index = i);

            Assert.NotNullOrDestroyed(MeterPool);
            Assert.NotNullOrDestroyed(m_MeterPrefab);

            BuildingScenario scenario = Find.Any<BuildingScenario>();
            if (scenario != null) {
                Meters = new MeterInstance[scenario.MaxMeters];
                MeterNames = new StringHash32[BuildingConsts.MaxMeters];
                for (int i = 0; i < Meters.Length; i++) {
                    MeterInstance meter = Instantiate(m_MeterPrefab, MeterPool);
                    string meterName = "Meter." + i.ToString();
                    meter.Index = i;
                    meter.name = meterName;
                    meter.Id = meterName;
                    OverrideActorId(meter.GetComponent<ScriptActor>(), meterName);
                    Meters[i] = meter;
                    meter.gameObject.SetActive(false);
                    context.QueueAdditionalBake(meter.gameObject);
                    MeterNames[i] = meterName;
                }
            } else {
                Log.Error("[BuildingManifest] Could not find a 'BuildingScenario'");
                Meters = new MeterInstance[0];
            }

            m_MeterPrefab = null;

            RoomBounds = new RectExtents[Rooms.Length];
            for(int i = 0; i < Rooms.Length; i++) {
                RoomInstance room = Rooms[i];
                Rect boundsRect = default;

                boundsRect = Geom.BoundsToRect(CalculateChildBounds(room.gameObject, 1));

                RectExtents asExtents;
                asExtents.MinX = boundsRect.xMin;
                asExtents.MinY = boundsRect.yMin;
                asExtents.MaxX = boundsRect.xMax;
                asExtents.MaxY = boundsRect.yMax;

                RoomBounds[i] = asExtents;

                Log.Msg("[RoomInstance] Room '{0}' has world bounds {1}", name, boundsRect);
            }

            foreach (var passage in Passages) {
                if (passage.Source) {
                    passage.Source.PassageMask.Set(passage.Index);
                }
                if (passage.Target) {
                    passage.Target.PassageMask.Set(passage.Index);
                }
            }

            foreach (var feature in Features) {
                RoomInstance room = feature.GetComponentInParent<RoomInstance>();
                if (!room) {
                    Vector2 point = feature.transform.position;
                    int roomIndex = AABB.ComputeClosestIndex(RoomBounds, point.x, point.y);
                    room = Rooms[roomIndex];
                }

                feature.ParentRoom = room;
                if (room != null) {
                    room.FeatureMask.Set(feature.Index);
                }
            }

            foreach (var resident in Residents) {
                if (resident.transform.parent != null) {
                    Assert.Fail("Resident is not at root of hierarchy");
                }
            }

            uint hash = Unsafe.Hash32(RoomNames);
            hash = Unsafe.CombineHash32(hash, ResidentNames);
            hash = Unsafe.CombineHash32(hash, FeatureNames);
            hash = Unsafe.CombineHash32(hash, PassageNames);
            hash = Unsafe.CombineHash32(hash, ItemNames);
            hash = Unsafe.CombineHash32(hash, ClueNames);
            hash = Unsafe.CombineHash32(hash, MeterNames);

            NamesHash = hash;

            return true;
        }

        static private void BuildNameTable<T>(Scene scene, int maxCount, out StringHash32[] names, out T[] references, Func<T, StringHash32> idFunc, Action<T, int> indexHandler) where T : Component {
            List<T> components = new List<T>();
            scene.GetAllComponents<T>(true, components);
            components.Sort((a, b) => idFunc(a).CompareTo(idFunc(b)));

            if (components.Count > maxCount) {
                throw new BakeException("Too many elements of type '{0}' present - {1} vs max {2}", typeof(T).FullName, components.Count, maxCount);
            }

            references = components.ToArray();

            if (indexHandler != null) {
                for(int i = 0; i < references.Length; i++) {
                    indexHandler(references[i], i);
                }
            }

            names = new StringHash32[references.Length];
            for(int i = 0; i < names.Length; i++) {
                names[i] = idFunc(references[i]);
            }
        }

        static private Bounds CalculateRecursiveBounds(GameObject go, float padding) {
            Bounds b = CalculateRecursiveBounds(go);
            b.Expand(padding);
            return b;
        }

        static private Bounds CalculateChildBounds(GameObject go, float padding) {
            Bounds b = CalculateChildBounds(go);
            b.Expand(padding);
            return b;
        }

        static private Bounds CalculateRecursiveBounds(GameObject go) {
            Bounds b = ComputeGameObjectBounds(go);
            foreach (Transform child in go.transform) {
                b.Encapsulate(CalculateRecursiveBounds(child.gameObject));
            }
            return b;
        }

        static private Bounds CalculateChildBounds(GameObject go) {
            Bounds b = ComputeGameObjectBounds(go);
            foreach (Transform child in go.transform) {
                b.Encapsulate(ComputeGameObjectBounds(child.gameObject));
            }
            return b;
        }

        [IntrinsicIL("ldarg.0; call [arg go]::CalculateBounds(); ret")]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static private Bounds ComputeGameObjectBounds(GameObject go) {
            throw new NotImplementedException();
        }

        [IntrinsicIL("ldarg.0; ldarg.1; stfld [arg actor]::m_Id; ret;")]
        static private void OverrideActorId(ScriptActor actor, SerializedHash32 hash) {

        }

#endif // UNITY_EDITOR
    }

    public struct BuildingManifestCounts {
        public int RoomCount;
        public int ResidentCount;
        public int FeatureCount;
        public int PassageCount;
        public int ItemCount;
        public int ClueCount;
    }

    static public partial class BuildingLookup {
        #region Counts

        static public BuildingManifestCounts CountObjects(BuildingManifest manifest) {
            BuildingManifestCounts counts;
            counts.RoomCount = manifest.Rooms.Length;
            counts.ResidentCount = manifest.Residents.Length;
            counts.FeatureCount = manifest.Features.Length;
            counts.PassageCount = manifest.Passages.Length;
            counts.ItemCount = manifest.Items.Length;
            counts.ClueCount = manifest.Clues.Length;
            return counts;
        }

        #endregion // Counts

        #region Room Name Resolution

        static public int GetRoomIndex(BuildingManifest manifest, StringHash32 roomName) {
            Assert.NotNullOrDestroyed(manifest);
            int index = ArrayUtils.IndexOf(manifest.RoomNames, roomName);
            Assert.True(index >= 0, "Room '{0}' not present", roomName);
            return index;
        }

        static public StringHash32 GetRoomId(BuildingManifest manifest, int roomIndex) {
            Assert.NotNullOrDestroyed(manifest);
            Assert.True(roomIndex >= 0 && roomIndex < manifest.RoomNames.Length, "Room index {0} is out of range");
            return manifest.RoomNames[roomIndex];
        }

        static public RoomInstance GetRoomInstance(BuildingManifest manifest, int roomIndex) {
            Assert.NotNullOrDestroyed(manifest);
            Assert.True(roomIndex >= 0 && roomIndex < manifest.RoomNames.Length, "Room index {0} is out of range");
            return manifest.Rooms[roomIndex];
        }

        #endregion // Room Name Resolution

        #region Resident Name Resolution

        static public int GetResidentIndex(BuildingManifest manifest, StringHash32 residentName) {
            Assert.NotNullOrDestroyed(manifest);
            int index = ArrayUtils.IndexOf(manifest.ResidentNames, residentName);
            Assert.True(index >= 0, "Resident '{0}' not present", residentName);
            return index;
        }

        static public StringHash32 GetResidentId(BuildingManifest manifest, int residentIndex) {
            Assert.NotNullOrDestroyed(manifest);
            Assert.True(residentIndex >= 0 && residentIndex < manifest.ResidentNames.Length, "Resident index {0} is out of range");
            return manifest.ResidentNames[residentIndex];
        }

        static public Resident GetResidentInstance(BuildingManifest manifest, int residentIndex) {
            Assert.NotNullOrDestroyed(manifest);
            Assert.True(residentIndex >= 0 && residentIndex < manifest.ResidentNames.Length, "Resident index {0} is out of range");
            return manifest.Residents[residentIndex];
        }

        #endregion // Resident Name Resolution

        #region Feature Name Resolution

        static public int GetFeatureIndex(BuildingManifest manifest, StringHash32 featureName) {
            Assert.NotNullOrDestroyed(manifest);
            int index = ArrayUtils.IndexOf(manifest.FeatureNames, featureName);
            Assert.True(index >= 0, "Feature '{0}' not present", featureName);
            return index;
        }

        static public StringHash32 GetFeatureId(BuildingManifest manifest, int featureIndex) {
            Assert.NotNullOrDestroyed(manifest);
            Assert.True(featureIndex >= 0 && featureIndex < manifest.FeatureNames.Length, "Feature index {0} is out of range");
            return manifest.FeatureNames[featureIndex];
        }

        static public FeatureInstance GetFeatureInstance(BuildingManifest manifest, int featureIndex) {
            Assert.NotNullOrDestroyed(manifest);
            Assert.True(featureIndex >= 0 && featureIndex < manifest.FeatureNames.Length, "Feature index {0} is out of range");
            return manifest.Features[featureIndex];
        }

        #endregion // Feature Name Resolution

        #region Passage Name Resolution

        static public int GetPassageIndex(BuildingManifest manifest, StringHash32 passageName) {
            Assert.NotNullOrDestroyed(manifest);
            int index = ArrayUtils.IndexOf(manifest.PassageNames, passageName);
            Assert.True(index >= 0, "Passage '{0}' not present", passageName);
            return index;
        }

        static public StringHash32 GetPassageId(BuildingManifest manifest, int passageIndex) {
            Assert.NotNullOrDestroyed(manifest);
            Assert.True(passageIndex >= 0 && passageIndex < manifest.PassageNames.Length, "Passage index {0} is out of range");
            return manifest.PassageNames[passageIndex];
        }

        static public PassageInstance GetPassageInstance(BuildingManifest manifest, int passageIndex) {
            Assert.NotNullOrDestroyed(manifest);
            Assert.True(passageIndex >= 0 && passageIndex < manifest.PassageNames.Length, "Passage index {0} is out of range");
            return manifest.Passages[passageIndex];
        }

        #endregion // Passage Name Resolution

        #region Item Name Resolution

        static public int GetItemIndex(BuildingManifest manifest, StringHash32 itemName) {
            Assert.NotNullOrDestroyed(manifest);
            int index = ArrayUtils.IndexOf(manifest.ItemNames, itemName);
            Assert.True(index >= 0, "Item '{0}' not present", itemName);
            return index;
        }

        static public StringHash32 GetItemId(BuildingManifest manifest, int itemIndex) {
            Assert.NotNullOrDestroyed(manifest);
            Assert.True(itemIndex >= 0 && itemIndex < manifest.ItemNames.Length, "Item index {0} is out of range");
            return manifest.ItemNames[itemIndex];
        }

        static public ItemInstance GetItemInstance(BuildingManifest manifest, int itemIndex) {
            Assert.NotNullOrDestroyed(manifest);
            Assert.True(itemIndex >= 0 && itemIndex < manifest.ItemNames.Length, "Item index {0} is out of range");
            return manifest.Items[itemIndex];
        }

        #endregion // Item Name Resolution

        #region Clue Name Resolution

        static public int GetClueIndex(BuildingManifest manifest, StringHash32 clueName) {
            Assert.NotNullOrDestroyed(manifest);
            int index = ArrayUtils.IndexOf(manifest.ClueNames, clueName);
            Assert.True(index >= 0, "Clue '{0}' not present", clueName);
            return index;
        }

        static public StringHash32 GetClueId(BuildingManifest manifest, int clueIndex) {
            Assert.NotNullOrDestroyed(manifest);
            Assert.True(clueIndex >= 0 && clueIndex < manifest.ClueNames.Length, "Clue index {0} is out of range");
            return manifest.ClueNames[clueIndex];
        }

        static public ClueInstance GetClueInstance(BuildingManifest manifest, int clueIndex) {
            Assert.NotNullOrDestroyed(manifest);
            Assert.True(clueIndex >= 0 && clueIndex < manifest.ClueNames.Length, "Clue index {0} is out of range");
            return manifest.Clues[clueIndex];
        }

        #endregion // Clue Name Resolution

        #region Meter Name Resolution

        static public int GetMeterIndex(BuildingManifest manifest, StringHash32 meterName)
        {
            Assert.NotNullOrDestroyed(manifest);
            int index = ArrayUtils.IndexOf(manifest.MeterNames, meterName);
            Assert.True(index >= 0, "Meter '{0}' not present", meterName);
            return index;
        }

        static public StringHash32 GetMeterId(BuildingManifest manifest, int meterIndex)
        {
            Assert.NotNullOrDestroyed(manifest);
            Assert.True(meterIndex >= 0 && meterIndex < manifest.MeterNames.Length, "Passage index {0} is out of range");
            return manifest.MeterNames[meterIndex];
        }

        static public MeterInstance GetMeterInstance(BuildingManifest manifest, int meterIndex)
        {
            Assert.NotNullOrDestroyed(manifest);
            Assert.True(meterIndex >= 0 && meterIndex < manifest.MeterNames.Length, "Passage index {0} is out of range");
            return manifest.Meters[meterIndex];
        }

        #endregion // Passage Name Resolution

        #region Room Boundaries

        /// <summary>
        /// Returns the index of the room containing the given point.
        /// </summary>
        static public int GetRoomIndexContainingPoint(BuildingManifest manifest, Vector2 point) {
            Assert.NotNullOrDestroyed(manifest);
            return AABB.ComputeContainingIndex(manifest.RoomBounds, point.x, point.y);
        }

        /// <summary>
        /// Returns the index of the room closest to the given point.
        /// </summary>
        static public int GetRoomIndexClosestToPoint(BuildingManifest manifest, Vector2 point) {
            Assert.NotNullOrDestroyed(manifest);
            return AABB.ComputeClosestIndex(manifest.RoomBounds, point.x, point.y);
        }

        #endregion // Room Boundaries
    }
}