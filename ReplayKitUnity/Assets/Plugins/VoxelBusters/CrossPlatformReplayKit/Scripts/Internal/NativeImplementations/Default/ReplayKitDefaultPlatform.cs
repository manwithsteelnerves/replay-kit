using UnityEngine;
using System.Collections;

namespace VoxelBusters.ReplayKit.Internal
{
	public partial class ReplayKitDefaultPlatform : MonoBehaviour, INativeService
	{
		private const string kUnSupportedFeature = "Not supported on this platform";
		private INativeCallbackListener 		m_listener;

        #region INativeService implementation

        public void Initialise (INativeCallbackListener listener)
		{
			m_listener = listener;

            if (IsRecordingAPIAvailable())
            {
                m_listener.OnInitialiseSuccess();
            }
            else
            {
                m_listener.OnInitialiseFailed("Replay kit API not available");
            }
        }

        public bool IsCameraEnabled()
        {
            return false;
        }

        public bool IsPreviewAvailable()
        {
            return false;
        }

        public bool IsRecording()
        {
            return false;
        }

        public bool IsRecordingAPIAvailable()
        {
            return false;
        }


        public void StartRecording(bool enableMicrophone)
        {
            m_listener.OnRecordingFailed(kUnSupportedFeature);
        }

        public void StopRecording()
        {
            m_listener.OnRecordingFailed(kUnSupportedFeature);
        }

        public bool Preview()
        {
            return false;
        }

        public bool Discard()
        {
            return false;
        }

        #endregion
    }
}