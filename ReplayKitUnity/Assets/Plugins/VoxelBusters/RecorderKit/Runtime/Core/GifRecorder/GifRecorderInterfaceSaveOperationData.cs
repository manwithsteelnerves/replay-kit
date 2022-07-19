using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace VoxelBusters.RecorderKit
{
    public class GifRecorderInterfaceSaveOperationData
    {
        #region Properties

        public string FileName { get; private set; }

        public float Progress { get; private set; }

        public int ProgressPercentage => Mathf.RoundToInt(Progress * 100);

        #endregion

        #region Constructors

        public GifRecorderInterfaceSaveOperationData(string fileName, float progress)
        {
            // set properties
            FileName    = fileName;
            Progress    = progress;
        }

        #endregion
    }
}