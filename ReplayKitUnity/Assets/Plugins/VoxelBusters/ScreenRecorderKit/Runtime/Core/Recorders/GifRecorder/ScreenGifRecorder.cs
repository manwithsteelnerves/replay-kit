using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace VoxelBusters.ScreenRecorderKit
{
    public class ScreenGifRecorder : GifRecorder
    {
        #region Fields

        private    IEnumerator  m_recordCoroutine; 

        #endregion

        #region Static methods

        internal static ScreenGifRecorder Create()
        {
            var     gameObject  = new GameObject("ScreenGifRecorder");
            DontDestroyOnLoad(gameObject);

            return gameObject.AddComponent<ScreenGifRecorder>();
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

                // check whether we are allowed to record
                if (State != ScreenRecorderState.Record)
                {
                    yield break;
                }

                // capture screen frame
                var     newFrame    = GetOrCreateFrame();
                ScreenCapture.CaptureScreenshotIntoRenderTexture(newFrame);
                AddFrame(newFrame);
            } while (true);
        }

        #endregion
    }
}