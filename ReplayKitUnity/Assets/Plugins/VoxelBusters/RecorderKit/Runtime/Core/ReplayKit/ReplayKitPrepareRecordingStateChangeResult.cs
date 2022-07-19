using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace VoxelBusters.RecorderKit
{
    public class ReplayKitPrepareRecordingStateChangeResult
    {
        #region Properties

        /// <summary>
        /// Contains the state value.
        /// </summary>
        public ReplayKitPrepareRecordingState State { get; private set; }

        #endregion

        #region Constructors

        public ReplayKitPrepareRecordingStateChangeResult(ReplayKitPrepareRecordingState state)
        {
            // set properties
            State       = state;
        }

        #endregion
    }
}