using System;
using System.IO;
using System.Collections.Generic;
using HardCodeLab.RockTomate.Core.Helpers;
using UnityEditor;
using UnityEngine;
using UnityEditor.IMGUI.Controls;
using HardCodeLab.RockTomate.Core.Logging;
using HardCodeLab.RockTomate.Core.Managers;
using HardCodeLab.RockTomate.Core.Preferences;
using HardCodeLab.RockTomate.Editor.Controls;

namespace HardCodeLab.RockTomate.Editor.Windows
{
    public class JobSessionConsoleWindow : EditorWindow
    {
        private const float ContentMargin = 0;

#if UNITY_2019_3_OR_NEWER
        private const float ToolbarHeight = 20;
        private const float ToolbarButtonHeight = 20;
#else
        private const float ToolbarHeight = 18;
        private const float ToolbarButtonHeight = 18;
#endif

        private bool _hasInitialized;
        private LogsTreeView _logsTreeView;
        private TreeViewState _treeViewState;
        private MultiColumnHeaderState _multiColumnHeaderState;

        private Rect TreeViewRect
        {
            get
            {
                return new Rect(ContentMargin, ToolbarHeight + ContentMargin * 2, position.width - ContentMargin * 2,
                    position.height - ToolbarHeight - ContentMargin * 3);
            }
        }

        private Rect ToolbarRect
        {
            get { return new Rect(ContentMargin, ContentMargin, position.width - ContentMargin * 2, ToolbarHeight); }
        }

        public static void InitWindow()
        {
            var window = GetWindow<JobSessionConsoleWindow>("Job Session Console", InternalEditorTypes.ConsoleWindowType);
            window.Show();
        }

        private void Init()
        {
            if (_logsTreeView == null)
                _hasInitialized = false;

            if (_hasInitialized)
                return;

            _treeViewState = new TreeViewState();

            var headerState = LogsTreeView.CreateDefaultMultiColumnHeaderState(position.width);

            if (MultiColumnHeaderState.CanOverwriteSerializedFields(_multiColumnHeaderState, headerState))
                MultiColumnHeaderState.OverwriteSerializedFields(_multiColumnHeaderState, headerState);
            _multiColumnHeaderState = headerState;

            var logsColumnHeader = new LogTreeViewColumnHeader(headerState);
            var logsTreeModel = new TreeModel<LogTreeElement>(GetData());

            _logsTreeView = new LogsTreeView(_treeViewState, logsColumnHeader, logsTreeModel);
            _logsTreeView.ResizeToColumnsFit();

            RockLog.MessageLogged += OnMessageLogged;
            JobSessionController.SessionPrepare += OnNewSessionPrepare;

            _hasInitialized = true;
        }

        private void OnNewSessionPrepare()
        {
            if (RTPreferences.Data.ClearOnJobStart)
                ClearConsole();
        }

        private static List<LogTreeElement> GetData()
        {
            var rootLogElement = LogTreeElement.Root();
            var logElements = new List<LogTreeElement> {rootLogElement};

            if (!JobSessionController.IsSessionRunning && JobSessionController.LatestSession == null)
                return logElements;

            var sessionLogs = JobSessionController.LatestSession.LoggedMessages ?? new List<LogEntry>();

            foreach (var logMessage in sessionLogs)
            {
                var newId = logElements.Count + 1;
                var newLogElement = new LogTreeElement(newId, logMessage)
                {
                    Parent = rootLogElement
                };

                logElements.Add(newLogElement);
            }

            return logElements;
        }

        private void OnMessageLogged(LogEntry entry)
        {
            _logsTreeView.AddLogMessage(entry);
            Repaint();
        }

        private void RenderToolbar()
        {
            GUILayout.BeginArea(ToolbarRect);
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar, GUILayout.ExpandWidth(true));

            if (GUILayout.Button(new GUIContent("Clear"), EditorStyles.toolbarButton, GUILayout.ExpandWidth(false), GUILayout.Height(ToolbarButtonHeight)))
            {
                ClearConsole();
            }

            if (GUILayout.Button(new GUIContent("Log Entries"), EditorStyles.toolbarDropDown, GUILayout.ExpandWidth(false), GUILayout.Height(ToolbarButtonHeight)))
            {
                ShowFileContextMenu();
            }

            RTPreferences.Data.ClearOnJobStart = GUILayout.Toggle(RTPreferences.Data.ClearOnJobStart, new GUIContent("Clear on Job Start"),
                EditorStyles.toolbarButton, GUILayout.ExpandWidth(false), GUILayout.Height(ToolbarButtonHeight));

            EditorGUILayout.EndHorizontal();
            GUILayout.EndArea();
        }

        private void ShowFileContextMenu()
        {
            var menu = new GenericMenu();

            menu.AddItem(new GUIContent("Export..."), false, ExportLogs);
            menu.AddItem(new GUIContent("Open Full Log..."), false, OpenFullLog);

            menu.ShowAsContext();
        }

        private void ClearConsole()
        {
            _logsTreeView.ClearLogs();
        }

        private void ExportLogs()
        {
            _logsTreeView.SaveAllLogsToFile();
        }

        private void OpenFullLog()
        {
            if (!File.Exists(RockLog.LogFilePath))
                return;

            Application.OpenURL(RockLog.LogFilePath);
        }

        private void OnGUI()
        {
            Init();

            RenderToolbar();
            _logsTreeView.OnGUI(TreeViewRect);
        }
    }
}