using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace VoxelBusters.ScreenRecorderKit
{
    public partial class ScreenRecorder
    {
        #region Create methods

        public static IScreenRecorder CreateGifRecorder(Camera camera = null)
        {
            return (camera == null)
                ? ScreenGifRecorder.Create() as GifRecorder
                : CameraGifRecorder.Create(camera);
        }

        #endregion
    }
}