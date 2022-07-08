using UnityEngine;
using UnityEditor;
using UnityEditor.Callbacks;
using HardCodeLab.RockTomate.Core.Data;
using HardCodeLab.RockTomate.Editor.Windows;

namespace HardCodeLab.RockTomate.Editor.Inspectors
{
    /// <summary>
    /// Renders custom inspector GUI for VariableBank ScriptableObject inspector view.
    /// </summary>
    [CustomEditor(typeof(VariableBank))]
    public class VariableBankCustomInspector : UnityEditor.Editor
    {
        private VariableBank TargetJob
        {
            get { return target as VariableBank; }
        }

        /// <inheritdoc />
        public override void OnInspectorGUI()
        {
            if (TargetJob == null)
                return;

            if (GUILayout.Button("Open in Variable Bank Editor", GUILayout.Height(30)))
            {
                OpenVariableBank(TargetJob);
            }
        }

        private static void OpenVariableBank(VariableBank variableBank)
        {
            VariableBankEditorWindow.InitWindow(variableBank);
        }

        [OnOpenAsset]
        private static bool OpenJobAsset(int instanceId, int line)
        {
            var variableBank = EditorUtility.InstanceIDToObject(instanceId) as VariableBank;
            if (variableBank == null)
                return false;

            OpenVariableBank(variableBank);
            return true;
        }
    }
}