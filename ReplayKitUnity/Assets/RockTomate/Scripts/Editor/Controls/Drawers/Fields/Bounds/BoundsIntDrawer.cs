#if UNITY_2018_1_OR_NEWER
using System.Collections.Generic;
using HardCodeLab.RockTomate.Core.Data;
using UnityEditor;
using UnityEngine;

namespace HardCodeLab.RockTomate.Editor.Controls
{
    public class BoundsIntDrawer : FieldDrawer<BoundsInt>
    {
        /// <inheritdoc />
        protected override BoundsInt OnRender(GUIContent content, BoundsInt value, FormulaCollection formulaCollection)
        {
            return EditorGUILayout.BoundsIntField(content, value);
        }

        /// <inheritdoc />
        protected override BoundsInt OnRender(Rect rect, GUIContent content, BoundsInt value)
        {
            return EditorGUI.BoundsIntField(rect, content, value);
        }
    }
}
#endif