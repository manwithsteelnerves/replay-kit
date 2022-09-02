#if UNITY_IOS
using UnityEngine;
using System.Collections;
using VoxelBusters.CoreLibrary;

namespace VoxelBusters.ScreenRecorderKit.VideoRecorderCore.iOS
{
	public partial class ReplayKitInterfaceBase
	{
        public void OnReplayKitPrepareRecordingStarted(string message)
        {
            SendPrepareRecordingStateChangeCallback(state: VideoRecorderPrepareRecorderState.Started);
        }

        public void OnReplayKitPrepareRecordingFinished(string message)
        {
            SendPrepareRecordingStateChangeCallback(state: VideoRecorderPrepareRecorderState.Finished);
        }

        public void OnReplayKitPrepareRecordingFailed(string message)
        {
            SendPrepareRecordingStateChangeCallback(state: VideoRecorderPrepareRecorderState.Failed, new Error(message ?? "Unknown error."));
        }

        public void OnReplayKitRecordingStopped(string message)
        {
            SendRecordingStateChangeCallback(VideoRecorderRecordingState.Stopped);
        }

        public void OnReplayKitRecordingStarted(string message)
        {
            SendRecordingStateChangeCallback(VideoRecorderRecordingState.Started);
        }

        public void OnReplayKitSaveToGalleryFinished(string message)
        {
            bool    success = string.IsNullOrEmpty(message);
            SendSavePreviewCompleteCallback(success, success ? null : new Error(message));
        }

        public void OnReplayKitRecordingAvailable(string message)
        {
            SendRecordingStateChangeCallback(VideoRecorderRecordingState.Available);
        }

        public void OnReplayKitRecordingFailed(string message)
        {
            SendRecordingStateChangeCallback(VideoRecorderRecordingState.Failed, new Error(message ?? "Unknown error."));
        }

        public void OnReplayKitRecordingUIStartAction(string message)
        {
            SendScreenControlsActionChangeCallback(VideoRecorderScreenControlsAction.Record);
        }

        public void OnReplayKitRecordingUIStopAction(string message)
        {
            SendScreenControlsActionChangeCallback(VideoRecorderScreenControlsAction.Stop);
        }
    }
}
#endif