using HardCodeLab.RockTomate.Core.Data;
using UnityEditor;
using UnityEngine;

namespace HardCodeLab.RockTomate.Editor.Controls
{
    public class BoundsDrawer : FieldDrawer<Bounds>
    {
        /// <inheritdoc />
        protected override Bounds OnRender(GUIContent content, Bounds value, FormulaCollection formulaCollection)
        {
            return EditorGUILayout.BoundsField(content, value);
        }

        /// <inheritdoc />
        protected override Bounds OnRender(Rect rect, GUIContent content, Bounds value)
        {
            return EditorGUI.BoundsField(rect, content, value);
        }
    }
}