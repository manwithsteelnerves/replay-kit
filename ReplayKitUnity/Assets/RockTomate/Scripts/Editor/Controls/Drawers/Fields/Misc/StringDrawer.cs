using HardCodeLab.RockTomate.Core.Data;
using UnityEditor;
using UnityEngine;

namespace HardCodeLab.RockTomate.Editor.Controls
{
    public class StringDrawer : FieldDrawer<string>
    {
        /// <inheritdoc />
        protected override string OnRender(GUIContent content, string value, FormulaCollection formulaCollection)
        {
            return EditorGUILayout.TextField(content, value);
        }

        /// <inheritdoc />
        protected override string OnRender(Rect rect, GUIContent content, string value)
        {
            return EditorGUI.TextField(rect, content, value);
        }
    }
}