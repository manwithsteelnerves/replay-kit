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

        public static IScreenRecorder CreateReplayRecorder(VideoRecorderSettings settings = null, params VideoRecorderRuntimeSettingsOption[] options)
        {
            return VideoRecorder.Create(
                settings: settings,
                runtimeOptions: options);
        }

        #endregion
    }
}