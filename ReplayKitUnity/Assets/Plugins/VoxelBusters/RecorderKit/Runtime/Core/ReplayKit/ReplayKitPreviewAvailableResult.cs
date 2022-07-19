using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace VoxelBusters.RecorderKit
{
    public class ReplayKitPreviewAvailableResult
    {
        #region Properties

        /// <summary>
        /// String that describes the reason for the state, if any.
        /// </summary>
        public string Path { get; private set; }

        #endregion

        #region Constructors

        public ReplayKitPreviewAvailableResult(string path)
        {
            // set properties
            Path    = path;
        }

        #endregion
    }
}