using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace VoxelBusters.RecorderKit
{
    public class ReplayKitRecordingStateChangeResult
    {
        #region Properties

        /// <summary>
        /// Contains the state value.
        /// </summary>
        public ReplayKitRecordingState State { get; private set; }

        #endregion

        #region Constructors

        public ReplayKitRecordingStateChangeResult(ReplayKitRecordingState state)
        {
            // set properties
            State       = state;
        }

        #endregion
    }
}