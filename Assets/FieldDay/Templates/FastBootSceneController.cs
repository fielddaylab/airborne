using BeauRoutine;
using BeauUtil;
using FieldDay.Debugging;
using FieldDay.Scenes;
using NativeUtils;
using System;
using System.Collections;
using UnityEngine;

namespace FieldDay.Templates {
    public class FastBootSceneController : SceneController {
        protected enum Phase {
            Loading,
            Ready,
            Run
        }

        public AudioSource BootAudio;
        public ActiveGroup WhenReady;
        public SceneReference NextScene;

        [NonSerialized] protected Phase m_CurrentPhase;
        
        protected virtual void Awake() {
            NativeInput.OnMouseDown += OnNativeClick;
            NativeInput.OnMouseUp += OnNativeClick;

            WhenReady.SetActive(false);
        }

        protected virtual void OnDestroy() {
            NativeInput.OnMouseDown -= OnNativeClick;
            NativeInput.OnMouseUp -= OnNativeClick;
        }

        #region Loading

        protected virtual void Loading() {
            Game.Scenes.QueueSceneFilePreload(NextScene);

            Routine.Start(this, LoadingSequence())
                .OnComplete(LoadingDone);
        }

        protected virtual IEnumerator LoadingSequence() {
            while(!Game.Scenes.AreQueuedSceneFilesReady()) {
                yield return null;
            }
        }

        private void LoadingDone() {
            m_CurrentPhase = Phase.Ready;
            Ready();
        }

        #endregion // Loading

        #region Ready

        protected virtual void Ready() {
            WhenReady.SetActive(true);
        }

        protected virtual IEnumerator ReadySequence() {
            return null;
        }

        #endregion // Ready

        #region Run

        protected virtual void Run() {
            if (BootAudio != null) {
                BootAudio.Play();
            }

            Routine.Start(this, RunSequence())
                .OnComplete(RunDone);
        }

        protected virtual IEnumerator RunSequence() {
            if (BootAudio != null) {
                yield return BootAudio.WaitToComplete();
            }
        }

        private void RunDone() {
            Game.Scenes.LoadMainScene(NextScene);
        }

        #endregion // Run

        #region Callbacks

        protected override void OnSceneReady() {
            Loading();
        }

        private void OnNativeClick(float normalizedX, float normalizedY) {
            if (GameLoop.IsPaused() || m_CurrentPhase != Phase.Ready) {
                return;
            }

            m_CurrentPhase = Phase.Run;
            Run();
        }

        #endregion // Callbacks
    }
}