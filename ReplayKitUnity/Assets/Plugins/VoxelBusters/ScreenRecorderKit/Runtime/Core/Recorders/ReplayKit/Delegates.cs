using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VoxelBusters.CoreLibrary;

namespace VoxelBusters.ScreenRecorderKit.ReplayKitCore
{
    public delegate void OnPrepareRecorderStateChangeInternalDelegate(ReplayKitPrepareRecorderState state, Error error);

    public delegate void OnRecordingStateChangeInternalDelegate(ReplayKitRecordingState state, Error error);

    public delegate void OnPreviewStateChangeInternalDelegate(ReplayKitPreviewState state, Error error);

    public delegate void OnScreenControlsActionChangeInternalDelegate(ReplayKitScreenControlsAction action, Error error);
}