using Airborne.Pollutants;
using BeauUtil;
using BeauUtil.Debugger;
using FieldDay.Scenes;
using FieldDay.UI;
using System;
using System.Collections.Generic;

namespace Airborne.Building {
    public sealed class ResidentAmbientCanvas : SharedPanel, IScenePreload {
        public ResidentAmbientCanvasBlock[] Blocks;
        [NonSerialized] public int BlocksUsed = 0;

        IEnumerator<WorkSlicer.Result?> IScenePreload.Preload() {
            foreach(var block in Blocks) {
                block.gameObject.SetActive(false);
            }
            return null;
        }
    }

    static public partial class ResidentDialogueUtility {
        /// <summary>
        /// Clears all currently allocated ambient canvas blocks.
        /// </summary>
        static public void ClearAllCanvasBlocks(ResidentAmbientCanvas canvas) {
            Assert.NotNullOrDestroyed(canvas);

            while(canvas.BlocksUsed > 0) {
                ClearCanvasBlock(canvas.Blocks[--canvas.BlocksUsed]);
            }
        }

        /// <summary>
        /// Allocates ambient canvas blocks for the given room.
        /// </summary>
        static public void AllocateCanvasBlocksForRoom(ResidentAmbientCanvas canvas, BuildingState buildingState, BuildingManifest manifest, int roomIndex) {
            Assert.NotNullOrDestroyed(canvas);
            Assert.NotNullOrDestroyed(buildingState);
            Assert.NotNullOrDestroyed(manifest);

            Assert.True(roomIndex >= 0 && roomIndex < manifest.Rooms.Length, "room index {0} out of bounds", roomIndex);
            Assert.True(canvas.BlocksUsed == 0, "Cannot call AllocateCanvasBlocksForRoom from non-empty canvas");

            RuntimeRoomState roomState = buildingState.Rooms[roomIndex];

            foreach(var residentIndex in roomState.Residents) {
                RuntimeResidentState resState = buildingState.Residents[residentIndex];
                RuntimeResidentDialogState resDialogState = buildingState.ResidentDialogues[residentIndex];
                Resident resInstance = manifest.Residents[residentIndex];

                bool needsBlock = resState.Symptom.Type != SymptomType.None || resDialogState.AmbientText.Length > 0;
                if (needsBlock) {
                    Assert.True(canvas.BlocksUsed <= canvas.Blocks.Length, "Out of resident blocks for the current room");

                    ResidentAmbientCanvasBlock canvasBlock = canvas.Blocks[canvas.BlocksUsed++];
                    PinCanvasBlockToResident(canvasBlock, resInstance);
                    PopulateCanvasBlock(canvasBlock, resDialogState.AmbientText, resState.Symptom);
                }
            }
        }
    }
}