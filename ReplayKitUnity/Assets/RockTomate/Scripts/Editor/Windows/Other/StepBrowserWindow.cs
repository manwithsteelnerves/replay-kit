using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEditor.IMGUI.Controls;
using HardCodeLab.RockTomate.Core.Helpers;
using HardCodeLab.RockTomate.Core.Managers;
using HardCodeLab.RockTomate.Core.Metadata;
using HardCodeLab.RockTomate.Core.Extensions;
using HardCodeLab.RockTomate.Editor.Styles;
using HardCodeLab.RockTomate.Editor.Helpers;
using HardCodeLab.RockTomate.Editor.Managers;

namespace HardCodeLab.RockTomate.Editor.Windows
{
    /// <summary>
    /// Used to browse through all the steps. Also used to add Steps into target job.
    /// </summary>
    public class StepBrowserWindow : EditorWindow
    {
        private const float Spacing = 5;
        private const float StepItemHeight = 18;
        private const float MouseDragTolerance = 8;
        public const string StepTypeDragDataHandle = "STEP_TYPE_DRAG_HANDLE";

        private static bool _initialized;

        private Type _focusedStepType;
        private Vector2 _stepsScrollView;
        private Vector2 _lastMouseClickPos;
        private static StepBrowserWindow _stepBrowser;

        private SearchField _searchField;
        private static string _searchFieldText = string.Empty;

        private static int _resultCount;
        private static List<string> _stepCategories;
        private readonly Dictionary<string, List<Type>> _filteredResults = new Dictionary<string, List<Type>>();

        private float SearchBarWidth
        {
            get
            {
#if UNITY_2019_3_OR_NEWER
                return position.width - Spacing;
#else
                return position.width - Spacing * 2;
#endif
            }
        }

        private void OnEnable()
        {
            _stepCategories = StepMetadataManager.GetAllStepCategories();
        }

        public static void InitWindow()
        {
            _initialized = false;
            _stepBrowser = GetWindow<StepBrowserWindow>(InternalEditorTypes.SceneHierarchyWindowType);
            _stepBrowser.minSize = new Vector2(275, 150);
            _stepBrowser.titleContent = new GUIContent("Step Browser");
            _stepBrowser.Show(true);
        }

        private void Init()
        {
            if (_searchField == null)
                _initialized = false;

            if (_initialized)
                return;

            _searchField = new SearchField();
            StepMetadataManager.GetAllStepTypes();
            FilterResults();
            _initialized = true;
        }

        private void OnGUI()
        {
            Init();

            EditorGUI.BeginChangeCheck();

            _searchFieldText = _searchField.OnGUI(new Rect(Spacing, Spacing, SearchBarWidth, EditorGUIUtility.singleLineHeight), _searchFieldText);

            if (EditorGUI.EndChangeCheck())
                FilterResults();

            GUILayout.BeginArea(new Rect(Spacing, EditorGUIUtility.singleLineHeight + Spacing * 2, position.width - Spacing, position.height - EditorGUIUtility.singleLineHeight - Spacing * 2));
            EditorGUILayout.BeginVertical();

            if (!string.IsNullOrEmpty(_searchFieldText))
            {
                var resultMessage = _resultCount > 0
                    ? string.Format("Found {0:N0} {1}", _resultCount, _resultCount == 1 ? "result" : "results")
                    : "No results";

                EditorGUILayout.LabelField(resultMessage, EditorStyles.miniLabel);
            }
            else
            {
                EditorGUILayout.LabelField(string.Format("Discovered {0:N0} steps", _resultCount), EditorStyles.miniLabel);
            }

            _stepsScrollView = EditorGUILayout.BeginScrollView(_stepsScrollView);

            RenderSteps();

            EditorGUILayout.EndScrollView();
            EditorGUILayout.EndVertical();
            GUILayout.EndArea();
        }

        private void RenderSteps()
        {
            foreach (var stepCategory in _stepCategories)
            {
                List<Type> filteredSteps;
                if (!_filteredResults.TryGetValue(stepCategory, out filteredSteps))
                    continue;

                if (filteredSteps.Count == 0)
                    continue;

                EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
                EditorGUILayout.LabelField(stepCategory);
                EditorGUILayout.EndHorizontal();

                foreach (var stepType in filteredSteps)
                {
                    var stepMetadata = StepMetadataManager.GetMetadata(stepType);
                    RenderStepItem(stepType, stepMetadata);
                }
            }
        }

        private void RenderStepItem(Type stepType, StepMetadata stepMetadata)
        {
            var isSelected = _focusedStepType == stepType;
            var guiStyle = CustomStyles.GetButtonListItemStyle(isSelected);

            var rect = EditorGUILayout.BeginHorizontal();
            var guiContent = new GUIContent(stepMetadata.Name, stepMetadata.Description);

            EditorGUILayout.LabelField(guiContent, guiStyle, GUILayout.Height(StepItemHeight));

            EditorGUILayout.EndHorizontal();

            ProcessMouseEvents(rect, stepType, stepMetadata);
        }

        private void ProcessMouseEvents(Rect rect, Type stepType, StepMetadata stepMetadata)
        {
            var currentEvent = Event.current;
            if (!rect.Contains(currentEvent.mousePosition))
                return;

            switch (currentEvent.type)
            {
                case EventType.MouseDown:
                    _lastMouseClickPos = currentEvent.mousePosition;
                    _focusedStepType = stepType;

                    // if step item has been double-clicked
                    if (currentEvent.clickCount == 2)
                    {
                        if (JobTracker.FocusedJob != null && !JobTracker.IsFocusedJobRunning)
                        {
                            JobEditorWindow jobEditorWindow;
                            if (EditorUtils.TryGetWindow(out jobEditorWindow))
                            {
                                jobEditorWindow.CreateAndInsertStep(stepType);
                            }
                        }
                    }

                    Repaint();
                    break;

                case EventType.MouseDrag:

                    if (JobSessionController.IsSessionRunning)
                        break;

                    if (Vector2.Distance(_lastMouseClickPos, currentEvent.mousePosition) <= MouseDragTolerance)
                        break;

                    DragAndDrop.PrepareStartDrag();
                    DragAndDrop.SetGenericData(StepTypeDragDataHandle, stepType);
                    DragAndDrop.visualMode = DragAndDropVisualMode.Generic;
                    DragAndDrop.StartDrag(stepMetadata.Name);
                    
                    break;
            }
        }

        private static bool MatchesSearchResults(StepMetadata stepMetadata, string searchQuery)
        {
            var stepName = stepMetadata.Name.AlphanumOnly();
            return stepName.Contains(searchQuery, StringComparison.OrdinalIgnoreCase);
        }

        private void FilterResults()
        {
            _filteredResults.Clear();
            _resultCount = 0;

            var searchQuery = _searchFieldText.AlphanumOnly();

            foreach (var stepCategory in _stepCategories)
            {
                List<Type> filteredSteps;

                if (!searchQuery.IsNullOrWhiteSpace())
                {
                    filteredSteps = StepMetadataManager.GetStepTypesByCategory(stepCategory)
                        .ToList(stepType =>
                        {
                            var stepMetadata = StepMetadataManager.GetMetadata(stepType);
                            return MatchesSearchResults(stepMetadata, searchQuery);
                        });
                }
                else
                {
                    filteredSteps = StepMetadataManager.GetStepTypesByCategory(stepCategory);
                }

                _filteredResults.Add(stepCategory, filteredSteps);
                _resultCount += filteredSteps.Count;
            }
        }
    }
}