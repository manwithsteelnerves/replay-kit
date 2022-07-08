#if UNITY_2018_1_OR_NEWER
using System.Collections.Generic;
using HardCodeLab.RockTomate.Core.Data;
using UnityEditor;
using UnityEngine;

namespace HardCodeLab.RockTomate.Editor.Controls
{
    public class Vector3IntDrawer : FieldDrawer<Vector3Int>
    {
        /// <inheritdoc />
        protected override Vector3Int OnRender(GUIContent content, Vector3Int value, FormulaCollection formulaCollection)
        {
            return EditorGUILayout.Vector3IntField(content, value);
        }

        /// <inheritdoc />
        protected override Vector3Int OnRender(Rect rect, GUIContent content, Vector3Int value)
        {
            return EditorGUI.Vector3IntField(rect, content, value);
        }
    }
}
#endif