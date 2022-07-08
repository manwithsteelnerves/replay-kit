using System.Collections;
using UnityEditor;
using UnityEngine;
using HardCodeLab.RockTomate.Core.Managers;
using HardCodeLab.RockTomate.Editor.Helpers;
using HardCodeLab.RockTomate.Editor.Managers;
using HardCodeLab.RockTomate.Core.Extensions;
using HardCodeLab.RockTomate.Core.Coroutines;
using HardCodeLab.RockTomate.Editor.Extensions;

namespace HardCodeLab.RockTomate.Editor.Windows
{
    public class SessionProgressWindow : EditorWindow
    {
        private const string WindowTitle = "RockTomate - Running a Job";
        private const float Spacing = 4;
        private const float CancelButtonWidth = 55;

        private static readonly Vector2 WindowSize = new Vector2(400, 65);

        #region Background Tasks (Unity 2020.1 or newer only)
#if UNITY_2020_1_OR_NEWER

        private static int _progressId;

        /// <summary>
        /// Initializes GUI for tracking progress (for Unity 2020.1 or newer versions only).
        /// </summary>
        private static void RegisterBackgroundTask()
        {
            _progressId = Progress.Start(WindowTitle);
            Progress.RegisterCancelCallback(_progressId, () =>
            {
                JobSessionController.StopSession();
                return true;
            });

            EditorCoroutines.StartCoroutine(UpdateBackgroundTaskProgress(), _progressId);
        }

        /// <summary>
        /// Un-registers progress GUI.
        /// </summary>
        private static void UnregisterBackgroundTask()
        {
            Progress.UnregisterCancelCallback(_progressId);
            Progress.Remove(_progressId);
        }

        /// <summary>
        /// Used to continuously update progress bar.
        /// </summary>
        /// <returns></returns>
        private static IEnumerator UpdateBackgroundTaskProgress()
        {
            while ((JobSessionController.IsSessionRunning || JobPlanner.InProgress) && JobSessionController.JobProgress < 1)
            {
                if (!Progress.Exists(_progressId))
                    yield break;

                Progress.Report(_progressId, JobSessionController.JobProgress, JobSessionController.RunningJobName);
                yield return null;
            }

            UnregisterBackgroundTask();
            
            yield return null;
        }
        
#endif
        #endregion

        /// <summary>
        /// Called on start-up.
        /// </summary>
        [InitializeOnLoadMethod]
        private static void Init()
        {
#if UNITY_2020_1_OR_NEWER
            JobSessionController.SessionStart += RegisterBackgroundTask;
#else
            JobSessionController.SessionStart += ShowWindow;
#endif
        }

        /// <summary>
        /// Displays this window.
        /// </summary>
        private static void ShowWindow()
        {
            // do not show this window if the Job has already been open in Job Editor Window
            if (EditorUtils.IsOpen<JobEditorWindow>() && (JobTracker.FocusedJob == null || JobTracker.FocusedJob.Id.Equals(JobSessionController.RunningJobId)))
                return;

            var window = GetWindow<SessionProgressWindow>(true, WindowTitle, true);
            window.minSize = WindowSize;
            window.maxSize = WindowSize;
            window.position = window.CalculateCenterWindowRect();
            window.Show();
        }

        public void OnGUI()
        {
            if (!JobSessionController.IsSessionRunning)
            {
                Close();
                return;
            }

            Repaint();

            EditorGUILayout.LabelField(string.Format("Running job: \"{0}\"", JobSessionController.RunningJobName), EditorStyles.miniLabel);
            EditorGUILayout.LabelField(string.Format("Time Elapsed: {0}", JobSessionController.ElapsedTime.PrettyFormat()), EditorStyles.miniLabel);

            EditorGUI.ProgressBar(new Rect(Spacing, 40, position.width - CancelButtonWidth - Spacing * 3, 18),
                JobSessionController.JobProgress, string.Format("{0:##}%", JobSessionController.JobProgress * 100)
            );

            GUI.enabled = JobSessionController.IsSessionRunning;
            if (GUI.Button(new Rect(position.width - CancelButtonWidth - Spacing, 40, CancelButtonWidth, 18), "Cancel", EditorStyles.miniButton))
            {
                JobSessionController.StopSession();
            }

            GUI.enabled = true;
        }

        private void OnDestroy()
        {
            // closing this window will stop session too
            JobSessionController.StopSession();
        }
    }
}