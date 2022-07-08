using UnityEditor;
using UnityEngine;
using HardCodeLab.RockTomate.Core.Data;

namespace HardCodeLab.RockTomate.Editor.Controls
{
    public class IntDrawer : FieldDrawer<int>
    {
        /// <inheritdoc />
        protected override int OnRender(GUIContent content, int value, FormulaCollection formulaCollection)
        {
            return EditorGUILayout.IntField(content, value);
        }

        /// <inheritdoc />
        protected override int OnRender(Rect rect, GUIContent content, int value)
        {
            return EditorGUI.IntField(rect, content, value);
        }
    }
}