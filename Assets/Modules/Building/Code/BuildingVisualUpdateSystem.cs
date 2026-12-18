using BeauUtil;
using BeauUtil.Debugger;
using BeauUtil.Variants;
using FieldDay;
using FieldDay.Systems;

namespace Airborne.Building {
    public sealed class BuildingVisualUpdateSystem : SystemComponent {
        public override unsafe void RegisterSystems(ref SystemRegistrationTable ecs) {
            ecs.Register(&Execute,
                new SysUpdate(GameLoopPhase.LateUpdate, -900).AllowDuringLoad(),
                new SysPermissions()
                    .ReadWriteShared<BuildingState>()
                    .ReadShared<BuildingManifest>()
                    .Read<RoomInstance>()
                    .Read<ActionPost>()
                    .ReadWrite<Resident>()
                );
        }

        static private void Execute(float dt) {
            Find.State(out BuildingState building, out BuildingManifest manifest);

            if (building.PauseVisualUpdates) {
                return;
            }

            UpdateResidents(ref building.QueuedResidentVisualUpdates, building, manifest);
            UpdateFeatures(ref building.QueuedFeatureVisualUpdates, building, manifest);
            UpdatePassages(ref building.QueuedPassageVisualUpdates, building, manifest);
            UpdateItems(ref building.QueuedItemVisualUpdates, building, manifest);
            UpdateClues(ref building.QueuedClueVisualUpdates, building, manifest);
            // TODOD: UpdateMeters() needed?
        }

        static private void UpdateResidents(ref BitSet32 updateMask, BuildingState building, BuildingManifest manifest) {
            TruncateBits(ref updateMask, manifest.ResidentNames.Length);
            
            if (!updateMask) {
                return;
            }

            foreach (var index in updateMask) {
                RuntimeResidentState state = building.Residents[index];
                Resident instance = manifest.Residents[index];
                BuildingUtility.UpdateResidentVisuals(instance, state, manifest);
            }

            updateMask.Clear();
        }

        static private void UpdateFeatures(ref BitSet64 updateMask, BuildingState building, BuildingManifest manifest) {
            TruncateBits(ref updateMask, manifest.FeatureNames.Length);

            if (!updateMask) {
                return;
            }

            foreach (var index in updateMask) {
                bool featureState = building.EnabledFeatures[index];
                FeatureInstance instance = manifest.Features[index];
                BuildingUtility.UpdateFeatureVisuals(instance, featureState, manifest);
            }

            updateMask.Clear();
        }

        static private void UpdatePassages(ref BitSet32 updateMask, BuildingState building, BuildingManifest manifest) {
            TruncateBits(ref updateMask, manifest.PassageNames.Length);

            if (!updateMask) {
                return;
            }

            foreach (var index in updateMask) {
                bool passageState = building.EnabledPassages[index];
                PassageInstance instance = manifest.Passages[index];
                BuildingUtility.UpdatePassageVisuals(instance, passageState, manifest);
            }

            updateMask.Clear();
        }

        static private void UpdateItems(ref BitSet32 updateMask, BuildingState building, BuildingManifest manifest) {
            TruncateBits(ref updateMask, manifest.ItemNames.Length);

            if (!updateMask) {
                return;
            }

            foreach(var index in updateMask) {
                bool isEnabled = building.EnabledItems[index];
                RuntimeItemState state = building.Items[index];
                ItemInstance instance = manifest.Items[index];
                BuildingUtility.UpdateItemVisuals(instance, isEnabled, state, manifest);
            }

            updateMask.Clear();
        }

        static private void UpdateClues(ref BitSet32 updateMask, BuildingState building, BuildingManifest manifest) {
            TruncateBits(ref updateMask, manifest.ClueNames.Length);

            if (!updateMask) {
                return;
            }

            foreach (var index in updateMask) {
                bool isEnabled = building.EnabledClues[index];
                ClueInstance instance = manifest.Clues[index];
                BuildingUtility.UpdateClueVisuals(instance, isEnabled, manifest);
            }

            updateMask.Clear();
        }

        static private void TruncateBits(ref BitSet32 bits, int maxBits) {
            bits.Unpack(out uint val);
            val &= (1u << maxBits) - 1;
            bits.Overwrite(val);
        }

        static private void TruncateBits(ref BitSet64 bits, int maxBits) {
            bits.Unpack(out ulong val);
            val &= (1uL << maxBits) - 1;
            bits.Overwrite(val);
        }
    }
}