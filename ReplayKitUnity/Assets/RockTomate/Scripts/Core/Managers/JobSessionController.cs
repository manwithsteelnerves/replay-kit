using System;
using System.IO;
using System.Linq;
using System.Collections;
using UnityEditor;
using UnityEditorInternal;
using HardCodeLab.RockTomate.Core.Data;
using HardCodeLab.RockTomate.Core.Steps;
using HardCodeLab.RockTomate.Core.Enums;
using HardCodeLab.RockTomate.Core.Helpers;
using HardCodeLab.RockTomate.Core.Delegates;
using HardCodeLab.RockTomate.Core.Definitions;
using HardCodeLab.RockTomate.Core.Preferences;

namespace HardCodeLab.RockTomate.Core.Managers
{
    /// <summary>
    /// Used to create and run job sessions
    /// </summary>
    public static class JobSessionController
    {
        /// <summary>
        /// Extension of the session file.
        /// </summary>
        public const string FileExtension = "session";

        private static JobSession _latestSession;

        private static string LatestSessionFilePath
        {
            get
            {
                return PathHelpers.Combine(RockTomateDefinitions.DirInfo.SessionsCachePath,
                    string.Format("{0}.{1}", LatestSession.Id, FileExtension));
            }
        }

        /// <summary>
        /// Occurs when a currently running session has any changes (e.g. new step is running)
        /// </summary>
        public static event SessionEvent StateChange;

        /// <summary>
        /// Occurs when a new session is being prepared for execution.
        /// </summary>
        public static event SessionEvent SessionPrepare;

        /// <summary>
        /// Occurs when new session starts.
        /// </summary>
        public static event SessionEvent SessionStart;

        /// <summary>
        /// Occurs when a currently running session ends.
        /// </summary>
        public static event SessionEvent SessionEnd;

        /// <summary>
        /// Gets the data of the latest session.
        /// </summary>
        public static JobSession LatestSession
        {
            get
            {
                if (_latestSession == null)
                    LoadLatestSessionData();

                return _latestSession;
            }
            private set
            {
                if (Equals(_latestSession, value))
                    return;

                if (_latestSession != null)
                {
                    _latestSession.Started -= OnSessionStart;
                    _latestSession.Finished -= OnSessionFinish;

                    _latestSession.Started -= OnStateChange;
                    _latestSession.Finished -= OnStateChange;
                    _latestSession.StepStarted -= OnStateChange;
                    _latestSession.StepFinished -= OnStateChange;
                }

                _latestSession = value;

                _latestSession.Started += OnSessionStart;
                _latestSession.Finished += OnSessionFinish;
                
                _latestSession.Started += OnStateChange;
                _latestSession.Finished += OnStateChange;
                _latestSession.StepStarted += OnStateChange;
                _latestSession.StepFinished += OnStateChange;

                DeleteOldSessionData();
                DeleteOldStepCache();
                SaveSessionData();
            }
        }

        /// <summary>
        /// Checks whether session is in progress
        /// </summary>
        public static bool IsSessionRunning
        {
            get { return LatestSession != null && LatestSession.InProgress; }
        }

        /// <summary>
        /// Checks whether session was a success
        /// </summary>
        public static bool IsSessionSuccess
        {
            get { return LatestSession == null || LatestSession.IsSuccess; }
        }

        /// <summary>
        /// Gets the name of a currently running job
        /// </summary>
        public static string RunningJobName
        {
            get
            {
                if (LatestSession == null || LatestSession.CurrentJob == null)
                    return "N/A";

                return LatestSession.CurrentJob.name;
            }
        }

        /// <summary>
        /// Gets a project path of a currently running job
        /// </summary>
        public static string RunningJobPath
        {
            get
            {
                return (LatestSession != null ? LatestSession.CurrentJob : null) != null
                    ? AssetDatabase.GetAssetPath(LatestSession.CurrentJob)
                    : "N/A";
            }
        }

        /// <summary>
        /// Gets the Job Id of a currently running job (or last run job).
        /// </summary>
        public static Guid RunningJobId
        {
            get
            {
                if (LatestSession == null || LatestSession.CurrentJob == null)
                    return Guid.Empty;

                return LatestSession.CurrentJob.Id;
            }
        }

        /// <summary>
        /// Start time when this Job Session has started.
        /// </summary>
        public static DateTime? StartTime
        {
            get
            {
                return LatestSession != null
                    ? LatestSession.TimeStarted
                    : (DateTime?) null;
            }
        }

        /// <summary>
        /// Time when this Job session has ended.
        /// </summary>
        public static DateTime? EndTime
        {
            get
            {
                return LatestSession != null
                    ? LatestSession.TimeEnded
                    : (DateTime?) null;
            }
        }

        /// <summary>
        /// Specifies total elapsed time since Job session has started.
        /// </summary>
        public static TimeSpan ElapsedTime
        {
            get
            {
                if (IsSessionRunning)
                {
                    if (StartTime != null)
                        return (DateTime.Now - StartTime).Value;
                }
                else
                {
                    if (StartTime != null && EndTime != null)
                        return (EndTime - StartTime).Value;
                }

                return TimeSpan.Zero;
            }
        }

        /// <summary>
        /// Current progress of a Job (clamped between 0 and 1).
        /// </summary>
        public static float JobProgress
        {
            get
            {
                return IsSessionRunning
                    ? LatestSession.SessionProgress
                    : 1f;
            }
        }

        /// <summary>
        /// Starts a new session.
        /// </summary>
        /// <param name="jobSession">Session to start.</param>
        /// <param name="wait">If true, this method will terminate only after the Job has finished running.</param>
        public static void StartSession(JobSession jobSession, bool wait = false)
        {
            OnSessionPrepare();

            LatestSession = jobSession;

            if (wait)
                LatestSession.StartAndWait();
            else
                LatestSession.Start();
        }

        /// <summary>
        /// Starts a session for a specified Job.
        /// </summary>
        /// <param name="job">Job which will be executed.</param>
        public static void StartSession(Job job)
        {
            StartSessionAt(job, 0);
        }

        /// <summary>
        /// Starts a session for a specified Job at a specific step.
        /// </summary>
        /// <param name="job">Job which will be executed.</param>
        /// <param name="startingStepIndex">Index of the root step from which Job will start.</param>
        public static void StartSessionAt(Job job, int startingStepIndex)
        {
            OnSessionPrepare();
            CreateSession(job);
            LatestSession.Start(startingStepIndex);
        }

        /// <summary>
        /// Runs a single step of a job.
        /// </summary>
        /// <param name="job">Job which context data be included.</param>
        /// <param name="step">Step that will be executed.</param>
        public static void RunSingleStep(Job job, Step step)
        {
            var jobCopy = job.CreateCopy();

            jobCopy.Steps.Clear();
            jobCopy.Steps.Add(step);

            StartSession(jobCopy);
        }

        /// <summary>
        /// Stops a currently running session
        /// </summary>
        public static void StopSession()
        {
            if (!IsSessionRunning)
                return;

            LatestSession.Stop();
        }

        /// <summary>
        /// Creates a new session, but doesn't start it.
        /// </summary>
        /// <param name="job">Job for which session will be created for.</param>
        /// <returns>Returns a created job session.</returns>
        public static JobSession CreateSession(Job job)
        {
            LatestSession = JobSession.Create(job);
            return LatestSession;
        }

        /// <summary>
        /// Deletes previous steps' cache data
        /// </summary>
        private static void DeleteOldStepCache()
        {
            if (!Directory.Exists(RockTomateDefinitions.DirInfo.StepsTempPath))
                return;

            Directory.Delete(RockTomateDefinitions.DirInfo.StepsTempPath, true);
        }

        /// <summary>
        /// Deletes old session files.
        /// </summary>
        private static void DeleteOldSessionData()
        {
            if (!Directory.Exists(RockTomateDefinitions.DirInfo.SessionsCachePath))
                return;

            var sessionDirectory = new DirectoryInfo(RockTomateDefinitions.DirInfo.SessionsCachePath);
            var sessionFiles = sessionDirectory
                .GetFiles(string.Format("*.{0}", FileExtension), SearchOption.TopDirectoryOnly)
                .OrderByDescending(f => f.LastWriteTime)
                .ToArray();

            for (var i = 1; i < sessionFiles.Length; i++)
            {
                sessionFiles[i].Delete();
            }
        }

        public static void LoadLatestSessionData()
        {
            if (!Directory.Exists(RockTomateDefinitions.DirInfo.SessionsCachePath))
                Directory.CreateDirectory(RockTomateDefinitions.DirInfo.SessionsCachePath);

            var sessionDirectory = new DirectoryInfo(RockTomateDefinitions.DirInfo.SessionsCachePath);
            var latestSessionFile = sessionDirectory
                .GetFiles(string.Format("*.{0}", FileExtension), SearchOption.TopDirectoryOnly)
                .OrderByDescending(f => f.LastWriteTime)
                .FirstOrDefault();

            if (latestSessionFile == null)
                return;

            LatestSession = SerializationHelpers.Load<JobSession>(latestSessionFile.FullName);
        }

        /// <summary>
        /// Saves data of the latest session 
        /// </summary>
        public static void SaveSessionData()
        {
            SerializationHelpers.Save(LatestSession, LatestSessionFilePath);
        }

        public static StepState GetStepStateFromLatestSession(this Step step)
        {
            if (LatestSession == null)
                return null;

            StepState stepState;
            if (LatestSession.TryGetStepState(step.Id, out stepState))
                return stepState;

            return null;
        }

        private static void OnSessionPrepare()
        {
            if (SessionPrepare == null)
                return;

            SessionPrepare.Invoke();
        }

        private static void OnSessionStart()
        {
            if (SessionStart == null)
                return;

            SessionStart.Invoke();
        }

        private static void OnSessionFinish()
        {
            SaveSessionData();

            // play a beeping sound when the job session finishes (unless specified otherwise)
            if (!RockTomateDefinitions.General.IsBatchMode)
            {
                switch (RTPreferences.Data.PlaySoundOnJobEnd)
                {
                    case PlaySoundOnJobEndBehaviour.Always:
                        EditorApplication.Beep();
                        break;

                    case PlaySoundOnJobEndBehaviour.OnlyUnfocused:
                        if (!InternalEditorUtility.isApplicationActive)
                            EditorApplication.Beep();
                        break;

                    case PlaySoundOnJobEndBehaviour.Never:
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }

            if (SessionEnd == null)
                return;

            SessionEnd.Invoke();
        }

        private static IEnumerator OnStateChange(StepStatus status, StepRequest request)
        {
            OnStateChange();
            yield return null;
        }

        private static void OnStateChange()
        {
            var handler = StateChange;
            if (handler != null)
                handler();
        }
    }
}