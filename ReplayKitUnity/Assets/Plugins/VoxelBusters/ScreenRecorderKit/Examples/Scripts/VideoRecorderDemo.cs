using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using VoxelBusters.CoreLibrary;
using VoxelBusters.ScreenRecorderKit;

namespace VoxelBusters.ScreenRecorderKit.Demo
{
    public class VideoRecorderDemo : MonoBehaviour
    {
        #region Fields

        [SerializeField]
        private     Text                m_statusText    = null;

        [SerializeField]
        private     Image               m_canvasBg;

        private     VideoRecorder       m_recorder;

        #endregion

        #region Unity Life Cycle

        private void Awake()
        {
            // Create instance
            m_recorder  = VideoRecorder.Create();


            var recorder = ScreenRecorderBuilder.CreateGifRecorder()
                .Build();
            recorder.StartRecording();
            SurrogateCoroutine.Invoke(() => StopGif(recorder), 5f);
            StartCoroutine(ChangeCanvasColor());
        }

        private IEnumerator ChangeCanvasColor()
        {
            while (true)
            {
                yield return new WaitForSeconds(.2f);
                m_canvasBg.color = Random.ColorHSV();
            }
        }

        private void StopGif(IScreenRecorder recorder)
        {
            recorder.StopRecording((stopStatus, stopError) =>
            {
                Debug.Log($"Stop status: {stopStatus} error: {stopError}");
                recorder.SaveRecording((saveStatus, saveError) =>
                {
                    Debug.Log($"Save path: {saveStatus?.Path} error: {saveError}");
                });
            });
        }

        #endregion

        #region Query

        public void IsRecordingAPIAvailable()
        {
            bool isAvailable = m_recorder.CanRecord();
            SetStatus($"Recording API Available: {isAvailable}");
        }

        public void IsRecording()
        {
            bool isRecording = m_recorder.IsRecording();
            SetStatus($"Is currently recording: {isRecording}");
        }

        public void IsPreviewAvailable()
        {
            bool isRecordingAvailable = m_recorder.IsRecordingAvailable();
            SetStatus($"Is recording available: {isRecordingAvailable}");
        }

        public void GetPreviewFilePath()
        {
            string filePath = m_recorder.GetRecordingFilePath();
            SetStatus($"Recorded video preview file path: {filePath}");
        }

        #endregion

        #region Utilities

        public void SharePreview()
        {
            m_recorder.ShareRecording(callback: (success, callback) =>
            {
                if (success)
                {
                    SetStatus("Shared video preview");
                }
                else
                {
                    SetStatus("Failed to share video preview");
                }
            });
        }

        #endregion

        #region Recording

        public void SetMicrophoneStatus()
        {
            m_recorder.SetMicrophoneStatus(true);
        }

        public void PrepareRecording()
        {
            m_recorder.Prepare(callback: (success, error) =>
            {
                if (success)
                {
                    SetStatus("Prepare recording successfull.");
                }
                else
                {
                    SetStatus($"Prepare recording failed with error : {error}");
                }
            });
        }

        public void StartRecording()
        {
            m_recorder.StartRecording();
        }

        public void StopRecording()
        {
            m_recorder.SetOnRecordingAvailable((result) =>
            {
                Debug.Log($"File path: {result.Path}");
            });
            m_recorder.StopRecording((result, error) =>
            {
                if (error != null)
                {
                    Debug.Log($"Failed with error: {error}");
                }
            });
        }

        public void Preview()
        {
            bool    success = m_recorder.OpenRecording();
            SetStatus($"Preview recording: {(success ? "Success" : "Failed")}");
        }

        public void Discard()
        {
            m_recorder.DiscardRecording(callback: (success, error) =>
            {
                SetStatus($"Discard  recording: {(success ? "Success" : "Failed")}");
            });
        }

        #endregion

        #region UI

        private void SetStatus(string message)
        {
            Debug.Log("[VideoRecorder] " + message);
			Debug.Log("[m_statusText] " + m_statusText);

			if (m_statusText != null)
            {
                m_statusText.text = message;
            }
        }

        #endregion
    }
}