using HardCodeLab.RockTomate.Core.Data;
using UnityEditor;
using UnityEngine;

namespace HardCodeLab.RockTomate.Editor.Controls
{
    public class FloatDrawer : FieldDrawer<float>
    {
        /// <inheritdoc />
        protected override float OnRender(GUIContent content, float value, FormulaCollection formulaCollection)
        {
            return EditorGUILayout.FloatField(content, value);
        }

        /// <inheritdoc />
        protected override float OnRender(Rect rect, GUIContent content, float value)
        {
            return EditorGUI.FloatField(rect, content, value);
        }
    }
}