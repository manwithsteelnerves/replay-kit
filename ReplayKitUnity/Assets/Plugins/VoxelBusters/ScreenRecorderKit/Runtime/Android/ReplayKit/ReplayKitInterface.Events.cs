#if UNITY_ANDROID
using UnityEngine;
using System.Collections;
using VoxelBusters.CoreLibrary;

namespace VoxelBusters.ScreenRecorderKit.ReplayKitCore.Android
{
	public partial class ReplayKitInterface
    {
        public void OnReplayKitPrepareRecordingStarted(string message)
        {
            SendPrepareRecordingStateChangeCallback(ReplayKitPrepareRecorderState.Started);
        }

        public void OnReplayKitPrepareRecordingFinished(string message)
        {
            SendPrepareRecordingStateChangeCallback(ReplayKitPrepareRecorderState.Finished);
        }

        public void OnReplayKitPrepareRecordingFailed(string message)
        {
            SendPrepareRecordingStateChangeCallback(ReplayKitPrepareRecorderState.Failed, new Error(message));
        }

        public void OnReplayKitInitialiseSuccess(string message)
        {
            SendInitialiseCompleteCallback(success: true);
        }

        public void OnReplayKitInitialiseFailed(string message)
        {
            SendInitialiseCompleteCallback(success: false, error: new Error(message));
        }

        public void OnReplayKitRecordingStarted(string message)
        {
            if (m_allowControllingAudio)
            {
                ResumeAudio();
            }
            SendRecordingStateChangeCallback(ReplayKitRecordingState.Started);
        }

        public void OnReplayKitRecordingStopped(string message)
        {
            if (m_allowControllingAudio)
            {
                ResumeAudio();
            }
            SendRecordingStateChangeCallback(ReplayKitRecordingState.Stopped);
        }

        public void OnReplayKitRecordingAvailable(string message)
        {
            // This is required as in future we may have some video processing (Audio+Video Mux)
            SendRecordingStateChangeCallback(ReplayKitRecordingState.Available);
        }

        public void OnReplayKitRecordingFailed(string message)
        {
            if (m_allowControllingAudio)
                ResumeAudio();

            SendRecordingStateChangeCallback(ReplayKitRecordingState.Failed, new Error(message));
        }

        public void OnReplayKitPreviewOpened(string message)
        {
            SendPreviewStateChangeCallback(ReplayKitPreviewState.Opened);
        }

        public void OnReplayKitPreviewClosed(string message)
        {
            SendPreviewStateChangeCallback(ReplayKitPreviewState.Closed);
        }

        public void OnReplayKitPreviewShared(string message)
        {
            SendPreviewStateChangeCallback(ReplayKitPreviewState.Shared);
        }

        public void OnReplayKitPreviewSaveSuccess(string message)
        {
            SendSavePreviewCompleteCallback(success: true);
        }

        public void OnReplayKitPreviewSaveFailed(string message)
        {
            //PREVIEW_UNAVAILABLE
            //PERMISSION_UNAVAILABLE
            SendSavePreviewCompleteCallback(success: false, error: new Error(message));
        }
    }
}
#endif