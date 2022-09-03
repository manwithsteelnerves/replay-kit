using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VoxelBusters.CoreLibrary;

namespace VoxelBusters.ScreenRecorderKit
{
    [RequireComponent(typeof(Camera))]
    public class CameraGifRecorder : GifRecorder
    {
        #region Fields

        private     Camera      m_camera;

        protected   float       m_timeSinceLastFrame;

        #endregion

        #region Static methods

        internal static CameraGifRecorder Create(Camera camera)
        {
            Assert.IsArgNotNull(camera, nameof(camera));

            return camera.gameObject.AddComponentIfNotFound<CameraGifRecorder>();
        }

        #endregion

        #region Base class implementation

        protected override void Init()
        {
            base.Init();

            // cache components
            m_camera    = GetComponent<Camera>();
        }

        public override bool CanRecord(out Error error)
        {
            if (!enabled)
            {
                error   = new Error("Camera is disabled.");
                return false;
            }
            return base.CanRecord(out error);
        }

        protected override float AspectRatio()
        {
            return m_camera.aspect;
        }

        protected override void OnStateChange(ScreenRecorderState state)
        {
            base.OnStateChange(state);

            if (state == ScreenRecorderState.Record)
            {
                // hack to capture frames since, camera was set to record mode
                m_timeSinceLastFrame    = Settings.TimePerFrame - Time.unscaledDeltaTime;
            }
        }

        #endregion

        #region Unity callback methods

        private void OnRenderImage(RenderTexture source, RenderTexture destination)
		{
            // in record mode, we need to capture the frame
			if (State == ScreenRecorderState.Record)
			{
			    m_timeSinceLastFrame       += Time.unscaledDeltaTime;
			    if (m_timeSinceLastFrame >= Settings.TimePerFrame)
			    {
				    m_timeSinceLastFrame   -= Settings.TimePerFrame;

				    // copy current frame data and add it to cache
				    var     rt  = GetOrCreateFrame();
				    Graphics.Blit(source, rt);
				    AddFrame(rt);
			    }
			}

			Graphics.Blit(source, destination);
		}

        #endregion
    }
}