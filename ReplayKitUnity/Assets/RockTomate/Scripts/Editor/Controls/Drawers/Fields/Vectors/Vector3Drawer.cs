using HardCodeLab.RockTomate.Core.Data;
using UnityEditor;
using UnityEngine;

namespace HardCodeLab.RockTomate.Editor.Controls
{
    public class Vector3Drawer : FieldDrawer<Vector3>
    {
        /// <inheritdoc />
        protected override Vector3 OnRender(GUIContent content, Vector3 value, FormulaCollection formulaCollection)
        {
            return EditorGUILayout.Vector3Field(content, value);
        }

        /// <inheritdoc />
        protected override Vector3 OnRender(Rect rect, GUIContent content, Vector3 value)
        {
            return EditorGUI.Vector3Field(rect, content, value);
        }
    }
}