using UnityEditor;
using UnityEngine;
using HardCodeLab.RockTomate.Core.Data;

namespace HardCodeLab.RockTomate.Editor.Controls
{
    public class ObjectDrawer : FieldDrawer<Object>
    {
        /// <inheritdoc />
        protected override Object OnRender(GUIContent content, Object value, FormulaCollection formulaCollection)
        {
            return EditorGUILayout.ObjectField(content, value, ReturnType, true);
        }

        /// <inheritdoc />
        protected override Object OnRender(Rect rect, GUIContent content, Object value)
        {
            return EditorGUI.ObjectField(rect, content, value, ReturnType, true);
        }
    }
}