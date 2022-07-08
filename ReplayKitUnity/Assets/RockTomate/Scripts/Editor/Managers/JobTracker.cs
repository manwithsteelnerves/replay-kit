using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Callbacks;
using HardCodeLab.RockTomate.Core.Data;
using HardCodeLab.RockTomate.Core.Managers;
using HardCodeLab.RockTomate.Core.Extensions;

namespace HardCodeLab.RockTomate.Editor.Managers
{
    public delegate void JobChangedEvent(bool newJob);
    
    /// <summary>
    /// Responsible for keeping track on a currently edited job.
    /// </summary>
    public class JobTracker : AssetPostprocessor
    {
        private const string FocusedJobGuidPrefKey = "FocusedJobGuidKey";
        private static Job _focusedJob;
        private static string _focusedJobPath;

        public static event JobChangedEvent FocusedJobChanged;

        private static readonly HashSet<Guid> CheckedJobs = new HashSet<Guid>();

        /// <summary>
        /// Checks whether a currently edited job is running.
        /// </summary>
        public static bool IsFocusedJobRunning
        {
            get
            {
                if (FocusedJob == null)
                    return false;

                if (JobSessionController.RunningJobId.Equals(Guid.Empty))
                    return false;
                
                return JobSessionController.IsSessionRunning && JobSessionController.RunningJobId == FocusedJob.Id;
            }
        }

        /// <summary>
        /// Job which data will be modified.
        /// </summary>
        public static Job FocusedJob
        {
            get
            {
                if (_focusedJob == null)
                {
                    if (_focusedJobPath.IsNullOrWhiteSpace())
                    {
                        _focusedJobPath = AssetDatabase.GUIDToAssetPath(FocusedJobAssetGuid);
                    }

                    _focusedJob = AssetDatabase.LoadAssetAtPath<Job>(_focusedJobPath);
                }

                return _focusedJob;
            }
            set
            {
                if (JobSessionController.IsSessionRunning)
                    return;

                if (_focusedJob == value)
                    return;

                _focusedJob = value;
                _focusedJobPath = _focusedJob != null
                    ? AssetDatabase.GetAssetPath(_focusedJob)
                    : string.Empty;

                if (_focusedJob != null && !CheckedJobs.Contains(_focusedJob.Id))
                {
                    // remove all null steps and update step metadata
                    _focusedJob.Steps.RemoveAll(x => x == null);
                    _focusedJob.UpdateJobStepMetadata();
                    CheckedJobs.Add(_focusedJob.Id);
                }

                FocusedJobAssetGuid = AssetDatabase.AssetPathToGUID(_focusedJobPath);
                OnFocusedJobChanged(true);
            }
        }

        public static string FocusedJobPath
        {
            get { return AssetDatabase.GetAssetPath(FocusedJob); }
        }

        private static string FocusedJobAssetGuid
        {
            get
            {
                return EditorPrefs.GetString(FocusedJobGuidPrefKey);
            }
            set
            {
                EditorPrefs.SetString(FocusedJobGuidPrefKey, value);
            }
        }

        /// <summary>
        /// Marks a currently edited job as dirty
        /// </summary>
        public static void SetJobDirty()
        {
            if (FocusedJob == null)
                return;

            EditorUtility.SetDirty(FocusedJob);
        }

        /// <summary>
        /// Updates the Job metadata
        /// </summary>
        public static void UpdateJobMetadata()
        {
            if (FocusedJob == null)
                return;

            FocusedJob.UpdateJobStepMetadata();
        }

        private static void OnPostprocessAllAssets(string[] importedAssets, string[] deletedAssets, string[] movedAssets, string[] movedFromAssetPaths)
        {
            foreach (var deletedAssetPath in deletedAssets)
            {
                if (_focusedJobPath == deletedAssetPath)
                {
                    FocusedJob = null;
                }
            }

            foreach (var importedAssetPath in importedAssets)
            {
                if (_focusedJobPath == importedAssetPath)
                {
                    OnFocusedJobChanged(false);
                    break;
                }
            }
        }

        [DidReloadScripts]
        private static void OnScriptsReloaded()
        {
            if (FocusedJob == null)
                return;

            FocusedJob.UpdateJobStepMetadata();
        }

        private static void OnFocusedJobChanged(bool isNewJob)
        {
            if (FocusedJobChanged != null)
            {
                FocusedJobChanged.Invoke(isNewJob);
            }
        }
    }
}