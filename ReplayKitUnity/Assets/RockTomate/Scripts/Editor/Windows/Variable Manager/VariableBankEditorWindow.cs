using System;
using UnityEditor;
using UnityEngine;
using System.Collections.Generic;
using UnityEditor.IMGUI.Controls;
using HardCodeLab.RockTomate.Core.Data;
using HardCodeLab.RockTomate.Editor.Popups;
using HardCodeLab.RockTomate.Editor.Controls;

namespace HardCodeLab.RockTomate.Editor.Windows
{
    public class VariableBankEditorWindow : EditorWindow
    {
        private VariablesTreeView _variablesTreeView;
        private MultiColumnHeaderState _multiColumnHeaderState;
        private TreeViewState _treeViewState;
        private VariableBank _targetVariableBank;

        private bool _hasInitialized;
        private VariableCreationPopup _newVariablePopup;

        private const float ContentMargin = 3;
        private const string BaseWindowTitle = "Variable Bank Editor";

        private Rect TreeViewRect
        {
            get
            {
                return new Rect(ContentMargin, ContentMargin + EditorGUIUtility.singleLineHeight, position.width - ContentMargin * 2, position.height - EditorGUIUtility.singleLineHeight - ContentMargin * 2);
            }
        }

        public VariableBank TargetVariableBank
        {
            get { return _targetVariableBank; }
            set
            {
                _targetVariableBank = value;
                OnNewVariableBankSet();
            }
        }

        private string WindowTitle
        {
            get
            {
                if (TargetVariableBank == null)
                    return BaseWindowTitle;

                return string.Format("{0} - {1}", BaseWindowTitle, TargetVariableBank.name);
            }
        }

        public static void InitWindow(VariableBank variableBank)
        {
            var window = GetWindow<VariableBankEditorWindow>(true, BaseWindowTitle);
            window.TargetVariableBank = variableBank;
            window.minSize = new Vector2(275, 150);
            window.Show();
        }

        private void Init()
        {
            if (_hasInitialized || _variablesTreeView != null)
                return;

            if (_treeViewState == null)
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

            var variablesTreeModel = new TreeModel<VariableTreeElement>(GetVariableElements(TargetVariableBank.Variables));
            _variablesTreeView = new VariablesTreeView(_treeViewState, variablesColumnHeader, variablesTreeModel);

            _newVariablePopup = new VariableCreationPopup();
            _variablesTreeView.VariableDeleted += OnVariableDeleted;
            _newVariablePopup.VariableCreated += OnNewVariableCreated;

            _hasInitialized = true;
        }

        private void OnVariableDeleted(BaseField variable)
        {
            TargetVariableBank.Variables.Remove(variable);
            EditorUtility.SetDirty(TargetVariableBank);
        }

        private void OnNewVariableCreated(BaseField newVariable)
        {
            TargetVariableBank.Variables.Add(newVariable);
            _variablesTreeView.AddVariable(newVariable);
            EditorUtility.SetDirty(TargetVariableBank);
        }

        private void OnNewVariableBankSet()
        {
            _variablesTreeView = null;
            _hasInitialized = false;
        }

        private void OnGUI()
        {
            titleContent = new GUIContent(WindowTitle);

            if (TargetVariableBank == null)
                Close();

            Init();
            RenderToolBar();
            RenderVariableTreeView();
        }

        private void RenderToolBar()
        {
            const float tabsHeight = 0;
            var miniLabelRect = new Rect(ContentMargin, tabsHeight + EditorGUIUtility.standardVerticalSpacing, position.width, EditorGUIUtility.singleLineHeight);

            if (TargetVariableBank != null)
                EditorGUI.LabelField(miniLabelRect, string.Format("Total {0:N0} variables", TargetVariableBank.Variables.Count), EditorStyles.miniLabel);

            var buttonRect = new Rect(position.width - ContentMargin * 2 - 15 - ContentMargin, tabsHeight + 1, 20, 20);
            if (GUI.Button(buttonRect, EditorGUIUtility.IconContent("Toolbar Plus"), EditorStyles.label))
                PopupWindow.Show(buttonRect, _newVariablePopup);
        }

        private void RenderVariableTreeView()
        {
            EditorGUI.BeginChangeCheck();

            if (_variablesTreeView != null)
                _variablesTreeView.OnGUI(TreeViewRect);

            if (EditorGUI.EndChangeCheck())
            {
                if (TargetVariableBank != null)
                    EditorUtility.SetDirty(TargetVariableBank);
            }
        }

        private static IList<VariableTreeElement> GetVariableElements(IList<BaseField> fields)
        {
            var items = new List<VariableTreeElement> { VariableTreeElement.Root() };

            if (fields == null)
                return items;

            for (var i = 0; i < fields.Count; i++)
            {
                var variableField = fields[i];
                var variableTreeElement = new VariableTreeElement(i + 1, 0, variableField, false);
                items.Add(variableTreeElement);
            }

            return items;
        }

        private void OnDestroy()
        {
            AssetDatabase.SaveAssets();
        }
    }
}