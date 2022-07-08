using System;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEditor.IMGUI.Controls;
using HardCodeLab.RockTomate.Core.Data;
using HardCodeLab.RockTomate.Editor.Enums;
using HardCodeLab.RockTomate.Editor.Popups;
using HardCodeLab.RockTomate.Editor.Managers;
using HardCodeLab.RockTomate.Editor.Controls;
using HardCodeLab.RockTomate.Core.Definitions;
using HardCodeLab.RockTomate.Core.Managers;
using HardCodeLab.RockTomate.Editor.Helpers;
using PopupWindow = UnityEditor.PopupWindow;

namespace HardCodeLab.RockTomate.Editor.Windows
{
    /// <summary>
    /// Used to render a window for managing variables.
    /// </summary>
    public class VariableManagerWindow : EditorWindow
    {
        private static readonly FieldDrawer VariableBankDrawer = EditorDrawerResolver.GetFieldDrawer(typeof(VariableBank));
        private static readonly string[] Tabs = Enum.GetValues(typeof(VariableManagerTab)).Cast<VariableManagerTab>().Select(x => x.ToString()).ToArray();
        private MultiColumnHeaderState _multiColumnHeaderState;
        private TreeViewState _treeViewState;

        private VariablesTreeView _rootVariablesTreeView;
        private VariablesTreeView _jobVariablesTreeView;

        private int _tabIndex;

        private const float ContentMargin = 3;
        private static VariableCreationPopup _newVariablePopup;
        private static bool _hasInitialized;

        private int TabIndex
        {
            get { return _tabIndex; }
            set
            {
                if (_tabIndex == value)
                    return;

                if (value != (int)VariableManagerTab.External)
                {
                    if (value == (int)VariableManagerTab.Root)
                    {
                        var isColumnVisible = ((VariableTreeViewColumnHeader)_rootVariablesTreeView.multiColumnHeader).IsColumnVisible((int)VariableTreeViewColumn.Persistent);

                        // make sure that "Persistent" column is not visible
                        if (isColumnVisible)
                        {
                            ((VariableTreeViewColumnHeader)_rootVariablesTreeView.multiColumnHeader).ToggleColumnVisibility(VariableTreeViewColumn.Persistent, true);
                        }
                    }
                    else if (value == (int)VariableManagerTab.Job)
                    {
                        var isColumnVisible = ((VariableTreeViewColumnHeader)_rootVariablesTreeView.multiColumnHeader).IsColumnVisible((int)VariableTreeViewColumn.Persistent);

                        // make sure that "Persistent" column is visible
                        if (!isColumnVisible)
                        {
                            ((VariableTreeViewColumnHeader)_rootVariablesTreeView.multiColumnHeader).ToggleColumnVisibility(VariableTreeViewColumn.Persistent, true);
                        }
                    }
                }

                _tabIndex = value;
            }
        }

        private static bool CanEdit
        {
            get { return !JobSessionController.IsSessionRunning; }
        }

        private Rect TreeViewRect
        {
            get { return new Rect(0, 30 + ContentMargin * 2, position.width - ContentMargin * 2, position.height - 30 - ContentMargin * 4); }
        }

        public static void InitWindow()
        {
            _hasInitialized = false;
            var window = GetWindow<VariableManagerWindow>("Variables");
            window.minSize = new Vector2(275, 150);
            window.Show();
        }

        private void Init()
        {
            if (_treeViewState == null)
                _hasInitialized = false;

            if (_hasInitialized)
                return;

            _treeViewState = new TreeViewState();

            bool firstInit = _multiColumnHeaderState == null;

            var headerState = VariablesTreeView.CreateDefaultMultiColumnHeaderState(position.width);

            if (MultiColumnHeaderState.CanOverwriteSerializedFields(_multiColumnHeaderState, headerState))
                MultiColumnHeaderState.OverwriteSerializedFields(_multiColumnHeaderState, headerState);
            _multiColumnHeaderState = headerState;

            var variablesColumnHeader = new VariableTreeViewColumnHeader(headerState);

            if (firstInit)
            {
                variablesColumnHeader.ResizeToFit();
            }

            var rootVariablesTreeModel = new TreeModel<VariableTreeElement>(GetVariableElements(RootVariableDefinitions.RootVariables.Values.ToList(), true));
            var jobVariables = JobTracker.FocusedJob != null
                ? JobTracker.FocusedJob.Variables
                : new List<BaseField>();

            var jobVariablesTreeModel = new TreeModel<VariableTreeElement>(GetVariableElements(jobVariables, false));

            _rootVariablesTreeView = new VariablesTreeView(_treeViewState, variablesColumnHeader, rootVariablesTreeModel);
            _jobVariablesTreeView = new VariablesTreeView(_treeViewState, variablesColumnHeader, jobVariablesTreeModel);
            _jobVariablesTreeView.VariableDeleted += OnJobVariableDeleted;

            JobTracker.FocusedJobChanged += isNewJob =>
            {
                var jobVars = JobTracker.FocusedJob != null
                    ? JobTracker.FocusedJob.Variables
                    : new List<BaseField>();

                _jobVariablesTreeView.TreeModel = new TreeModel<VariableTreeElement>(GetVariableElements(jobVars, false));
                _jobVariablesTreeView.Reload();
            };

            _newVariablePopup = new VariableCreationPopup();
            _newVariablePopup.VariableCreated += OnNewVariableCreated;

            _hasInitialized = true;
        }

        public void OnGUI()
        {
            Repaint();
            Init();

            GUILayout.BeginArea(new Rect(ContentMargin, ContentMargin, position.width - ContentMargin * 2, position.height - ContentMargin * 2));
            GUILayout.BeginVertical();

            RenderToolbar();

            EditorGUI.BeginChangeCheck();

            switch (TabIndex)
            {
                case (int)VariableManagerTab.Job:
                    RenderCustomVariablesMenu();
                    break;

                case (int)VariableManagerTab.External:
                    RenderExternalVariablesMenu();
                    break;

                case (int)VariableManagerTab.Root:
                    RenderBuiltInVariablesMenu();
                    break;
            }

            if (EditorGUI.EndChangeCheck())
                JobTracker.SetJobDirty();

            GUILayout.EndArea();
            GUILayout.EndVertical();
        }

        private void RenderToolbar()
        {
            float tabsHeight = 18;
            float toolbarWidth = position.width - ContentMargin * 4;

            TabIndex = GUI.Toolbar(new Rect(ContentMargin, 0, toolbarWidth, tabsHeight), TabIndex, Tabs);
            var miniLabelRect = new Rect(0, tabsHeight + EditorGUIUtility.standardVerticalSpacing, position.width, EditorGUIUtility.singleLineHeight);

            //todo: toggle visibility of certain columns

            switch (TabIndex)
            {
                case (int)VariableManagerTab.Job:

                    if (JobTracker.FocusedJob != null)
                    {
                        EditorGUI.LabelField(miniLabelRect, string.Format("Total {0:N0} variables",
                            JobTracker.FocusedJob.Variables.Count), EditorStyles.miniLabel);
                    }

                    break;

                case (int)VariableManagerTab.Root:

                    EditorGUI.LabelField(miniLabelRect, string.Format("Discovered {0:N0} variables",
                        RootVariableDefinitions.RootVariables.Count), EditorStyles.miniLabel);
                    break;

                case (int)VariableManagerTab.External:

                    if (JobTracker.FocusedJob != null)
                    {
                        EditorGUI.LabelField(miniLabelRect, string.Format("Total {0:N0} references",
                            JobTracker.FocusedJob.ExternalVariableBanks.Count), EditorStyles.miniLabel);
                    }

                    break;
            }

            var buttonRect = new Rect(position.width - ContentMargin * 2 - 15 - ContentMargin, tabsHeight + 1, 20, 20);

            if (JobTracker.FocusedJob == null)
                return;

            GUI.enabled = CanEdit;

            if (TabIndex == (int)VariableManagerTab.Job)
            {
                if (GUI.Button(buttonRect, EditorGUIUtility.IconContent("Toolbar Plus"), EditorStyles.label))
                {
                    PopupWindow.Show(buttonRect, _newVariablePopup);
                }
            }
            else if (TabIndex == (int)VariableManagerTab.External)
            {
                if (GUI.Button(buttonRect, EditorGUIUtility.IconContent("Toolbar Plus"), EditorStyles.label))
                    CreateVariableBankReference();
            }

            GUI.enabled = true;
        }

        private static void CreateVariableBankReference(VariableBank variableBank = null)
        {
            var newVariableBank = Field<VariableBank>.Create(string.Empty, variableBank, typeof(VariableBank));
            JobTracker.FocusedJob.ExternalVariableBanks.Add((Field<VariableBank>)newVariableBank);
            JobTracker.SetJobDirty();
        }

        private Vector2 _externalVariablesScrollView = Vector2.zero;

        private void RenderExternalVariablesMenu()
        {
            if (JobTracker.FocusedJob == null)
            {
                RenderNoJobSelectedWarning();
                return;
            }

            if (JobTracker.FocusedJob.ExternalVariableBanks.Count == 0)
            {
                CustomGUI.RenderLargeCenteredLabel(TreeViewRect, new GUIContent("No references"));
            }
            else
            {
                GUILayout.BeginArea(TreeViewRect);
                _externalVariablesScrollView = EditorGUILayout.BeginScrollView(_externalVariablesScrollView, false, false, GUIStyle.none, GUI.skin.verticalScrollbar, GUIStyle.none);

                var variableBankIndexToRemove = -1;

                for (var i = 0; i < JobTracker.FocusedJob.ExternalVariableBanks.Count; i++)
                {
                    var variableBank = JobTracker.FocusedJob.ExternalVariableBanks[i];

                    EditorGUILayout.BeginHorizontal();

                    RenderVariableBankItem(variableBank);

                    if (GUILayout.Button("-", EditorStyles.miniButton, GUILayout.Width(16), GUILayout.Height(EditorGUIUtility.singleLineHeight)))
                    {
                        variableBankIndexToRemove = i;
                    }

                    EditorGUILayout.EndHorizontal();
                }

                if (variableBankIndexToRemove >= 0)
                {
                    JobTracker.FocusedJob.ExternalVariableBanks.RemoveAt(variableBankIndexToRemove);
                    JobTracker.SetJobDirty();
                }

                EditorGUILayout.EndScrollView();
                GUILayout.EndArea();
            }

            ProcessExternalVariablesMenuMouseEvents();
        }

        private void ProcessExternalVariablesMenuMouseEvents()
        {
            var currentEvent = Event.current;
            if (!TreeViewRect.Contains(currentEvent.mousePosition))
                return;

            if (DragAndDrop.objectReferences.Length == 0)
                return;

            DragAndDrop.visualMode = DragAndDropVisualMode.Generic;

            if (currentEvent.type != EventType.DragPerform)
                return;

            foreach (var objectReference in DragAndDrop.objectReferences)
            {
                var variableBank = objectReference as VariableBank;
                if (variableBank == null)
                    continue;

                CreateVariableBankReference(variableBank);
            }
        }

        private static void RenderVariableBankItem(BaseField variableBank)
        {
            VariableBankDrawer.Render(GUIContent.none, variableBank);
        }

        private void OnNewVariableCreated(BaseField newVariable)
        {
            JobTracker.FocusedJob.Variables.Add(newVariable);
            _jobVariablesTreeView.AddVariable(newVariable);
            JobTracker.SetJobDirty();
        }

        private void OnJobVariableDeleted(BaseField variable)
        {
            JobTracker.FocusedJob.Variables.Remove(variable);
            JobTracker.SetJobDirty();
        }

        private void RenderBuiltInVariablesMenu()
        {
            if (_rootVariablesTreeView != null)
                _rootVariablesTreeView.OnGUI(TreeViewRect);
        }

        private void RenderCustomVariablesMenu()
        {
            if (JobTracker.FocusedJob == null)
            {
                RenderNoJobSelectedWarning();
                return;
            }

            if (_jobVariablesTreeView != null)
                _jobVariablesTreeView.OnGUI(TreeViewRect);
        }

        private void RenderNoJobSelectedWarning()
        {
            CustomGUI.RenderLargeCenteredLabel(TreeViewRect, new GUIContent("No Job has been selected"));
        }

        private static IList<VariableTreeElement> GetVariableElements(List<BaseField> fields, bool isRootVariable)
        {
            var items = new List<VariableTreeElement> {VariableTreeElement.Root()};

            if (fields == null)
                return items;

            for (var i = 0; i < fields.Count; i++)
            {
                var variableField = fields[i];
                var variableTreeElement = new VariableTreeElement(i + 1, 0, variableField, isRootVariable);
                items.Add(variableTreeElement);
            }

            return items;
        }
    }
}