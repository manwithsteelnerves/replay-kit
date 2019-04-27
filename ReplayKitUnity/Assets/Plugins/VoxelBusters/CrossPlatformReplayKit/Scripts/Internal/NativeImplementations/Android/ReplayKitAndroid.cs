using UnityEngine;
using System.Collections;

#if UNITY_ANDROID
namespace VoxelBusters.ReplayKit.Internal
{
	public partial class ReplayKitAndroid : MonoBehaviour, INativeService
	{

		private INativeCallbackListener 		m_listener;

		#region Constructors

		public ReplayKitAndroid()
		{
			AndroidJavaClass _class = new AndroidJavaClass(Native.Class.NAME);
			Plugin = _class.CallStatic<AndroidJavaObject>("getInstance");
		}

        #endregion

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
            return Plugin.Call<bool>(Native.Methods.IS_RECORDING_API_AVAILABLE); ;
        }

        public bool IsRecording()
        {
            return Plugin.Call<bool>(Native.Methods.IS_RECORDING); ;
        }

        public bool IsPreviewAvailable()
        {
            return Plugin.Call<bool>(Native.Methods.IS_PREVIEW_AVAILABLE); ;
        }

        public bool IsCameraEnabled()
        {
            return Plugin.Call<bool>(Native.Methods.IS_CAMERA_ENABLED);
        }

        public void StartRecording(bool enableMicrophone)
        {
            ReplayKitSettings.AndroidSettings androidSettings = ReplayKitSettings.Instance.Android;
            // Setting enableMicrophone to true always as we need microphone for recording the audio always on android
            Plugin.Call(Native.Methods.START_RECORDING, true, (int)androidSettings.VideoMaxQuality,  androidSettings.CustomBitrateSetting.AllowCustomBitrates ? androidSettings.CustomBitrateSetting.BitrateFactor : -1f, androidSettings.UseExternalStorageForRecording);
        }

        public void StopRecording()
        {
            Plugin.Call(Native.Methods.STOP_RECORDING);
        }

        public bool Preview()
        {
            return Plugin.Call<bool>(Native.Methods.PREVIEW_RECORDING);
        }

        public bool Discard()
        {
            return Plugin.Call<bool>(Native.Methods.DISCARD_RECORDING);
        }

        #endregion
    }
}
#endif