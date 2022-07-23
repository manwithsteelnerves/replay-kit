using UnityEngine;
using System;
using System.Collections;
using VoxelBusters.CoreLibrary;
using VoxelBusters.CoreLibrary.NativePlugins;
using VoxelBusters.RecorderKit.ReplayKitCore;

namespace VoxelBusters.RecorderKit
{
    [IncludeInDocs]
    public class ReplayKitManager
    {
        #region Static properties

        public static bool IsInitialised { get; private set; }

        private static INativeReplayKitInterface NativeInterface { get; set; }

        #endregion

        #region Static events

        public static event EventCallback<ReplayKitInitialiseCompleteResult> DidInitialise;

        public static event EventCallback<ReplayKitRecordingStateChangeResult> DidRecordingStateChange;

        public static event EventCallback<ReplayKitPrepareRecordingStateChangeResult> DidPrepareRecordingStateChange;

        private static EventCallback<ReplayKitPreviewAvailableResult> m_onRecordingPreviewAvailable;

        private static EventCallback<ReplayKitPrepareRecordingCompleteResult> m_onPrepareRecordingFinished;

        #endregion

        #region Constructors

        static ReplayKitManager()
        { }

        #endregion

        #region Public Methods

        /// <summary>
        /// Initialise Replay Kit
        /// </summary>
        public static void Initialise()
        {
            if (!EnsureInterfaceIsSet()) return;

            if (IsInitialised)
            {
                var     result  = new ReplayKitInitialiseCompleteResult(state: ReplayKitInitialisationState.Success);
                DidInitialise?.Invoke(result, null);
                return;
            }
                
            NativeInterface.Initialise();
        }

        /// <summary>
        /// Check if Recording API is available on this platform
        /// </summary>
        /// <returns><c>true</c>, if recording API is available, <c>false</c> otherwise.</returns>
        public static bool IsRecordingAPIAvailable()
        {
            if (!EnsureInterfaceIsSet()) return false;

            return NativeInterface.IsRecordingAPIAvailable();
        }

        public static bool IsRecording()
        {
            if (!EnsureInterfaceIsSet()) return false;

            return NativeInterface.IsRecording();
        }

        public static bool IsPreviewAvailable()
        {
            if (!EnsureInterfaceIsSet()) return false;

            return NativeInterface.IsPreviewAvailable();
        }

        public static void SetMicrophoneStatus(bool enable)
        {
            if (!EnsureInterfaceIsSet()) return;

            NativeInterface.SetMicrophoneStatus(enable);
        }

        public static void PrepareRecording(EventCallback<ReplayKitPrepareRecordingCompleteResult> callback = null)
        {
            if (!EnsureInterfaceIsSet()) return;

            // store callback
            m_onPrepareRecordingFinished = callback;

            NativeInterface.PrepareRecording();
        }

        public static void StartRecording()
        {
            if (!EnsureInterfaceIsSet()) return;

            if (!IsInitialised)
            {
                Initialise();
            }

            NativeInterface.StartRecording();
        }

        public static void StopRecording(EventCallback<ReplayKitPreviewAvailableResult> callback = null)
        {
            if (!EnsureInterfaceIsSet()) return;

            // store callback
            m_onRecordingPreviewAvailable   = callback;

            // make the request
            NativeInterface.StopRecording();
        }

        public static bool Preview()
        {
            if (!EnsureInterfaceIsSet()) return false;

            return NativeInterface.Preview();
        }

        public static string GetPreviewFilePath()
        {
            if (!EnsureInterfaceIsSet()) return null;

            return NativeInterface.GetPreviewFilePath();
        }

        public static bool Discard()
        {
            if (!EnsureInterfaceIsSet()) return false;

            return NativeInterface.Discard();
        }

        public static void SavePreview(EventCallback<ReplayKitSavePreviewCompleteResult> callback)
        {
            if (!EnsureInterfaceIsSet()) return;

            NativeInterface.SavePreview(
                filename: null,
                onCompletion: (success, error) =>
                {
                    var     result  = success ? new ReplayKitSavePreviewCompleteResult() : null;
                    CallbackDispatcher.InvokeOnMainThread(callback, result, error);
                });
        }

        public static void SharePreview()
        {
            if (!EnsureInterfaceIsSet()) return;

            NativeInterface.SharePreview(null);
        }

        #endregion

        #region Private Methods

        private static void ShowRecordingUI()
        {
            if (!EnsureInterfaceIsSet()) return;

            NativeInterface.SetRecordingUIVisibility(true);
        }

        private static void HideRecordingUI()
        {
            if (!EnsureInterfaceIsSet()) return;

            NativeInterface.SetRecordingUIVisibility(false);
        }

        private static bool IsCameraEnabled()
        {
            if (!EnsureInterfaceIsSet()) return false;

            return NativeInterface.IsCameraEnabled();
        }

        #endregion

        #region Private static methods

        private static bool EnsureInterfaceIsSet()
        {
            if (NativeInterface == null)
            {
                // check whether we can create interface object
                var     settings        = RecorderKitSettings.Instance?.ReplayKitSettings;
                if (settings == null)
                {
                    DebugLogger.LogWarning("[ReplayKit] The requested operation could not be completed. And the reason is that ReplayKitSettings file is not found. Please configure the plugin in order to use the functionalities.");
                    return false;
                }
                else if (!settings.IsEnabled)
                {
                    DebugLogger.LogWarning("[ReplayKit] The requested operation could not be completed. And the reason is that the plugin is marked disabled. Please turn it ON in order to use the functionalities.");
                    return false;
                }

                // create interface object
                var     targetPackage   = RuntimeConfiguration.ReplayKit.GetPackageForPlatform(Application.platform);
                var     targetType      = ReflectionUtility.GetType(assemblyName: targetPackage.Assembly, typeName: targetPackage.NativeInterfaceType);
                var     interfaceGO     = new GameObject("ReplayKit");
                var     interfaceObj    = interfaceGO.AddComponent(targetType) as NativeReplayKitInterfaceBase;
                interfaceObj.Settings   = settings;
                UnityEngine.Object.DontDestroyOnLoad(interfaceGO);

                // store reference
                NativeInterface         = interfaceObj;

                // register for events
                NativeInterface.OnInitialiseComplete            += OnInitialiseComplete;
                NativeInterface.OnPrepareRecordingStateChange   += OnPrepareRecordingStateChange;
                NativeInterface.OnRecordingStateChange          += OnDidRecordingStateChange;
                NativeInterface.OnPreviewStateChange            += OnPreviewStateChange;
			    NativeInterface.OnRecordingUIActionChange       += OnDidRecordingUIActionChange;
            }
            return true;
        }

        private static void SendOnRecordingPreviewAvailable(ReplayKitPreviewAvailableResult result, Error error)
        {
            CallbackDispatcher.InvokeOnMainThread(m_onRecordingPreviewAvailable, result, error);
            m_onRecordingPreviewAvailable   = null;
        }

        private static void SendOnPrepareRecordingFinished(ReplayKitPrepareRecordingCompleteResult result, Error error)
        {
            CallbackDispatcher.InvokeOnMainThread(m_onPrepareRecordingFinished, result, error);
            m_onPrepareRecordingFinished    = null;
        }

        #endregion

        #region Event callback methods

        private static void OnInitialiseComplete(ReplayKitInitialisationState state, Error error)
        {
            // update state
            IsInitialised   = (state == ReplayKitInitialisationState.Success);

            // send event
            var     result  = new ReplayKitInitialiseCompleteResult(state: state);
            CallbackDispatcher.InvokeOnMainThread(DidInitialise, result, error);
        }

        private static void OnDidRecordingStateChange(ReplayKitRecordingState state, Error error)
        {
            // send event
            var     recordingResult     = new ReplayKitRecordingStateChangeResult(state: state);
            CallbackDispatcher.InvokeOnMainThread(DidRecordingStateChange, recordingResult, error);

            // additional actions specific to states
            if (state == ReplayKitRecordingState.Available)
            {
                var     previewResult   = new ReplayKitPreviewAvailableResult(path: GetPreviewFilePath());
                SendOnRecordingPreviewAvailable(previewResult, null);
            }
            else if (state == ReplayKitRecordingState.Failed)
            {
                SendOnRecordingPreviewAvailable(null, new Error("Failed while stopping video"));
            }
        }

        private static void OnPreviewStateChange(ReplayKitPreviewState state, Error error)
        { }

        private static void OnPrepareRecordingStateChange(ReplayKitPrepareRecordingState state, Error error)
        {
            var     stateChangeResult   = new ReplayKitPrepareRecordingStateChangeResult(state: state);
            CallbackDispatcher.InvokeOnMainThread(DidPrepareRecordingStateChange, stateChangeResult, null);

            if (state == ReplayKitPrepareRecordingState.Failed)
            {
                SendOnPrepareRecordingFinished(result: null, error: error);
            }
            else if (state == ReplayKitPrepareRecordingState.Finished)
            {
                var     recordingResult = new ReplayKitPrepareRecordingCompleteResult();
                SendOnPrepareRecordingFinished(result: recordingResult, error: null);
            }
        }

        private static void OnDidRecordingUIActionChange(ReplayKitRecordingUIAction action, Error error)
		{
            switch(action)
			{
				case ReplayKitRecordingUIAction.Started:
					StartRecording();
					break;

				case ReplayKitRecordingUIAction.Stopped:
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