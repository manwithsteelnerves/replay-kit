using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VoxelBusters.CoreLibrary;
using VoxelBusters.ExternalLibs.Encoders.Gif;

namespace VoxelBusters.RecorderKit
{
    public abstract class GifRecorder : MonoBehaviourZ
    {
        #region Fields

        private     ObjectPool<RenderTexture>   m_renderTexturePool;

        private     Queue<RenderTexture>        m_frames;

        private     GifRecorderSettings         m_customSettings;

        private     GifRecorderSettings         m_settings;

        private     GifRecorderState            m_state;

        private     int                         m_width;

        private     int                         m_height;

        #endregion

        #region Properties

        public GifRecorderSettings Settings
        {
            get
            {
                EnsureInitialized();

                return m_settings;
            }
            set
            {
                if (!IsAvailable)
                {
                    DebugLogger.LogWarning("[GifRecorder] The requested operation could not be completed.");
                    return;
                }

                // update value
                m_customSettings    = value;

                SetDirty();
            }
        }

        public GifRecorderState State => m_state;

        public bool IsRecording => (State == GifRecorderState.Record);

        public bool IsRecordingOrPaused => (State == GifRecorderState.Record) || (State == GifRecorderState.Pause);

        public bool IsAvailable => (State == GifRecorderState.Stop);

        public float EstimatedMemoryUse
        {
            get
            {
                float   mem = m_settings.FramePerSecond * m_settings.BufferSize;
                mem         *= m_width * m_height * 4;
                mem         /= 1024 * 1024;
                return mem;
            }
        }

        #endregion

        #region Events

        public static event EventCallback<GifRecorderStateChangeResult> OnRecorderStateChange;

        public static event EventCallback<GifPreviewStateChangeResult> OnPreviewStateChange;

        public static event EventCallback<GifExportProgressValueChangeResult> OnExportProgressValueChange;

        public static event EventCallback<GifExportCompleteResult> OnExportComplete;

        #endregion

        #region Base class methods

        protected override void Init()
        {
            base.Init();

            // set properties
            m_renderTexturePool = new ObjectPool<RenderTexture>(
                createFunc: CreateRenderTexture,
                actionOnRelease: DestroyTexture);
            m_frames            = new Queue<RenderTexture>(capacity: 16);
            m_state             = GifRecorderState.Stop; 
            SetDirty();
        }

        protected virtual void OnDisable()
        {
            if (IsRecordingOrPaused)
            {
                Cancel();
            }
        }

        protected virtual void OnDestroy()
        {
            if (IsRecordingOrPaused)
            {
                Cancel();
            }
        }

        #endregion

        #region Behaviour methods

        public virtual bool CanRecord(out Error error)
        {
            // set default value
            error = null;

            // check whether recorder is available
            if (State == GifRecorderState.Record)
            {
                error   = new Error("Recorder is already recording.");
                return false;
            }
            return true;
        }

        protected virtual bool IsVirtualRecorder() => false;

        protected virtual float AspectRatio()
        {
            return Screen.width / Screen.height;
        }

        #endregion

        #region Operation methods

        public void Record()
        {
            EnsureInitialized();

            if (!CanRecord(out Error error))
            {
                Debug.LogError($"[GifRecorder] The requested record operation could not be completed. The reason is: {error}");
                return;
            }

            // update state
            SetStateInternal(newState: GifRecorderState.Record);
        }

        public void Pause()
        {
            EnsureInitialized();

            if (!IsRecording) return;

            SetStateInternal(newState: GifRecorderState.Pause);
        }

        public void Stop(bool flush = true)
        {
            StopInternal(export: true, flush);
        }

        public void Cancel()
        {
            StopInternal(export: false, flush: true);
        }

        private void StopInternal(bool export, bool flush)
        {
            if (!IsRecording) return;

            // update state
            SetStateInternal(newState: GifRecorderState.Stop);

            // define stop actions
            System.Action   stopAction = () =>
            {
                RecycleFrames();
                if (flush)
                {
                    Flush();
                }
            };

            // execute associated actions
            if (export)
            {
                // gather information
                var     prepareResult   = new GifPreviewStateChangeResult(state: GifPreviewState.Prepare);
                SendPreviewStateChangeResult(prepareResult);
                GifConverter.ConvertFramesToGifAsync(
                    frames: m_frames.ToArray(),
                    name: GenerateFileName(),
                    width: m_width,
                    height: m_height,
                    fps: m_settings.FramePerSecond,
                    repeat: m_settings.Repeat,
                    quality: m_settings.Quality,
                    callback: (gif, error) =>
                    {
                        stopAction();

                        // export
                        if (error == null)
                        {
                            var     readyResult = new GifPreviewStateChangeResult(state: GifPreviewState.Ready, texture: gif);
                            SendPreviewStateChangeResult(readyResult);
                        }
                        else
                        {
                            var     errorResult = new GifPreviewStateChangeResult(state: GifPreviewState.Error);
                            SendPreviewStateChangeResult(errorResult, error);
                        }
                    });
            }
            else
            {
                stopAction();
            }
        }

        public void SavePreview(GifTexture texture, string fileName = null, CompletionCallback onCompletion = null)
        {
            // check whether filename is provided
            if (string.IsNullOrEmpty(fileName))
            {
                fileName    = GenerateFileName();
            }

            // initiate export process
            string  savePath    = $"{RecorderKitSettings.PersistentDataPath}/GifImages/{fileName}.gif";
			var     encoder     = new GifEncoder(repeat: m_settings.Repeat, quality: m_settings.Quality);
			encoder.SetDelay(Mathf.RoundToInt(m_settings.TimePerFrame * 1000f));
			var     exportOp    = new GifExportOperation(
                encoder: encoder,
                texture: texture,
                savePath: savePath,
                priority: m_settings.ThreadPriority);
            exportOp.OnExportProgress   += (progress) =>
            {
                var     exportProgressResult    = new GifExportProgressValueChangeResult(texture: texture, path: savePath, progress: progress);
                CallbackDispatcher.InvokeOnMainThread(OnExportProgressValueChange, exportProgressResult, null);
            };
            exportOp.OnExportComplete   += (success, error) =>
            {
                // update information
                texture.Name    = fileName;
                texture.Path    = savePath;

                // send callback
                CallbackDispatcher.InvokeOnMainThread(onCompletion, success, error);
                if (success)
                {
                    var     savePreviewResult   = new GifPreviewStateChangeResult(
                        state: GifPreviewState.Saved,
                        texture: texture,
                        path: savePath);
                    SendPreviewStateChangeResult(savePreviewResult);
                }
                var     exportResult            = new GifExportCompleteResult(texture: texture, path: savePath);
                CallbackDispatcher.InvokeOnMainThread(OnExportComplete, exportResult, error);
            };
			exportOp.Start();
        }

        public void Flush()
        {
            if (!IsAvailable)
            {
                DebugLogger.LogWarning("[GifRecorder] The requested operation could not be completed.");
                return;
            }

            // release objects from the pool
            m_renderTexturePool.Reset();
            while (m_frames.Count != 0)
            {
                var     item    = m_frames.Dequeue();
                DestroyTexture(item);
            }
        }

        #endregion

        #region State methods

        private void SetDirty()
        {
            // Update settings properties
            m_settings          = m_customSettings ?? RecorderKitSettings.Instance.GifRecorderSettings;
            m_width             = m_settings.Width;
            m_height            = m_settings.AutoAspect ? Mathf.RoundToInt(m_settings.Width * AspectRatio()) : m_settings.Height;

            // Reset cache
            if (m_frames != null)
            {
                Flush();
            }
        }

        private GifRecorder GetReference() => IsVirtualRecorder() ? null : this;

        private void SetStateInternal(GifRecorderState newState, bool sendEvent = true)
        {
            if (m_state == newState) return;

            // store new value
            m_state     = newState;

            // invoke state handle methods
            OnStateChange(newState);
            if (sendEvent)
            {
                var     result  = new GifRecorderStateChangeResult(state: newState, recorder: GetReference());
                CallbackDispatcher.InvokeOnMainThread(OnRecorderStateChange, result, null);
            }
        }

        protected virtual void OnStateChange(GifRecorderState state)
        { }

        private string GenerateFileName()
        {
            string  timestamp   = System.DateTime.Now.ToString("yyyyMMddHHmmssffff");
            return "Gif_" + timestamp;
        }

        private void RecycleFrames()
        {
            while (m_frames.Count > 0)
            {
                var     item    = m_frames.Dequeue();
                m_renderTexturePool.Add(item);
            }
        }

        private void DestroyTexture(Texture obj)
        {
            Destroy(obj);
        }

        #endregion

        #region RenderTexture handling methods

        protected RenderTexture GetOrCreateFrame()
        {
            // check whether we have reusable texture
            RenderTexture   targetTexture;
            if (m_frames.Count == m_settings.MaxFrameCount)
            {
                targetTexture   = m_frames.Dequeue();
            }
            else
            {
                targetTexture   = m_renderTexturePool.Get();
            }
            return targetTexture;
        }

        protected void AddFrame(RenderTexture texture)
        {
            m_frames.Enqueue(texture);
        }

        private RenderTexture CreateRenderTexture()
        {
            return new RenderTexture(m_width, m_height, 0, RenderTextureFormat.ARGB32)
            {
                wrapMode    = TextureWrapMode.Clamp,
                filterMode  = FilterMode.Bilinear,
                anisoLevel  = 0,
            }; 
        }

        private void SendPreviewStateChangeResult(GifPreviewStateChangeResult result, Error error = null)
        {
            CallbackDispatcher.InvokeOnMainThread(OnPreviewStateChange, result, error);
        }

        #endregion
    }
}