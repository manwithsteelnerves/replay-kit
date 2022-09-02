#if UNITY_ANDROID
using UnityEngine;
using System.Collections;
using VoxelBusters.CoreLibrary;

namespace VoxelBusters.ScreenRecorderKit.VideoRecorderCore.Android
{
	public partial class ReplayKitInterface
    {
        public void OnReplayKitPrepareRecordingStarted(string message)
        {
            SendPrepareRecordingStateChangeCallback(VideoRecorderPrepareRecorderState.Started);
        }

        public void OnReplayKitPrepareRecordingFinished(string message)
        {
            SendPrepareRecordingStateChangeCallback(VideoRecorderPrepareRecorderState.Finished);
        }

        public void OnReplayKitPrepareRecordingFailed(string message)
        {
            SendPrepareRecordingStateChangeCallback(VideoRecorderPrepareRecorderState.Failed, new Error(message));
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
            SendRecordingStateChangeCallback(VideoRecorderRecordingState.Started);
        }

        public void OnReplayKitRecordingStopped(string message)
        {
            if (m_allowControllingAudio)
            {
                ResumeAudio();
            }
            SendRecordingStateChangeCallback(VideoRecorderRecordingState.Stopped);
        }

        public void OnReplayKitRecordingAvailable(string message)
        {
            // This is required as in future we may have some video processing (Audio+Video Mux)
            SendRecordingStateChangeCallback(VideoRecorderRecordingState.Available);
        }

        public void OnReplayKitRecordingFailed(string message)
        {
            if (m_allowControllingAudio)
                ResumeAudio();

            SendRecordingStateChangeCallback(VideoRecorderRecordingState.Failed, new Error(message));
        }

        public void OnReplayKitPreviewOpened(string message)
        {
            SendPreviewStateChangeCallback(VideoRecorderPreviewState.Opened);
        }

        public void OnReplayKitPreviewClosed(string message)
        {
            SendPreviewStateChangeCallback(VideoRecorderPreviewState.Closed);
        }

        public void OnReplayKitPreviewShared(string message)
        {
            SendPreviewStateChangeCallback(VideoRecorderPreviewState.Shared);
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