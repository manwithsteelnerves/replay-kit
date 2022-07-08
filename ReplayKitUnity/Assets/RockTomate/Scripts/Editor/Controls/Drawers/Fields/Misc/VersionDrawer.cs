using UnityEditor;
using UnityEngine;
using HardCodeLab.RockTomate.Core.Data;

namespace HardCodeLab.RockTomate.Editor.Controls
{
    public class VersionDrawer : FieldDrawer<Version>
    {
        /// <inheritdoc />
        protected override Version OnRender(GUIContent content, Version value, FormulaCollection formulaCollection)
        {
            EditorGUI.BeginChangeCheck();

            var str = EditorGUILayout.DelayedTextField(content, value.ToString());

            if (EditorGUI.EndChangeCheck())
                value.Set(str);

            return value;
        }

        /// <inheritdoc />
        protected override Version OnRender(Rect rect, GUIContent content, Version value)
        {
            EditorGUI.BeginChangeCheck();

            var str = EditorGUI.DelayedTextField(rect, content, value.ToString());

            if (EditorGUI.EndChangeCheck())
                value.Set(str);

            return value;
        }
    }
}