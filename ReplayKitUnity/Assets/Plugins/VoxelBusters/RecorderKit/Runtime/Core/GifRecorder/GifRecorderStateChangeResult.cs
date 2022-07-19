using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace VoxelBusters.RecorderKit
{
    public class GifRecorderStateChangeResult
    {
        #region Properties

        public GifRecorderState State { get; private set; }

        public GifRecorder Recorder { get; private set; }

        #endregion

        #region Constructors

        public GifRecorderStateChangeResult(GifRecorderState state, GifRecorder recorder)
        {
            // set properties
            State       = state;
            Recorder    = recorder;
        }

        #endregion
    }
}