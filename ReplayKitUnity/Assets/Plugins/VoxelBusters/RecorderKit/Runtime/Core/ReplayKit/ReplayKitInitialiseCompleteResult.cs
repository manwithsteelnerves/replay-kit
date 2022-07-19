using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace VoxelBusters.RecorderKit
{
    public class ReplayKitInitialiseCompleteResult
    {
        #region Properties

        /// <summary>
        /// Contains the state value.
        /// </summary>
        public ReplayKitInitialisationState State { get; private set; }

        #endregion

        #region Constructors

        public ReplayKitInitialiseCompleteResult(ReplayKitInitialisationState state)
        {
            // set properties
            State       = state;
        }

        #endregion
    }
}