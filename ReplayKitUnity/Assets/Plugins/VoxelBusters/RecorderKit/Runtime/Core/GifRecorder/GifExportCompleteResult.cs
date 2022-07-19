using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace VoxelBusters.RecorderKit
{
    public class GifExportCompleteResult
    {
        #region Properties

        public GifTexture Texture { get; private set; }

        public string Path { get; private set; }

        #endregion

        #region Constructors

        public GifExportCompleteResult(GifTexture texture, string path)
        {
            // set properties
            Texture     = texture;
            Path        = path;
        }

        #endregion
    }
}