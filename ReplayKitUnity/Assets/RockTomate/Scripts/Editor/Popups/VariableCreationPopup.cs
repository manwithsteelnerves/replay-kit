using System;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using HardCodeLab.RockTomate.Core.Data;
using HardCodeLab.RockTomate.Editor.Styles;
using HardCodeLab.RockTomate.Core.Managers;
using HardCodeLab.RockTomate.Core.Delegates;
using HardCodeLab.RockTomate.Core.Definitions;
using Version = HardCodeLab.RockTomate.Core.Data.Version;

namespace HardCodeLab.RockTomate.Editor.Popups
{
    public sealed class VariableCreationPopup : PopupWindowContent
    {
        private static int _variableTypeIndex;
        private static string _newVariableName = string.Empty;
        private bool _lastNameValid = false;

        private static readonly Dictionary<string, Func<string, BaseField>> VariableTypes =
            new Dictionary<string, Func<string, BaseField>>
        {
            { "String", CreateVariable<string> },
            { "Boolean", CreateVariable<bool> },
            { "Integer", CreateVariable<int> },
            { "Double", CreateVariable<double> },
            { "Float", CreateVariable<float> },
            { "Version", CreateVariable<Version> },
            { "Scene", CreateVariable<UnityScene> },
            { "GameObject", CreateVariable<UnityGameObject> },
        };

        private static readonly string[] VariableTypeNames = VariableTypes.Keys.ToArray();

        public Func<string, bool> VariableNameValidationCallback;

        public event VariableEvent VariableCreated;

        private bool IsVariableNameValid
        {
            get
            {
                if (string.IsNullOrEmpty(_newVariableName))
                    return false;

                if (!RegexDefinitions.ValidVariableCharacters.IsMatch(_newVariableName))
                    return false;

                if (VariableNameValidationCallback == null)
                    return true;

                return VariableNameValidationCallback(_newVariableName);
            }
        }

        /// <summary>
        /// Creates a new instance of the window
        /// </summary>
        /// <param name="variableNameValidationCallback">Job variable name checker callback.</param>
        public VariableCreationPopup(Func<string, bool> variableNameValidationCallback = null)
        {
            VariableNameValidationCallback = variableNameValidationCallback;
        }

        /// <inheritdoc />
        public override void OnGUI(Rect rect)
        {
            EditorGUIUtility.labelWidth = 40;

            EditorGUILayout.LabelField("Create Variable", EditorStyles.boldLabel);

            EditorGUI.BeginChangeCheck();

            _newVariableName = EditorGUILayout.TextField(new GUIContent("Name"), _newVariableName);

            if (EditorGUI.EndChangeCheck())
                _lastNameValid = IsVariableNameValid;

            if (_lastNameValid)
            {
                GUILayout.Space(EditorGUIUtility.singleLineHeight + CustomStyles.ErrorMessageLabel.margin.bottom);
            }
            else
            {
                EditorGUILayout.LabelField("Invalid variable name", CustomStyles.ErrorMessageLabel);
            }

            _variableTypeIndex = EditorGUILayout.Popup("Type", _variableTypeIndex, VariableTypeNames);

            GUI.enabled = _lastNameValid;

            if (GUILayout.Button("Create"))
                OnNewVariableCreation();

            GUI.enabled = true;

            EditorGUIUtility.labelWidth = 0;

            ProcessKeyEvents();
        }

        private void ProcessKeyEvents()
        {
            var currentEvent = Event.current;

            if (currentEvent.keyCode == KeyCode.Return)
                OnNewVariableCreation();
        }

        private void OnNewVariableCreation()
        {
            if (!IsVariableNameValid)
                return;

            string variableTypeName = VariableTypeNames[_variableTypeIndex];
            var newVariable = VariableTypes[variableTypeName].Invoke(_newVariableName);

            OnVariableCreated(newVariable);

            _variableTypeIndex = 0;
            _newVariableName = string.Empty;

            editorWindow.Close();
        }

        private static BaseField CreateVariable<T>(string variableName)
        {
            if (JobSessionController.IsSessionRunning)
                return null;

            var newVar = Field<T>.Create(variableName, default(T));
            return newVar;
        }

        /// <inheritdoc />
        public override Vector2 GetWindowSize()
        {
            return new Vector2(200, 110);
        }

        private void OnVariableCreated(BaseField variable)
        {
            if (VariableCreated != null)
                VariableCreated.Invoke(variable);
        }
    }
}