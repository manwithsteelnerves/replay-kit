using HardCodeLab.RockTomate.Core.Data;
using UnityEditor;
using UnityEngine;

namespace HardCodeLab.RockTomate.Editor.Controls
{
    public class DoubleDrawer : FieldDrawer<double>
    {
        /// <inheritdoc />
        protected override double OnRender(GUIContent content, double value, FormulaCollection formulaCollection)
        {
            return EditorGUILayout.DoubleField(content, value);
        }

        /// <inheritdoc />
        protected override double OnRender(Rect rect, GUIContent content, double value)
        {
            return EditorGUI.DoubleField(rect, content, value);
        }
    }
}