#if UNITY_IOS
using UnityEngine;
using System.Collections;
using VoxelBusters.CoreLibrary;

namespace VoxelBusters.ScreenRecorderKit.ReplayKitCore.iOS
{
	public partial class ReplayKitInterfaceBase
	{
        public void OnReplayKitPrepareRecordingStarted(string message)
        {
            SendPrepareRecordingStateChangeCallback(state: ReplayKitPrepareRecorderState.Started);
        }

        public void OnReplayKitPrepareRecordingFinished(string message)
        {
            SendPrepareRecordingStateChangeCallback(state: ReplayKitPrepareRecorderState.Finished);
        }

        public void OnReplayKitPrepareRecordingFailed(string message)
        {
            SendPrepareRecordingStateChangeCallback(state: ReplayKitPrepareRecorderState.Failed, new Error(message ?? "Unknown error."));
        }

        public void OnReplayKitRecordingStopped(string message)
        {
            SendRecordingStateChangeCallback(ReplayKitRecordingState.Stopped);
        }

        public void OnReplayKitRecordingStarted(string message)
        {
            SendRecordingStateChangeCallback(ReplayKitRecordingState.Started);
        }

        public void OnReplayKitSaveToGalleryFinished(string message)
        {
            bool    success = string.IsNullOrEmpty(message);
            SendSavePreviewCompleteCallback(success, success ? null : new Error(message));
        }

        public void OnReplayKitRecordingAvailable(string message)
        {
            SendRecordingStateChangeCallback(ReplayKitRecordingState.Available);
        }

        public void OnReplayKitRecordingFailed(string message)
        {
            SendRecordingStateChangeCallback(ReplayKitRecordingState.Failed, new Error(message ?? "Unknown error."));
        }

        public void OnReplayKitRecordingUIStartAction(string message)
        {
            SendScreenControlsActionChangeCallback(ReplayKitScreenControlsAction.Record);
        }

        public void OnReplayKitRecordingUIStopAction(string message)
        {
            SendScreenControlsActionChangeCallback(ReplayKitScreenControlsAction.Stop);
        }
    }
}
#endif