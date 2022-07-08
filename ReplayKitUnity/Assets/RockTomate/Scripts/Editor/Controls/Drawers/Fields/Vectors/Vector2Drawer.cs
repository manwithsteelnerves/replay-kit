using HardCodeLab.RockTomate.Core.Data;
using UnityEditor;
using UnityEngine;

namespace HardCodeLab.RockTomate.Editor.Controls
{
    public class Vector2Drawer : FieldDrawer<Vector2>
    {
        /// <inheritdoc />
        protected override Vector2 OnRender(GUIContent content, Vector2 value, FormulaCollection formulaCollection)
        {
            return EditorGUILayout.Vector2Field(content, value);
        }

        /// <inheritdoc />
        protected override Vector2 OnRender(Rect rect, GUIContent content, Vector2 value)
        {
            return EditorGUI.Vector2Field(rect, content, value);
        }
    }
}