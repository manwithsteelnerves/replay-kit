#if UNITY_2018_1_OR_NEWER
using HardCodeLab.RockTomate.Core.Data;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace HardCodeLab.RockTomate.Editor.Controls
{
    public class Vector2IntDrawer : FieldDrawer<Vector2Int>
    {
        /// <inheritdoc />
        protected override Vector2Int OnRender(GUIContent content, Vector2Int value, FormulaCollection formulaCollection)
        {
            return EditorGUILayout.Vector2IntField(content, value);
        }

        /// <inheritdoc />
        protected override Vector2Int OnRender(Rect rect, GUIContent content, Vector2Int value)
        {
            return EditorGUI.Vector2IntField(rect, content, value);
        }
    }
}
#endif