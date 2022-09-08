using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VoxelBusters.CoreLibrary;
using VoxelBusters.ScreenRecorderKit.GifRecorderCore;

namespace VoxelBusters.ScreenRecorderKit
{
    public abstract class GifRecorder : MonoBehaviourZ, IScreenRecorder
    {
        #region Fields

        private     ObjectPool<RenderTexture>   m_renderTexturePool;

        private     Queue<RenderTexture>        m_frames;

        private     ScreenRecorderState         m_state;

        private     GifRecorderSettings         m_customSettings;

        private     GifRecorderSettings         m_settings;

        private     int                         m_width;

        private     int                         m_height;

        private     SuccessCallback<GifRecordingAvailableResult>    m_recordingAvailableCallback;

        #endregion

        #region Static properties

        public static string ErrorDomain { get; private set; } = "GifRecorder";

        public static string Name { get; private set; } = "GifRecorder";

        private static Error PauseError { get; set; } = new Error(
            domain: ErrorDomain,
            code: ScreenRecorderErrorCode.kPauseFailed,
            description: "Not recording.");

        private static Error StopError { get; set; } = new Error(
           domain: ErrorDomain,
           code: ScreenRecorderErrorCode.kStopFailed,
           description: "Could not find active recordings.");

        private static Error DiscardError { get; set; } = new Error(
            domain: ErrorDomain,
            code: ScreenRecorderErrorCode.kDiscardFailed,
            description: "Could not find active recordings.");

        private static Error SaveError { get; set; } = new Error(
            domain: ErrorDomain,
            code: ScreenRecorderErrorCode.kSaveFailed,
            description: "Could not find active recordings.");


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
                if (!IsRecording())
                {
                    DebugLogger.LogWarning("[GifRecorder] The requested operation could not be completed.");
                    return;
                }

                // update value
                m_customSettings    = value;

                SetDirty();
            }
        }

        public float EstimatedMemoryUse
        {
            get
            {
                float   mem     = m_settings.FramePerSecond * m_settings.BufferSize;
                mem            *= m_width * m_height * 4;
                mem            /= 1024 * 1024;
                return mem;
            }
        }

        private GifTexture LastPreview { get; set; }

        #endregion

        #region Events

        internal static event EventCallback<ScreenRecorderStateChangeResult> OnRecorderStateChange;

        internal static event EventCallback<GifRecorderPreviewStateChangeResult> OnPreviewStateChange;

        internal static event EventCallback<ScreenRecorderSavePreviewStateChangeResult> OnSavePreviewStateChange;

        #endregion

        #region Base class methods

        protected override void Init()
        {
            base.Init();

            // Set properties
            m_renderTexturePool = new ObjectPool<RenderTexture>(
                createFunc: CreateRenderTexture,
                actionOnRelease: DestroyTexture);
            m_frames            = new Queue<RenderTexture>(capacity: 16);
            m_state             = 0; 
            SetDirty();
        }

        protected virtual void OnDisable()
        {
            if (IsPausedOrRecording())
            {
                DiscardRecording();
            }
        }

        protected virtual void OnDestroy()
        {
            if (IsPausedOrRecording())
            {
                DiscardRecording();
            }
        }

        #endregion

        #region IScreenRecorder implementation

        string IScreenRecorder.Name => Name;

        public ScreenRecorderState State => m_state;

        public bool CanRecord() => CanRecord(out Error error);

        public bool IsRecording() => (State == ScreenRecorderState.Record);

        public bool IsPausedOrRecording() => (State == ScreenRecorderState.Pause) || (State == ScreenRecorderState.Record);

        public void Prepare(CompletionCallback callback = null)
        {
            EnsureInitialized();

            // Gaurd case
            if (IsRecording())
            {
                var     alreadyRecordingError   = new Error(
                    domain: ErrorDomain,
                    code: ScreenRecorderErrorCode.kPrepareRecorderFailed,
                    description: "The recorder is busy.");
                callback?.Invoke(success: false, error: alreadyRecordingError);
                return;
            }

            // Check whether recorder is already initailised
            if (!IsPrepareRecorderPending())
            {
                callback?.Invoke(success: true, error: null);
                return;
            }

            // We don't have to perform any specific action wrto preparing recorder
            // So we are mimicking this behaviour
            SetStateInternal(newState: ScreenRecorderState.Prepare);
            callback?.Invoke(success: true, error: null);
            SetStateInternal(newState: ScreenRecorderState.Stop);
        }

        public void StartRecording(CompletionCallback callback = null)
        {
            EnsureInitialized();

            // Gaurd case
            if (!CanRecord(out Error error))
            {
                Debug.LogError($"[GifRecorder] The requested record operation could not be completed. The reason is: {error}");
                callback?.Invoke(success: false, error: error);
                return;
            }

            // Update state
            SetStateInternal(newState: ScreenRecorderState.Record);

            // Send completed callback
            callback?.Invoke(success: true, error: null);
        }

        public void PauseRecording(CompletionCallback callback = null)
        {
            EnsureInitialized();

            // Gaurd case
            if (!IsRecording())
            {
                callback?.Invoke(success: false, error: PauseError);
                return;
            }

            // Update state
            SetStateInternal(newState: ScreenRecorderState.Pause);

            // Send completed callback
            callback?.Invoke(success: true, error: null);
        }

        public void StopRecording(CompletionCallback callback = null)
        {
            StopRecordingInternal(
                discard: false,
                flushMemory: true,
                callback: callback);
        }

        public void DiscardRecording(CompletionCallback callback = null)
        {
            // Gaurd case
            if (!IsPausedOrRecording())
            {
                callback?.Invoke(success: false, error: DiscardError);
                return;
            }

            // Perform stop action
            StopRecordingInternal(
                discard: true,
                flushMemory: true,
                callback: callback);
        }

        public void SaveRecording(string fileName = null, CompletionCallback callback = null)
        {
            // Gaurd case
            if (LastPreview == null)
            {
                callback?.Invoke(success: false, error: SaveError);
                return;
            }

            // Perform save action
            SavePreview(
                texture: LastPreview,
                fileName: fileName,
                callback: (success, error) =>
                {
                    LastPreview = null;

                    // send callback
                    callback?.Invoke(success, error);
                });
        }

        void IScreenRecorder.SetOnRecordingAvailable(SuccessCallback<ScreenRecorderRecordingAvailableResult> callback)
        {
            // Forward call
            SetOnRecordingAvailable((result) => callback?.Invoke(result));
        }

        public void FlushMemory()
        {
            // Gaurd case
            if (IsPausedOrRecording())
            {
                DebugLogger.LogWarning("[GifRecorder] The requested operation could not be completed.");
                return;
            }

            // Release objects from the pool
            m_renderTexturePool.Reset();
            while (m_frames.Count != 0)
            {
                var     item    = m_frames.Dequeue();
                DestroyTexture(item);
            }
        }

        #endregion

        #region Additional methods

        public void SetOnRecordingAvailable(SuccessCallback<GifRecordingAvailableResult> callback = null)
        {
            // Store reference
            m_recordingAvailableCallback    = callback;
        }

        #endregion

        #region Public methods

        public void StopRecording(bool flushMemory, CompletionCallback callback = null)
        {
            StopRecordingInternal(
                discard: false,
                flushMemory: flushMemory,
                callback: callback);
        }

        public void SavePreview(GifTexture texture, string fileName = null, CompletionCallback callback = null)
        {
            // check whether filename is provided
            if (string.IsNullOrEmpty(fileName))
            {
                fileName        = GenerateFileName();
            }

            // initiate export process
            string  savePath    = $"{ScreenRecorderKitSettings.PersistentDataPath}/GifImages/{fileName}.gif";
			var     encoder     = new GifEncoder(repeat: m_settings.Repeat, quality: m_settings.Quality);
			encoder.SetDelay(Mathf.RoundToInt(m_settings.TimePerFrame * 1000f));
			var     exportOp    = new GifExportOperation(
                encoder: encoder,
                texture: texture,
                savePath: savePath,
                priority: m_settings.ThreadPriority);
            exportOp.OnExportProgress   += (progress) =>
            {
                SendSavePreviewStateChangeResult(
                    state: ScreenRecorderSavePreviewState.InProgress,
                    path: savePath,
                    progress: progress);
            };
            exportOp.OnExportComplete   += (success, error) =>
            {
                // update information
                if (success)
                {
                    texture.Name    = fileName;
                    texture.Path    = savePath;
                    LastPreview     = texture;
                }

                // send callback
                CallbackDispatcher.InvokeOnMainThread(callback, success, error);
                SendSavePreviewStateChangeResult(
                    state: ScreenRecorderSavePreviewState.Done,
                    path: savePath,
                    progress: success ? 1f : 0f,
                    error: error);
            };
            SendSavePreviewStateChangeResult(state: ScreenRecorderSavePreviewState.Start, path: savePath);
			exportOp.Start();
        }

        #endregion

        #region Behaviour methods

        public virtual bool CanRecord(out Error error)
        {
            // set default value
            error = null;

            // check whether recorder is available
            if (State == ScreenRecorderState.Record)
            {
                error   = new Error("Recorder is already recording.");
                return false;
            }
            return true;
        }

        protected virtual bool IsVirtualRecorder() => false;

        protected virtual float AspectRatio()
        {
            return Screen.width / (Screen.height * 1.0f);
        }

        #endregion

        #region Private methods

        private bool IsPrepareRecorderPending()
        {
            return (State == 0);
        }

        private void StopRecordingInternal(bool discard, bool flushMemory,
            CompletionCallback callback = null)
        {
            // Gaurd case
            if (!IsRecording())
            {
                Debug.LogError($"[GifRecorder] The requested stop operation could not be completed as there is no active recording.");
                callback?.Invoke(success: false, error: StopError);
                return;
            }

            // update state
            SetStateInternal(newState: ScreenRecorderState.Stop);

            // define stop actions
            System.Action<Error> stopAction = (anyError) =>
            {
                RecycleFrames();
                if (flushMemory)
                {
                    FlushMemory();
                }

                // send callback data
                callback?.Invoke(success: (anyError == null), error: anyError);
            };

            // execute associated actions
            if (discard)
            {
                stopAction(null);
            }
            else
            {
                // Send event
                var     prepareResult   = new GifRecorderPreviewStateChangeResult(state: ScreenRecorderPreviewState.Prepare);
                SendPreviewStateChangeResult(prepareResult);

                // Start convertion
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
                        stopAction(error);

                        // export
                        if (error == null)
                        {
                            // Caching the current recording here
                            LastPreview = gif;

                            var     readyResult     = new GifRecorderPreviewStateChangeResult(state: ScreenRecorderPreviewState.Ready, texture: gif);
                            SendPreviewStateChangeResult(readyResult);

                            var     availableResult = new GifRecordingAvailableResult(texture: gif);
                            SendRecordingAvailableResult(availableResult);
                        }
                        else
                        {
                            var     errorResult     = new GifRecorderPreviewStateChangeResult(state: ScreenRecorderPreviewState.Error);
                            SendPreviewStateChangeResult(errorResult, error);
                        }
                    });
            }
        }

        private GifRecorder GetReference() => IsVirtualRecorder() ? null : this;

        private string GenerateFileName()
        {
            return $"Gif{System.DateTime.Now.ToString("yyyyMMddHHmmssffff")}";
        }

        private void SendPreviewStateChangeResult(GifRecorderPreviewStateChangeResult result, Error error = null)
        {
            CallbackDispatcher.InvokeOnMainThread(OnPreviewStateChange, result, error);
        }

        private void SendRecordingAvailableResult(GifRecordingAvailableResult result)
        {
            CallbackDispatcher.InvokeOnMainThread(m_recordingAvailableCallback, result);
        }

        private void SendSavePreviewStateChangeResult(ScreenRecorderSavePreviewState state, string path,
            float progress = 0f, Error error = null)
        {
            var     exportProgressResult    = new ScreenRecorderSavePreviewStateChangeResult(
                state: state,
                path: path,
                progress: progress);
            CallbackDispatcher.InvokeOnMainThread(OnSavePreviewStateChange, exportProgressResult, error);
        }

        #endregion

        #region State methods

        private void SetDirty()
        {
            // Update settings properties
            m_settings          = m_customSettings ?? ScreenRecorderKitSettings.Instance.GifRecorderSettings;
            m_width             = m_settings.Width;
            m_height            = m_settings.AutoAspect ? Mathf.RoundToInt(m_settings.Width * AspectRatio()) : m_settings.Height;

            // Reset cache
            if (m_frames != null)
            {
                FlushMemory();
            }
        }

        private void SetStateInternal(ScreenRecorderState newState, bool sendEvent = true)
        {
            if (m_state == newState) return;

            // store new value
            m_state     = newState;

            // invoke state handle methods
            OnStateChange(newState);
            if (sendEvent)
            {
                var     result  = new ScreenRecorderStateChangeResult(state: newState, recorder: GetReference());
                CallbackDispatcher.InvokeOnMainThread(OnRecorderStateChange, result, null);
            }
        }

        protected virtual void OnStateChange(ScreenRecorderState state)
        { }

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
    }
}