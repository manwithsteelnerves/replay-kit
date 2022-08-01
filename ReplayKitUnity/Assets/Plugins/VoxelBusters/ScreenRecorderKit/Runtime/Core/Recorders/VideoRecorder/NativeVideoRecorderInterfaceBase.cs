using UnityEngine;
using System;
using VoxelBusters.CoreLibrary;
using VoxelBusters.CoreLibrary.NativePlugins;

namespace VoxelBusters.ScreenRecorderKit.ReplayKitCore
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

    /*
    {
		INativeService m_service;
        private bool m_enableMicrophone;
        private ReplayKitDelegates.SavePreviewCompleteCallback m_savePreviewCallback;

        private bool m_audioListenerStatus;
        private bool m_isInitialised;

        #region Query Methods

        public void Initialise()
        {
            m_isInitialised = true;
            m_service.Initialise(this);
        }

        public bool IsInitialised()
        {
            return m_isInitialised;
        }

        public bool IsRecordingAPIAvailable()
        {
			return m_service.IsRecordingAPIAvailable();
        }

        public bool IsCameraEnabled()
        {
			return m_service.IsCameraEnabled();
        }

        public bool IsRecording()
        {
            return m_service.IsRecording();
        }

        public bool IsMicrophoneEnabled()
        {
            return m_enableMicrophone;
        }

        public bool IsPreviewAvailable()
        {
            return m_service.IsPreviewAvailable();
        }

#endregion

#region Recording Operations

        public void SetMicrophoneStatus(bool enable)
        {
            m_enableMicrophone = enable;
            m_service.SetMicrophoneStatus(enable);
        }

        public void SetRecordingUIVisibility(bool visible)
        {
            m_service.SetRecordingUIVisibility(visible);
        }

        public void PrepareRecording()
        {
            m_service.PrepareRecording();
        }

        public void StartRecording()
        {
            m_service.StartRecording();
        }

        public void StopRecording()
        {
            m_service.StopRecording();
        }

        public bool Preview()
        {
            return m_service.Preview();
        }

        public string GetPreviewFilePath()
        {
            return m_service.GetPreviewFilePath();
        }

        public bool Discard()
        {
            return m_service.Discard();
        }

#endregion

#region Utility

        public void SavePreview(ReplayKitDelegates.SavePreviewCompleteCallback callback)
        {
            m_savePreviewCallback = callback;
            m_service.SavePreview();
        }

        public void SharePreview(string text = null, string subject = null)
        {
            m_service.SharePreview(text, subject);
        }

#endregion


#region Overriden Methods

        protected override void Init()
        {
            base.Init();

			// Not interested in non singleton instance
			if (instance != this)
                return;

#if (UNITY_ANDROID && !UNITY_EDITOR)
			m_service = this.gameObject.AddComponent<ReplayKitAndroid>();
#elif (UNITY_IOS && !UNITY_EDITOR)
            if(UnityShouldAutorotate() == 1)
            {
                m_service = this.gameObject.AddComponent<ReplayKitIOSNormalRecorder>();
            }
            else
            {
                m_service = this.gameObject.AddComponent<ReplayKitIOSCustomRecorder>();
            }
#else
			m_service = this.gameObject.AddComponent<ReplayKitDefaultPlatform>();
#endif
        }

#endregion

    } 
    */
}