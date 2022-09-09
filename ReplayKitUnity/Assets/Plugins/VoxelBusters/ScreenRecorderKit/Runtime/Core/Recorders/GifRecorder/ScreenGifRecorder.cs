using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VoxelBusters.CoreLibrary;

namespace VoxelBusters.ScreenRecorderKit
{
    public class ScreenGifRecorder : GifRecorder
    {
        #region Fields

        private    IEnumerator  m_recordCoroutine; 

        #endregion

        #region Static methods

        public static ScreenGifRecorder Create(GifRecorderSettings settings = null)
        {
            var     instance    = GameObjectUtility.CreateGameObjectWithComponent<ScreenGifRecorder>("ScreenGifRecorder");
            instance.Settings   = settings;
            DontDestroyOnLoad(instance.gameObject);

            return instance;
        }

        #endregion

        #region Base class implementation

        protected override void OnStateChange(ScreenRecorderState state)
        {
            base.OnStateChange(state);

            if (state == ScreenRecorderState.Record)
            {
                m_recordCoroutine   = RecordFramesCoroutine();
                StartCoroutine(m_recordCoroutine);
            }
            else
            {
                if (m_recordCoroutine != null)
                {
                    StopCoroutine(m_recordCoroutine);
                    m_recordCoroutine   = null;
                }
            }
        }

        protected override bool IsVirtualRecorder() => true;

        #endregion

        #region Private methods

        private IEnumerator RecordFramesCoroutine()
        {
            do
            {
                yield return new WaitForEndOfFrame();

                // Capture screen frame
                if (State == ScreenRecorderState.Record)
                {
			        UpdateFrameCaptureTimer(out bool canRecord);
			        if (canRecord)
                    {
                        var     newFrame    = GetOrCreateFrame();
                        ScreenCapture.CaptureScreenshotIntoRenderTexture(newFrame);
                        AddFrame(newFrame);
                    }
                }
            } while (true);
        }

        #endregion
    }
}