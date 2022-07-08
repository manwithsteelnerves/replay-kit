using UnityEngine;
using System;
using System.Collections;
using VoxelBusters.CoreLibrary;
using VoxelBusters.CoreLibrary.NativePlugins;

namespace VoxelBusters.ReplayKit
{
    [IncludeInDocs]
    public class ReplayKitManager
    {
        #region Constants

        private     const   string      kMainAssembly                   = "VoxelBusters.ReplayKit";

        private     const   string      kRootNamespace                  = "VoxelBusters.ReplayKit";

        #endregion

        #region Static fields

        private     static  NativeFeatureRuntimeConfiguration   s_runtimeConfiguration      = new NativeFeatureRuntimeConfiguration(
            packages: new NativeFeatureRuntimePackage[]
            {
                new NativeFeatureRuntimePackage(platform: RuntimePlatform.IPhonePlayer, assembly: $"{kMainAssembly}.iOSModule",     ns: $"{kRootNamespace}.iOS",        nativeInterfaceType: "ReplayKitInterface"),
                new NativeFeatureRuntimePackage(platform: RuntimePlatform.tvOS,         assembly: $"{kMainAssembly}.iOSModule",     ns: $"{kRootNamespace}.iOS",        nativeInterfaceType: "ReplayKitInterface"),
                new NativeFeatureRuntimePackage(platform: RuntimePlatform.Android,      assembly: $"{kMainAssembly}.AndroidModule", ns: $"{kRootNamespace}.Android",    nativeInterfaceType: "ReplayKitInterface"),
            },
            simulatorPackage: new NativeFeatureRuntimePackage(assembly: $"{kMainAssembly}.SimulatorModule", ns: $"{kRootNamespace}.Simulator",  nativeInterfaceType: "ReplayKitInterface"),
            fallbackPackage: new NativeFeatureRuntimePackage(assembly: kMainAssembly,                       ns: kRootNamespace,                 nativeInterfaceType: "NullReplayKitInterface" ));

        #endregion

        #region Static properties

        public static bool IsInitialised { get; private set; }

        private static INativeReplayKitInterface NativeInterface { get; set; }

        #endregion

        #region Static events

        public static event EventCallback<InitialiseCompleteResult> DidInitialise;

        public static event EventCallback<RecordingStateChangeResult> DidRecordingStateChange;

        public static event EventCallback<PrepareRecordingStateChangeResult> DidPrepareRecordingStateChange;

        private static EventCallback<RecordingPreviewAvailableResult> m_onRecordingPreviewAvailable;

        private static EventCallback<PrepareRecordingCompleteResult> m_onPrepareRecordingFinished;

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
            EnsureInterfaceIsSet();

            if (IsInitialised)
            {
                var     result  = new InitialiseCompleteResult(state: ReplayKitInitialisationState.Success);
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
            EnsureInterfaceIsSet();

            return NativeInterface.IsRecordingAPIAvailable();
        }

        public static bool IsRecording()
        {
            EnsureInterfaceIsSet();

            return NativeInterface.IsRecording();
        }

        public static bool IsPreviewAvailable()
        {
            EnsureInterfaceIsSet();

            return NativeInterface.IsPreviewAvailable();
        }

        public static void SetMicrophoneStatus(bool enable)
        {
            EnsureInterfaceIsSet();

            NativeInterface.SetMicrophoneStatus(enable);
        }

        [Obsolete("StartRecording(bool enableMicrophone) is deprecated. Please use SetMicrophoneStatus(bool enabled) for controlling microphone for recording and call StartRecording() instead.")]
        public static void StartRecording(bool enableMicrophone)
        {
            EnsureInterfaceIsSet();

            SetMicrophoneStatus(enableMicrophone);
            NativeInterface.StartRecording();
        }

        public static void PrepareRecording(EventCallback<PrepareRecordingCompleteResult> callback = null)
        {
            EnsureInterfaceIsSet();

            // store callback
            m_onPrepareRecordingFinished    = callback;

            NativeInterface.PrepareRecording();
        }

        public static void StartRecording()
        {
            EnsureInterfaceIsSet();

            if (!IsInitialised)
            {
                Initialise();
            }

            NativeInterface.StartRecording();
        }

        public static void StopRecording(EventCallback<RecordingPreviewAvailableResult> callback = null)
        {
            EnsureInterfaceIsSet();

            // store callback
            m_onRecordingPreviewAvailable   = callback;

            NativeInterface.StopRecording();
        }

        public static bool Preview()
        {
            EnsureInterfaceIsSet();

            return NativeInterface.Preview();
        }

        public static string GetPreviewFilePath()
        {
            EnsureInterfaceIsSet();

            return NativeInterface.GetPreviewFilePath();
        }

        public static bool Discard()
        {
            EnsureInterfaceIsSet();

            return NativeInterface.Discard();
        }

        public static void SavePreview(EventCallback<SavePreviewCompleteResult> callback)
        {
            EnsureInterfaceIsSet();

            NativeInterface.SavePreview(
                filename: null,
                onCompletion: (error) =>
                {
                    var     result  = (error != null) ? null : new SavePreviewCompleteResult();
                    CallbackDispatcher.InvokeOnMainThread(callback, result, error);
                });
        }

        public static void SharePreview()
        {
            EnsureInterfaceIsSet();

            NativeInterface.SharePreview(null);
        }

        #endregion

        #region Private Methods

        private static void ShowRecordingUI()
        {
            NativeInterface.SetRecordingUIVisibility(true);
        }

        private static void HideRecordingUI()
        {
            NativeInterface.SetRecordingUIVisibility(false);
        }

        private static bool IsCameraEnabled()
        {
            return NativeInterface.IsCameraEnabled();
        }

        #endregion

        #region Private static methods

        private static void EnsureInterfaceIsSet()
        {
            // check whether we can create interface object
            if ((ReplayKitSettings.Instance == null) || (NativeInterface != null)) return;

            // create interface object
            var     targetPackage   = s_runtimeConfiguration.GetPackageForPlatform(Application.platform);
            var     targetType      = ReflectionUtility.GetType(assemblyName: targetPackage.Assembly, typeName: targetPackage.NativeInterfaceType);
            var     interfaceGO     = new GameObject("ReplayKit");
            var     interfaceObj    = interfaceGO.AddComponent(targetType) as NativeReplayKitInterface;
            interfaceObj.Settings   = ReplayKitSettings.Instance;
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

        private static void SendOnRecordingPreviewAvailable(RecordingPreviewAvailableResult result, Error error)
        {
            CallbackDispatcher.InvokeOnMainThread(m_onRecordingPreviewAvailable, result, error);
            m_onRecordingPreviewAvailable   = null;
        }

        private static void SendOnPrepareRecordingFinished(PrepareRecordingCompleteResult result, Error error)
        {
            CallbackDispatcher.InvokeOnMainThread(m_onPrepareRecordingFinished, result, error);
            m_onPrepareRecordingFinished    = null;
        }

        #endregion

        #region Event callback methods

        private static void OnInitialiseComplete(ReplayKitInitialisationState state, Error error)
        {
            // send event
            var     result  = new InitialiseCompleteResult(state: state);
            CallbackDispatcher.InvokeOnMainThread(DidInitialise, result, error);
        }

        private static void OnDidRecordingStateChange(ReplayKitRecordingState state, Error error)
        {
            // send event
            var     recordingResult     = new RecordingStateChangeResult(state: state);
            CallbackDispatcher.InvokeOnMainThread(DidRecordingStateChange, recordingResult, error);

            // additional actions specific to states
            if (state == ReplayKitRecordingState.Available)
            {
                var     previewResult   = new RecordingPreviewAvailableResult(path: GetPreviewFilePath());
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
            var     stateChangeResult   = new PrepareRecordingStateChangeResult(state: state);
            DidPrepareRecordingStateChange?.Invoke(stateChangeResult, null);

            if (state == ReplayKitPrepareRecordingState.Failed)
            {
                SendOnPrepareRecordingFinished(result: null, error: error);
            }
            else if (state == ReplayKitPrepareRecordingState.Finished)
            {
                var     recordingResult = new PrepareRecordingCompleteResult();
                SendOnPrepareRecordingFinished(result: recordingResult, error: null);
            }
        }

        private static void OnDidRecordingUIActionChange(RecordingUIAction action, Error error)
		{
            switch(action)
			{
				case RecordingUIAction.Started:
					StartRecording();
					break;

				case RecordingUIAction.Stopped:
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