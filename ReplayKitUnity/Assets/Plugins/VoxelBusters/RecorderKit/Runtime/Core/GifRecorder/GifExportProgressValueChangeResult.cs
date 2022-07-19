using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace VoxelBusters.RecorderKit
{
    public class GifExportProgressValueChangeResult
    {
        #region Properties

        public GifTexture Texture { get; private set; }

        public string Path { get; private set; }

        public float Progress { get; private set; }

        public int ProgressPercentage => Mathf.RoundToInt(Progress * 100);

        #endregion

        #region Constructors

        public GifExportProgressValueChangeResult(GifTexture texture, string path,
            float progress)
        {
            // set properties
            Texture     = texture;
            Path        = path;
            Progress    = progress;
        }

        #endregion
    }
}