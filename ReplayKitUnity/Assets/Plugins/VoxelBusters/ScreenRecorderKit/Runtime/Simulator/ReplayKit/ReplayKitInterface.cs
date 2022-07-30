using UnityEngine;
using System.Collections;
using VoxelBusters.CoreLibrary;

namespace VoxelBusters.ScreenRecorderKit.ReplayKitCore.Simulator
{
	public class ReplayKitInterface : NativeReplayKitInterfaceBase
	{
        #region Fields

        private     bool    m_isRecording           = false;

        private     bool    m_isPreviewAvailable    = false;

        private     string  m_previewVideoFile      = "https://www.youtube.com/watch?v=aqz-KE-bpKQ";

        #endregion

        #region Base class implementation

        protected override bool GetIsAvailableInternal() => true;

        protected override void InitialiseInternal()
		{
            if (IsSupported())
            {
                SendInitialiseCompleteCallback(success: true);
            }
            else
            {
                SendInitialiseCompleteCallback(success: false, error: new Error("Replay kit API not available"));
            }
        }

        public override bool IsCameraEnabled()
        {
            return false;
        }

        public override bool IsPreviewAvailable()
        {
            return m_isPreviewAvailable;
        }

        public override bool IsRecording()
        {
            return m_isRecording;
        }

        public override bool IsSupported()
        {
            return true;
        }

        public override void SetMicrophoneStatus(bool enable)
        { }

        public override void SetShowControls(bool show)
        {
            DebugLogger.LogWarning("Not implemented on editor. Please check on device for the UI");
        }

        public override void PrepareRecording()
        {
            Debug.Log("Preparing for recording...");
            SendPrepareRecordingStateChangeCallback(ReplayKitPrepareRecorderState.Started);
            SendPrepareRecordingStateChangeCallback(ReplayKitPrepareRecorderState.Finished);
        }

        public override void StartRecording()
        {
            m_isRecording           = true;
            SendRecordingStateChangeCallback(ReplayKitRecordingState.Started);
        }

        public override void StopRecording()
        {
            m_isRecording           = false;
            SendRecordingStateChangeCallback(ReplayKitRecordingState.Stopped);
            m_isPreviewAvailable    = true;
            SendRecordingStateChangeCallback(ReplayKitRecordingState.Available);
        }

        public override bool OpenPreview()
        {
#if UNITY_EDITOR
            if(m_isPreviewAvailable)
            {
                Application.OpenURL(m_previewVideoFile);
                return true;
            }
            else
#endif
            {
                return false;
            }
        }

        public override bool DiscardRecording()
        {
            m_isPreviewAvailable    = false;
            return true;
        }

        public override string GetPreviewFilePath()
        {
            if (!m_isPreviewAvailable)
            {
                return null;
            }
            else
            {
                return m_previewVideoFile;
            }
        }

        protected override void SavePreviewInternal(string filename)
        {
            SendSavePreviewCompleteCallback(true, null);
        }

        public override void SharePreview(string text = null, string subject = null)
        {
            SendPreviewStateChangeCallback(ReplayKitPreviewState.Shared);
        }

        #endregion
    }
}