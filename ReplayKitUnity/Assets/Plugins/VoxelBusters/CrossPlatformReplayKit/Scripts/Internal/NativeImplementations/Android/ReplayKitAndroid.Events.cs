using UnityEngine;
using System.Collections;
using VoxelBusters.ReplayKit.Common.Utility;

#if UNITY_ANDROID
namespace VoxelBusters.ReplayKit.Internal
{
	public partial class ReplayKitAndroid : MonoBehaviour, INativeService
	{

        public void OnReplayKitRecordingStarted(string message)
        {
            m_listener.OnRecordingStarted();
        }

        public void OnReplayKitRecordingStopped(string message)
        {
            m_listener.OnRecordingStopped();

            // This is required as in future we may have some video processing (Audio+Video Mux)
            m_listener.OnRecordingAvailable();
        }

        public void OnReplayKitRecordingFailed(string message)
        {
            m_listener.OnRecordingFailed(message);
        }

        public void OnReplayKitPreviewOpened(string message)
        {
            m_listener.OnPreviewOpened();
        }

        public void OnReplayKitPreviewClosed(string message)
        {
            m_listener.OnPreviewClosed();
        }

        public void OnReplayKitPreviewShared(string message)
        {
            m_listener.OnPreviewShared();
        }
	}
}
#endif