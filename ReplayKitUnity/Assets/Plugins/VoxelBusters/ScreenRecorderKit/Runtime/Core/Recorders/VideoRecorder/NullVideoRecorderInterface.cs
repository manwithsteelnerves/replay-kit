using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VoxelBusters.CoreLibrary;
using VoxelBusters.CoreLibrary.NativePlugins;

namespace VoxelBusters.ScreenRecorderKit.VideoRecorderCore
{
    public class NullVideoRecorderInterface : NativeVideoRecorderInterfaceBase
    {
        #region Private static methods

        private static void LogNotSupported()
        {
            Diagnostics.LogNotSupported("VideoRecorder");
        }

        #endregion

        #region Base class implementation

        protected override bool GetIsAvailableInternal() => false;

        protected override void InitialiseInternal()
		{
            LogNotSupported();

            SendInitialiseCompleteCallback(success: false, error: new Error("Replay kit is not supported."));
        }

        public override bool IsCameraEnabled()
        {
            LogNotSupported();
            return false;
        }

        public override bool IsPreviewAvailable()
        {
            LogNotSupported();
            return false;
        }

        public override bool IsRecording()
        {
            LogNotSupported();
            return false;
        }

        public override bool IsSupported()
        {
            LogNotSupported();
            return false;
        }

        public override void SetMicrophoneStatus(bool enable)
        {
            LogNotSupported();
        }

        public override void SetShowControls(bool show)
        {
            LogNotSupported();
        }

        public override void PrepareRecording()
        {
            LogNotSupported();
            SendPrepareRecordingStateChangeCallback(VideoRecorderPrepareRecorderState.Failed, new Error("Not supported."));
        }

        public override void StartRecording()
        {
            LogNotSupported();
            SendRecordingStateChangeCallback(VideoRecorderRecordingState.Failed, new Error("Not supported."));
        }

        public override void StopRecording()
        {
            LogNotSupported();
        }

        public override bool OpenPreview()
        {
            LogNotSupported();
            return false;
        }

        public override bool DiscardRecording()
        {
            LogNotSupported();
            return false;
        }

        public override string GetPreviewFilePath()
        {
            LogNotSupported();
            return null;
        }

        protected override void SavePreviewInternal(string filename)
        {
            LogNotSupported();
            SendSavePreviewCompleteCallback(success: false, error: new Error("Not supported."));
        }

        public override void SharePreview(string text = null, string subject = null)
        {
            LogNotSupported();
        }

        #endregion
    }
}