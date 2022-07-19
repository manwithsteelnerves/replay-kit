using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace VoxelBusters.RecorderKit
{
    public class GifPreviewStateChangeResult
    {
        #region Properties

        public GifPreviewState State { get; private set; }

        public GifTexture Texture { get; private set; }

        public string Path { get; private set; }

        #endregion

        #region Constructors

        public GifPreviewStateChangeResult(GifPreviewState state, GifTexture texture = null,
            string path = null)
        {
            // set properties
            State       = state;
            Texture     = texture;
            Path        = path;
        }

        #endregion
    }
}