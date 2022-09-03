using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VoxelBusters.CoreLibrary;

namespace VoxelBusters.ScreenRecorderKit
{
    public class GifTexture : IEnumerable<Texture2D>
    {
        #region Fields

        private     Texture2D[]     m_frames;

        #endregion

        #region Properties

        public string Name { get; internal set; }

        public int Width { get; private set; }

        public int Height { get; private set; }

        public int FramesPerSecond { get; private set; }

        public int Repeat { get; private set; }

        public int Quality { get; private set; }

        public int TotalFrames => m_frames.Length;

        public string Path { get; internal set; }

        #endregion

        #region Constructors

        public GifTexture(Texture2D[] frames, int width,
            int height, int fps,
            int repeat, int quality)
        {
            Assert.IsNotNullOrEmpty(frames, nameof(frames));

            // set properties
            m_frames        = frames;
            Name            = null;
            Width           = width;
            Height          = height;
            FramesPerSecond = fps;
            Repeat          = repeat;
            Quality         = quality;
            Path            = null;
        }

        #endregion

        #region Public methods

        public Texture2D GetThumbnail() => m_frames[0];

        public Texture2D GetFrameAt(int index) => m_frames[index];

        #endregion

        #region IEnumerable methods

        public IEnumerator<Texture2D> GetEnumerator() => ((IEnumerable<Texture2D>)m_frames).GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        #endregion
    }
}