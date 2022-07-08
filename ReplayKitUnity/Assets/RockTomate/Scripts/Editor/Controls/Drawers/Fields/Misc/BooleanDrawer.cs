using UnityEditor;
using UnityEngine;
using HardCodeLab.RockTomate.Core.Data;

namespace HardCodeLab.RockTomate.Editor.Controls
{
    public class BooleanDrawer : FieldDrawer<bool>
    {
        /// <inheritdoc />
        protected override bool OnRender(GUIContent content, bool value, FormulaCollection formulaCollection)
        {
            return EditorGUILayout.Toggle(content, value);
        }

        /// <inheritdoc />
        protected override bool OnRender(Rect rect, GUIContent content, bool value)
        {
            return EditorGUI.Toggle(rect, content, value);
        }
    }
}