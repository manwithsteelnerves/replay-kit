using UnityEngine;
using System.Collections;
using VoxelBusters.CoreLibrary.NativePlugins;
using VoxelBusters.CoreLibrary;

namespace VoxelBusters.ScreenRecorderKit.VideoRecorderCore
{
    public interface INativeVideoRecorderInterface : INativeFeatureInterface
    {
        #region Properties

        VideoRecorderSettings Settings { get; }

        #endregion

        #region Events

        event OnPrepareRecorderStateChangeInternalDelegate OnPrepareRecorderStateChange;

        event OnRecordingStateChangeInternalDelegate OnRecordingStateChange;

        event OnPreviewStateChangeInternalDelegate OnPreviewStateChange;

        event OnScreenControlsActionChangeInternalDelegate OnScreenControlsActionChange;

        #endregion

        #region Methods

        // Init
        void Initialise(CompletionCallback callback = null);

        // Query
        bool IsSupported();
        bool IsRecording();
        bool IsPreviewAvailable();
        bool IsCameraEnabled();

        // Actions
        void SetMicrophoneStatus(bool enable);
        void SetShowControls(bool show);

        void PrepareRecording();
        void StartRecording();
        void StopRecording();
        bool DiscardRecording();

        bool OpenPreview();
        string GetPreviewFilePath();
        void SavePreview(string filename, CompletionCallback callback);
        void SharePreview(string text = null, string subject = null);

        #endregion
    }
}