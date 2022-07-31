using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VoxelBusters.CoreLibrary;

namespace VoxelBusters.ScreenRecorderKit
{
    public interface IScreenRecorder
    {
        #region Properties

        string Name { get; }

        ScreenRecorderState State { get; }

        #endregion

        #region Methods

        bool CanRecord();

        bool IsRecording();

        bool IsPausedOrRecording();

        void Prepare(CompletionCallback callback = null, params ScreenRecorderOption[] prepareOptions);

        void StartRecording(CompletionCallback callback = null);

        void PauseRecording(CompletionCallback callback = null);

        void StopRecording(CompletionCallback callback = null);

        void DiscardRecording(CompletionCallback callback = null);

        void SaveRecording(string fileName = null, CompletionCallback callback = null);

        void SetOnRecordingAvailable(SuccessCallback<ScreenRecorderRecordingAvailableResult> callback = null);

        void FlushMemory();

        #endregion
    }
}