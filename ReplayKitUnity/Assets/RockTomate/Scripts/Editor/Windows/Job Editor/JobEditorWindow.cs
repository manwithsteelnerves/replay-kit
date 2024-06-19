using System;
using UnityEditor;
using UnityEngine;
using HardCodeLab.RockTomate.Core.Data;
using HardCodeLab.RockTomate.Editor.Data;
using HardCodeLab.RockTomate.Core.Helpers;
using HardCodeLab.RockTomate.Editor.Styles;
using HardCodeLab.RockTomate.Core.Managers;
using HardCodeLab.RockTomate.Editor.Helpers;
using HardCodeLab.RockTomate.Editor.Managers;

namespace HardCodeLab.RockTomate.Editor.Windows
{
    public class JobEditorWindow : EditorWindow
    {
        private static readonly StepListEditor StepListEditor = new StepListEditor(OnStepListInitialized);

        private static readonly float Spacing = 3;
        private static readonly float ToolbarButtonHeight = 18f;
        private static readonly float ToolbarHeight = EditorGUIUtility.singleLineHeight * 2 + 4;

        private static bool _initialized;
        private static Color _initContentColor;

        private Rect ToolbarRect
        {
            get { return new Rect(Spacing, Spacing, position.width - Spacing * 2, ToolbarHeight); }
        }

        private float TreeViewWidth
        {
            get { return position.width - Spacing * 2; }
        }

        private Rect TreeViewRect
        {
            get { return new Rect(Spacing, ToolbarHeight + Spacing * 2, TreeViewWidth, position.height - ToolbarHeight - Spacing * 3); }
        }


        public void CreateAndInsertStep(Type stepType)
        {
            StepListEditor.CreateAndInsertStep(stepType);
        }

        private void OnToolbarGUI()
        {
            GUILayout.BeginArea(ToolbarRect);

            if (JobTracker.FocusedJob != null)
            {
                if (JobTracker.IsFocusedJobRunning)
                    GUI.contentColor = Color.black;

                RenderActiveJobName();

                GUI.contentColor = _initContentColor;
            }
            else
            {
                GUILayout.FlexibleSpace();
            }

            GUILayout.BeginVertical();

            GUILayout.BeginHorizontal();

            if (GUILayout.Button(new GUIContent("Steps", CustomIcons.Get("ico_step_browser"), "Open Step Browser Window"),
                EditorStyles.miniButtonLeft, GUILayout.Height(ToolbarButtonHeight)))
            {
                StepBrowserWindow.InitWindow();
            }

            if (GUILayout.Button(new GUIContent("Variables", CustomIcons.Get("ico_variable_manager"), "Open Variable Manager Window"),
                EditorStyles.miniButtonMid, GUILayout.Height(ToolbarButtonHeight)))
            {
                VariableManagerWindow.InitWindow();
            }

            if (GUILayout.Button(new GUIContent("Console", "Open Job Session Console Window"),
                EditorStyles.miniButtonRight, GUILayout.Height(ToolbarButtonHeight)))
            {
                JobSessionConsoleWindow.InitWindow();
            }

            if (GUILayout.Button(new GUIContent(CustomIcons.Get("ico_expand"), "Expand all"),
                EditorStyles.miniButtonLeft, GUILayout.Height(ToolbarButtonHeight)))
            {
                if (StepListEditor != null)
                    StepListEditor.ExpandAll();
            }

            if (GUILayout.Button(new GUIContent(CustomIcons.Get("ico_collapse"), "Collapse all"),
                EditorStyles.miniButtonRight, GUILayout.Height(ToolbarButtonHeight)))
            {
                if (StepListEditor != null)
                    StepListEditor.CollapseAll();
            }

            GUI.enabled = !JobTracker.IsFocusedJobRunning;

            const float playButtonWidth = 35;

            if (GUILayout.Button(new GUIContent(CustomIcons.Get("ico_play")),
                EditorStyles.miniButtonLeft, GUILayout.Width(playButtonWidth), GUILayout.Height(ToolbarButtonHeight)))
                StartJob();

            GUI.enabled = JobTracker.IsFocusedJobRunning;

            if (GUILayout.Button(new GUIContent(CustomIcons.Get("ico_stop")),
                EditorStyles.miniButtonRight, GUILayout.Width(playButtonWidth), GUILayout.Height(ToolbarButtonHeight)))
                StopJob();

            GUI.enabled = true;

            if (JobTracker.FocusedJob != null && JobTracker.FocusedJob.Id.Equals(JobSessionController.RunningJobId))
            {
                if (JobTracker.IsFocusedJobRunning)
                    GUI.contentColor = Color.black;

                EditorGUILayout.LabelField(JobSessionControllerHelpers.GetPrettyElapsedTime(), EditorStyles.miniLabel);

                GUI.contentColor = _initContentColor;
            }

            GUILayout.FlexibleSpace();

            GUILayout.EndHorizontal();

            GUILayout.EndVertical();
            GUILayout.EndArea();
        }

        private void RenderActiveJobName()
        {
            EditorGUILayout.BeginHorizontal();
            var rect = EditorGUILayout.BeginHorizontal(GUILayout.ExpandWidth(false));
            var guiContent = new GUIContent(JobTracker.FocusedJobPath, JobTracker.FocusedJob.Id.ToString());

#if UNITY_2019_1_OR_NEWER
            if (EditorGUILayout.DropdownButton(GUIContent.none, FocusType.Passive, GUILayout.ExpandWidth(false)))
                ShowRecentJobsMenu();
#else
            guiContent.image = EditorStyles.foldout.onNormal.background;
#endif
            GUILayout.Label(guiContent, GUILayout.ExpandWidth(false));

            EditorGUILayout.EndHorizontal();
            GUILayout.FlexibleSpace();
            EditorGUILayout.EndHorizontal();

            if (JobSessionController.IsSessionRunning)
                return;

            EditorGUIUtility.AddCursorRect(rect, MouseCursor.Link);

            if (rect.Contains(Event.current.mousePosition))
            {
                switch (Event.current.type)
                {
                    case EventType.MouseDown:

                        if (Event.current.button == 0)
                        {
                            ShowRecentJobsMenu();
                            Event.current.Use();
                        }

                        break;
                }
            }
        }

        private void ShowRecentJobsMenu(bool canClearHistory = true, bool isSelectable = true)
        {
            var menu = new GenericMenu();
            var recentJobs = JobEditorHistory.GetRecentJobs();

            if (recentJobs.Count == 0)
            {
                menu.AddDisabledItem(new GUIContent("No recent Jobs"));
                menu.ShowAsContext();
                return;
            }

            for (var i = 0; i < recentJobs.Count; i++)
            {
                var job = recentJobs[i];
                var jobPath = AssetDatabase.GetAssetPath(job).Replace('/', '\\');

                menu.AddItem(new GUIContent(jobPath), isSelectable && i == 0, () =>
                {
                    OpenJob(job); 
                });
            }

            if (canClearHistory)
            {
                menu.AddSeparator(string.Empty);
                menu.AddItem(new GUIContent("Clear"), false, JobEditorHistory.Clear);
            }

            menu.ShowAsContext();
        }

        private static void StopJob()
        {
            JobSessionController.StopSession();
        }

        private static void StartJob()
        {
            JobSessionController.StartSession(JobTracker.FocusedJob);
        }

        private void OnTreeViewGUI()
        {
            EditorGUI.BeginChangeCheck();

            StepListEditor.Render(TreeViewRect);

            if (EditorGUI.EndChangeCheck())
            {
                if (JobTracker.FocusedJob != null)
                    EditorUtility.SetDirty(JobTracker.FocusedJob);
            }
        }

        private static void OnStepListInitialized()
        {
            StepListEditor.SelectedStepChanged += stepElement =>
            {
                if (stepElement == null)
                    return;

                StepTracker.SelectedStep = stepElement.Step;
            };
        }

        /// <summary>
        /// Opens this window with a specified Job.
        /// </summary>
        /// <param name="job">Job that will be opened.</param>
        public static void OpenJob(Job job)
        {
            InitWindow();
            JobTracker.FocusedJob = job;
            JobEditorHistory.Add(job);
        }

        public static void InitWindow()
        {
            _initialized = false;
            var window = GetWindow<JobEditorWindow>(typeof(SceneView));
            window.titleContent = new GUIContent("Job Editor");
            window.Show();
        }

        private void Init()
        {
            if (_initialized)
                return;

            _initContentColor = GUI.contentColor;

            _initialized = true;
        }

        private void OnGUI()
        {
            Init();

            if (JobTracker.FocusedJob == null)
            {
                OnNoJobSelected();
                return;
            }

            if (JobTracker.IsFocusedJobRunning)
                EditorGUI.DrawRect(new Rect(0, 0, position.width, position.height), new Color(1.0f, 0.45f, 0.0f));

            OnToolbarGUI();
            OnTreeViewGUI();

            if (JobSessionController.IsSessionRunning)
                Repaint();
        }

        private void OnNoJobSelected()
        {
            EditorGUILayout.BeginHorizontal();
            GUILayout.FlexibleSpace();
            EditorGUILayout.BeginVertical();
            GUILayout.FlexibleSpace();

            EditorGUILayout.LabelField("No Job has been selected", CustomStyles.LargeCenteredLabel);

            EditorGUILayout.Space();

            if (GUILayout.Button("Create new..."))
                ShowCreateJobDialog();

            if (GUILayout.Button("Open existing..."))
                ShowOpenJobDialog();

            if (GUILayout.Button("Open recent..."))
                ShowRecentJobsMenu(false, false);

            GUILayout.FlexibleSpace();
            EditorGUILayout.EndVertical();
            GUILayout.FlexibleSpace();
            EditorGUILayout.EndHorizontal();
        }

        private static void ShowCreateJobDialog()
        {
            var filePath = EditorUtility.SaveFilePanel("Choose the new job location...", Application.dataPath, Job.DefaultName, "asset");
            if (string.IsNullOrEmpty(filePath))
                return;

            var newJob = AssetHelpers.CreateAsset<Job>(filePath);
            JobTracker.FocusedJob = newJob;
        }

        private static void ShowOpenJobDialog()
        {
            Job jobAsset;
            if (!EditorUtils.ShowOpenFileDialog(out jobAsset, "Open a Job..."))
                return;

            JobTracker.FocusedJob = jobAsset;
        }
    }
}