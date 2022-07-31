using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace VoxelBusters.ScreenRecorderKit
{
    public static class ScreenRecorder
    {
        #region Create methods

        public static IScreenRecorder CreateGifRecorder(Camera camera = null)
        {
            return (camera == null)
                ? ScreenGifRecorder.Create() as GifRecorder
                : CameraGifRecorder.Create(camera);
        }

        public static IScreenRecorder CreateReplayRecorder(ReplayKitSettings settings = null, params ReplayKitScreenRecorderRuntimeSettingsOption[] options)
        {
            return ReplayKitScreenRecorder.Create(
                settings: settings,
                runtimeOptions: options);
        }

        #endregion
    }
}