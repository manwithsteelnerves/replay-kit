using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VoxelBusters.CoreLibrary;

namespace VoxelBusters.ScreenRecorderKit.VideoRecorderCore
{
    public delegate void OnPrepareRecorderStateChangeInternalDelegate(VideoRecorderPrepareRecorderState state, Error error);

    public delegate void OnRecordingStateChangeInternalDelegate(VideoRecorderRecordingState state, Error error);

    public delegate void OnPreviewStateChangeInternalDelegate(VideoRecorderPreviewState state, Error error);

    public delegate void OnScreenControlsActionChangeInternalDelegate(VideoRecorderScreenControlsAction action, Error error);
}