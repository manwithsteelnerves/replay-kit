using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace VoxelBusters.ScreenRecorderKit
{
    public partial class ScreenRecorder
    {
        #region Create methods

        public static IScreenRecorder CreateVideoRecorder(VideoRecorderSettings settings = null, params VideoRecorderRuntimeSettingsOption[] options)
        {
            return VideoRecorder.Create(
                settings: settings,
                runtimeOptions: options);
        }

        #endregion
    }
}