using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace VoxelBusters.RecorderKit
{
    public class ReplayKitRecordingUIActionChangeResult
    {
        #region Properties

        /// <summary>
        /// Contains the state value.
        /// </summary>
        public ReplayKitRecordingUIAction Action { get; private set; }

        #endregion

        #region Constructors

        public ReplayKitRecordingUIActionChangeResult(ReplayKitRecordingUIAction action)
        {
            // set properties
            Action      = action;
        }

        #endregion
    }
}