using UnityEngine;
using System.Collections;

#if UNITY_IOS

namespace VoxelBusters.ReplayKit.Internal
{
    public class ReplayKitIOS : MonoBehaviour, INativeService
    {
        private INativeCallbackListener m_listener;

        #region INativeService implementation

        public void Initialise(INativeCallbackListener listener)
        {
            m_listener = listener;

            if (IsRecordingAPIAvailable())
            {
                m_listener.OnInitialiseSuccess();
            }
            else
            {
                m_listener.OnInitialiseFailed("Replay Kit API not available");
            }
        }

        public bool IsRecordingAPIAvailable()
        {
            return UnityEngine.Apple.ReplayKit.ReplayKit.APIAvailable;
        }

        public bool IsRecording()
        {
            return UnityEngine.Apple.ReplayKit.ReplayKit.isRecording;
        }

        public bool IsPreviewAvailable()
        {
            return UnityEngine.Apple.ReplayKit.ReplayKit.recordingAvailable;
        }

        public bool IsCameraEnabled()
        {
            return UnityEngine.Apple.ReplayKit.ReplayKit.cameraEnabled;
        }

        public void StartRecording(bool enableMicrophone)
        {
            bool status = UnityEngine.Apple.ReplayKit.ReplayKit.StartRecording(enableMicrophone);

            if(status == true)
            {
                m_listener.OnRecordingStarted();
            }
            else
            {
                m_listener.OnRecordingFailed(IsRecordingAPIAvailable() ? UnityEngine.Apple.ReplayKit.ReplayKit.lastError : "Recording API not available!");
            }
        }

        public void StopRecording()
        {
            bool status = UnityEngine.Apple.ReplayKit.ReplayKit.StopRecording();

            if (status == true)
            {
                m_listener.OnRecordingStopped();
                m_listener.OnRecordingAvailable();//This is required as in future we may have some video processing (Audio+Video Mux)
            }
            else
            {
                m_listener.OnRecordingFailed(IsRecordingAPIAvailable()? UnityEngine.Apple.ReplayKit.ReplayKit.lastError : "Recording API not available!");
            }
        }

        public bool Preview()
        {
            return UnityEngine.Apple.ReplayKit.ReplayKit.Preview();
        }

        public bool Discard()
        {
            return UnityEngine.Apple.ReplayKit.ReplayKit.Discard();
        }

        #endregion
    }
}
#endif