using UnityEngine;
using System;
using VoxelBusters.CoreLibrary;
using VoxelBusters.CoreLibrary.NativePlugins;

namespace VoxelBusters.ScreenRecorderKit.VideoRecorderCore
{
    public abstract class NativeVideoRecorderInterfaceBase : MonoBehaviour, INativeVideoRecorderInterface
    {
        #region Fields

        private CompletionCallback m_initCallback;    

        private CompletionCallback m_savePreviewCallback;

        #endregion

        #region IDispose implementation

        public virtual void Dispose()
        { }

        #endregion

        #region INativeObject implementation

        public NativeObjectRef NativeObjectRef => GetNativeObjectRefInternal();

        public virtual IntPtr AddrOfNativeObject() => IntPtr.Zero;

        protected virtual NativeObjectRef GetNativeObjectRefInternal() => null;

        #endregion

        #region INativeFeatureInterface implementation

        public bool IsAvailable => GetIsAvailableInternal();

        protected abstract bool GetIsAvailableInternal();

        #endregion

        #region INativeReportingKitInterface implementation

        public VideoRecorderSettings Settings { get; internal set; }

        public event OnPrepareRecorderStateChangeInternalDelegate OnPrepareRecorderStateChange;

        public event OnRecordingStateChangeInternalDelegate OnRecordingStateChange;

        public event OnPreviewStateChangeInternalDelegate OnPreviewStateChange;

        public event OnScreenControlsActionChangeInternalDelegate OnScreenControlsActionChange;

        public void Initialise(CompletionCallback callback)
        {
            m_initCallback  = callback;

            InitialiseInternal();
        }

        protected abstract void InitialiseInternal();

        public abstract bool IsSupported();

        public abstract bool IsRecording();

        public abstract bool IsPreviewAvailable();

        public abstract bool IsCameraEnabled();

        public abstract void SetMicrophoneStatus(bool enable);

        public abstract void SetShowControls(bool show);

        public abstract void PrepareRecording();

        public abstract void StartRecording();

        public abstract void StopRecording();

        public abstract bool DiscardRecording();

        public abstract bool OpenPreview();

        public abstract string GetPreviewFilePath();

        public void SavePreview(string filename, CompletionCallback callback)
        {
            // cache callback
            m_savePreviewCallback   = callback;

            SavePreviewInternal(filename);
        }

        protected abstract void SavePreviewInternal(string filename);

        public abstract void SharePreview(string text = null, string subject = null);

        #endregion

        #region Event dispatch methods

        protected void SendInitialiseCompleteCallback(bool success, Error error = null)
        {
            m_initCallback?.Invoke(success, error);
        }

        protected void SendPrepareRecordingStateChangeCallback(VideoRecorderPrepareRecorderState state, Error error = null)
        {
            OnPrepareRecorderStateChange?.Invoke(state, error);
        }

        protected void SendRecordingStateChangeCallback(VideoRecorderRecordingState state, Error error = null)
        {
            OnRecordingStateChange?.Invoke(state, error);
        }

        protected void SendPreviewStateChangeCallback(VideoRecorderPreviewState state, Error error = null)
        {
            OnPreviewStateChange?.Invoke(state, error);
        }

        protected void SendScreenControlsActionChangeCallback(VideoRecorderScreenControlsAction action, Error error = null)
        {
            OnScreenControlsActionChange?.Invoke(action, error);
        }

        protected void SendSavePreviewCompleteCallback(bool success, Error error = null)
        {
            m_savePreviewCallback?.Invoke(success, error);
        }

        #endregion
    }
}