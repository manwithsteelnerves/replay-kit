using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VoxelBusters.CoreLibrary;
using VoxelBusters.ScreenRecorderKit.VideoRecorderCore;

namespace VoxelBusters.ScreenRecorderKit
{
    public class VideoRecorder : MonoBehaviour, IScreenRecorder
    {
        #region Fields

        private     ScreenRecorderState     m_state;

        private     CompletionCallback      m_prepareRecorderCallback;

        private     CompletionCallback      m_startRecordingCallback;

        private     CompletionCallback      m_stopRecordingCallback;

        private     SuccessCallback<VideoRecorderRecordingAvailableResult>  m_recordingAvailableCallback;

        #endregion

        #region Static properties

        public static string ErrorDomain { get; private set; } = "VideoRecorder";

        public static string Name
        {
            get
            {
                switch (Application.platform)
                {
                    case RuntimePlatform.Android:
                    case RuntimePlatform.IPhonePlayer:
                    case RuntimePlatform.tvOS:
                        return "ReplayKit";

                    default:
                        return "VideoRecorder";
                }
            }
        }

        private static Error InterfaceError { get; set; } = new Error(
            domain: ErrorDomain,
            code: ScreenRecorderErrorCode.kNativeInterfaceError,
            description: "Native interface not found.");

        private static Error UnsupportedFeatureError { get; set; } = new Error(
            domain: ErrorDomain,
            code: ScreenRecorderErrorCode.kNotSupported,
            description: "Not supported.");

        private static Error DiscardError { get; set; } = new Error(
            domain: ErrorDomain,
            code: ScreenRecorderErrorCode.kDiscardFailed,
            description: "Could not find any recordings to discard.");

        #endregion

        #region Properties

        private INativeVideoRecorderInterface NativeInterface { get; set; }

        public VideoRecorderSettings Settings { get; private set; }

        public bool IsInitialised { get; private set; }

        private VideoRecorderRuntimeSettings RuntimeSettings { get; set; }

        #endregion

        #region Create methods

        public static VideoRecorder Create(params VideoRecorderRuntimeSettingsOption[] runtimeOptions)
        {
            return Create(settings: null, runtimeSettings: runtimeOptions);
        }

        public static VideoRecorder Create(VideoRecorderSettings settings = null, params VideoRecorderRuntimeSettingsOption[] runtimeOptions)
        {
            return Create(settings: settings, runtimeSettings: runtimeOptions);
        }

        public static VideoRecorder Create(VideoRecorderSettings settings = null, VideoRecorderRuntimeSettings runtimeSettings = null)
        {
            var     recorder                = FindObjectOfType<VideoRecorder>();
            if (recorder == null)
            {
                // create recorder object
                recorder                    = new GameObject(Name).AddComponent<VideoRecorder>();
                recorder.Settings           = settings ?? ScreenRecorderKitSettings.Instance.VideoRecorderSettings;
                recorder.RuntimeSettings    = runtimeSettings ?? new VideoRecorderRuntimeSettings();

                DontDestroyOnLoad(recorder.gameObject);
            }
            return recorder;
        }

        #endregion

        #region IScreenRecorder implementation

        string IScreenRecorder.Name => Name;

        public ScreenRecorderState State
        {
            get => m_state;
            private set => m_state = value;
        }

        public bool CanRecord()
        {
            if (!EnsureInterfaceIsSet()) return false;

            return NativeInterface.IsSupported();
        }

        public bool IsRecording() => !EnsureInterfaceIsSet() && NativeInterface.IsRecording();

        public bool IsPausedOrRecording() => IsRecording() || (m_state == ScreenRecorderState.Pause);

        public void Prepare(CompletionCallback callback = null)
        {
            // Guard condition
            if (!EnsureInterfaceIsSet())
            {
                callback?.Invoke(success: false, error: InterfaceError);
                return;
            }
            else if (IsRecording())
            {
                var     alreadyRecordingError   = new Error(
                    domain: ErrorDomain,
                    code: ScreenRecorderErrorCode.kPrepareRecorderFailed,
                    description: "The recorder is busy.");
                callback?.Invoke(success: false, error: alreadyRecordingError);
                return;
            }

            // Cache values
            m_prepareRecorderCallback   = callback;

            // Initiate native request
            if (!IsInitialised)
            {
                NativeInterface.Initialise((initSuccess, initError) =>
                {
                    if (initSuccess)
                    {
                        IsInitialised   = true;

                        ApplyRuntimeSettings();
                        NativeInterface.PrepareRecording();
                    }
                    else
                    {
                        CallbackDispatcher.InvokeOnMainThread(callback, success: false, error: initError);
                    }
                });
            }
            else
            {
                ApplyRuntimeSettings();
                NativeInterface.PrepareRecording();
            }
        }

        public void StartRecording(CompletionCallback callback = null)
        {
            // Guard condition
            if (!EnsureInterfaceIsSet())
            {
                callback?.Invoke(success: false, error: InterfaceError);
                return;
            }

            // Cache callback reference
            m_startRecordingCallback    = callback;

            // Start native request
            if (IsPrepareRecorderPending())
            {
                Prepare(
                    callback: (prepareSuccess, prepareError) =>
                    {
                        if (prepareSuccess)
                        {
                            NativeInterface.StartRecording();
                        }
                        else
                        {
                            callback?.Invoke(success: false, error: prepareError);
                        }
                    });
            }
            else
            {
                NativeInterface.StartRecording();
            }
        }

        void IScreenRecorder.PauseRecording(CompletionCallback callback)
        {
            DebugLogger.LogWarning("[VideoRecoder] The requested feature is not supported.");

            callback?.Invoke(success: false, error: UnsupportedFeatureError);
        }

        public void StopRecording(CompletionCallback callback = null)
        {
            // Guard condition
            if (!EnsureInterfaceIsSet())
            {
                callback?.Invoke(success: false, error: InterfaceError);
                return;
            }

            // Cache callback reference
            m_stopRecordingCallback = callback;

            // Send native request
            NativeInterface.StopRecording();
        }

        void IScreenRecorder.StopRecording(bool flushMemory, CompletionCallback callback)
        {
            StopRecording(callback);
        }

        public void DiscardRecording(CompletionCallback callback = null)
        {
            // Guard condition
            if (!EnsureInterfaceIsSet())
            {
                callback?.Invoke(success: false, error: InterfaceError);
                return;
            }

            // Check request status
            bool    success = NativeInterface.DiscardRecording();
            var     error   = success ? null : DiscardError;
            callback?.Invoke(success: success, error: error);
        }

        public void SaveRecording(CompletionCallback<ScreenRecorderSaveRecordingResult> callback = null)
        {
            SaveRecording(fileName: null, callback: callback);
        }

        public void SaveRecording(string fileName, CompletionCallback<ScreenRecorderSaveRecordingResult> callback = null)
        {
            // Guard condition
            if (!EnsureInterfaceIsSet())
            {
                callback?.Invoke(result: null, error: InterfaceError);
                return;
            }

            // Native call
            NativeInterface.SavePreview(
                filename: fileName,
                callback: (success, error) =>
                {
                    //TODO
                    //CallbackDispatcher.InvokeOnMainThread(callback, success, error);
                });
        }

        void IScreenRecorder.SetOnRecordingAvailable(SuccessCallback<ScreenRecorderRecordingAvailableResult> callback)
        {
            // Forward call
            SetOnRecordingAvailable((result) => callback?.Invoke(result));
        }

        void IScreenRecorder.FlushMemory()
        {
            DebugLogger.LogWarning("[VideoRecorder] The requested feature is not supported.");
        }

        #endregion

        #region Additional methods

        public void SetOnRecordingAvailable(SuccessCallback<VideoRecorderRecordingAvailableResult> callback = null)
        {
            // Store reference
            m_recordingAvailableCallback    = callback;
        }
        
        public void SetMicrophoneStatus(bool value)
        {
            if (!EnsureInterfaceIsSet()) return;

            NativeInterface.SetMicrophoneStatus(value);
        }

        public bool IsRecordingAvailable()
        {
            if (!EnsureInterfaceIsSet()) return false;

            return NativeInterface.IsPreviewAvailable();
        }

        public string GetRecordingFilePath()
        {
            if (!EnsureInterfaceIsSet()) return null;

            return NativeInterface.GetPreviewFilePath();
        }

        public bool OpenRecording()
        {
            if (!EnsureInterfaceIsSet()) return false;

            return NativeInterface.OpenPreview();
        }

        public void ShareRecording(string text = null, string subject = null, CompletionCallback callback = null)
        {
            // Guard case
            if (!EnsureInterfaceIsSet())
            {
                callback?.Invoke(success: false, error: InterfaceError);
                return;
            }
            else if (IsRecording())
            {
                var     alreadyRecordingError   = new Error(
                    domain: ErrorDomain,
                    code: ScreenRecorderErrorCode.kShareFailed,
                    description: "The recorder is busy.");
                callback?.Invoke(success: false, error: alreadyRecordingError);
                return;
            }
            else if (!IsRecordingAvailable())
            {
                var     alreadyRecordingError   = new Error(
                    domain: ErrorDomain,
                    code: ScreenRecorderErrorCode.kShareFailed,
                    description: "Could not find recordings.");
                callback?.Invoke(success: false, error: alreadyRecordingError);
                return;
            }

            NativeInterface.SharePreview(text, subject);
        }

        #endregion

        #region UI methods

        internal void SetShowControls(bool value)
        {
            NativeInterface.SetShowControls(value);
        }

        internal bool IsCameraEnabled()
        {
            return NativeInterface.IsCameraEnabled();
        }

        #endregion

        #region Private methods

        private bool EnsureInterfaceIsSet()
        {
            if (NativeInterface == null)
            {
                // check whether we can create interface object
                if (Settings == null)
                {
                    DebugLogger.LogWarning("[VideoRecorder] The requested operation could not be completed. And the reason is that ScreenRecoderKitSettings file is not found. Please configure the plugin in order to use the functionalities.");
                    return false;
                }
                else if (!Settings.IsEnabled)
                {
                    DebugLogger.LogWarning("[VideoRecorder] The requested operation could not be completed. And the reason is that the plugin is marked disabled. Please turn it ON in order to use the functionalities.");
                    return false;
                }

                // create interface object
                var     targetPackage   = RuntimeConfiguration.VideoRecorder.GetPackageForPlatform(Application.platform);
                var     targetType      = ReflectionUtility.GetType(assemblyName: targetPackage.Assembly, typeName: targetPackage.NativeInterfaceType);
                var     interfaceObj    = gameObject.AddComponent(targetType) as NativeVideoRecorderInterfaceBase;
                interfaceObj.Settings   = Settings;
                DontDestroyOnLoad(gameObject);

                // store reference
                NativeInterface         = interfaceObj;

                // register for events
                NativeInterface.OnPrepareRecorderStateChange    += HandleOnPrepareRecorderStateChange;
                NativeInterface.OnRecordingStateChange          += HandleOnRecordingStateChange;
                NativeInterface.OnPreviewStateChange            += HandleOnPreviewStateChange;
			    NativeInterface.OnScreenControlsActionChange    += HandleOnScreenControlsActionChange;
            }
            return true;
        }

        private bool IsPrepareRecorderPending()
        {
            return (State == 0);
        }

        private void ApplyRuntimeSettings()
        {
            if (RuntimeSettings == null) return;

            // Set specified properties
            if (RuntimeSettings.EnableMicrophone != null)
            {
                SetMicrophoneStatus(value: RuntimeSettings.EnableMicrophone.Value);
            }
            if (RuntimeSettings.ShowControls != null)
            {
                SetShowControls(value: RuntimeSettings.ShowControls.Value);
            }
        }

        #endregion

        #region Handle callback methods

        private void SendPrepareRecorderCallback(bool success, Error error = null)
        {
            CallbackDispatcher.InvokeOnMainThread(m_prepareRecorderCallback, success, error);
            m_prepareRecorderCallback       = null;
        }

        private void SendStartRecordingCallback(bool success, Error error = null)
        {
            CallbackDispatcher.InvokeOnMainThread(m_startRecordingCallback, success, error);
            m_startRecordingCallback        = null;
        }

        private void SendStopRecordingCallback(bool success, Error error = null)
        {
            CallbackDispatcher.InvokeOnMainThread(m_stopRecordingCallback, success, error);
            m_stopRecordingCallback         = null;
        }

        private void SendRecordingAvailableCallback(VideoRecorderRecordingAvailableResult result)
        {
            CallbackDispatcher.InvokeOnMainThread(m_recordingAvailableCallback, result);
            m_recordingAvailableCallback    = null;
        }

        #endregion

        #region Event callback methods

        private void HandleOnPrepareRecorderStateChange(VideoRecorderPrepareRecorderState state, Error error)
        {
            if (state == VideoRecorderPrepareRecorderState.Finished)
            {
                SendPrepareRecorderCallback(success: true);
            }
            else if (state == VideoRecorderPrepareRecorderState.Failed)
            {
                SendPrepareRecorderCallback(success: false, error: error);
            }
        }

        private void HandleOnRecordingStateChange(VideoRecorderRecordingState state, Error error)
        {
            if (VideoRecorderRecordingState.Started == state)
            {
                State               = ScreenRecorderState.Record;

                SendStartRecordingCallback(success: true, error: null);
            }
            else if (VideoRecorderRecordingState.Stopped == state)
            {
                State               = ScreenRecorderState.Stop;

                SendStopRecordingCallback(success: true, error: null);
            }
            else if (VideoRecorderRecordingState.Available == state)
            {
                var     result      = new VideoRecorderRecordingAvailableResult(path: GetRecordingFilePath());
                SendRecordingAvailableCallback(result: result);
            }
            else if (VideoRecorderRecordingState.Failed == state)
            {
                State               = ScreenRecorderState.Stop;

                var     stopError   = new Error(
                    domain: ErrorDomain,
                    code: ScreenRecorderErrorCode.kRecordFailed,
                    description: "Failed while stopping video.");
                SendStopRecordingCallback(success: false, error: stopError);
            }
        }

        private void HandleOnPreviewStateChange(VideoRecorderPreviewState state, Error error)
        { }

        private void HandleOnScreenControlsActionChange(VideoRecorderScreenControlsAction action, Error error)
		{
            switch (action)
			{
				case VideoRecorderScreenControlsAction.Record:
					StartRecording();
					break;

				case VideoRecorderScreenControlsAction.Stop:
					StopRecording();
					break;

				default:
					Debug.LogError("Not implemented");
					break;
			}
		}

        #endregion
    }
}