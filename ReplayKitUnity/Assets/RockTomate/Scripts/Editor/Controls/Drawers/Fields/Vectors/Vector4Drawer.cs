using HardCodeLab.RockTomate.Core.Data;
using UnityEditor;
using UnityEngine;

namespace HardCodeLab.RockTomate.Editor.Controls
{
    public class Vector4Drawer : FieldDrawer<Vector4>
    {
        /// <inheritdoc />
        protected override Vector4 OnRender(GUIContent content, Vector4 value, FormulaCollection formulaCollection)
        {
            return EditorGUILayout.Vector4Field(content, value);
        }

        /// <inheritdoc />
        protected override Vector4 OnRender(Rect rect, GUIContent content, Vector4 value)
        {
            return EditorGUI.Vector4Field(rect, content, value);
        }
    }
}