using System.Collections.Generic;
using UnityEngine;
using HardCodeLab.RockTomate.Core.Data;
using HardCodeLab.RockTomate.Editor.Attributes;
using UnityEditor;

namespace HardCodeLab.RockTomate.Editor.Controls.Collections
{
    [FieldDrawerTarget(typeof(Dictionary<,>))]
    public class DictionaryDrawer : FieldDrawer
    {
        /// <inheritdoc />
        public override void Render(GUIContent content, BaseField field)
        {
            EditorGUILayout.LabelField(content);
        }

        /// <inheritdoc />
        public override void Render(Rect rect, GUIContent content, BaseField field)
        {
            EditorGUILayout.LabelField(content);
        }

        /// <inheritdoc />
        public override object Render(GUIContent content, object value, FormulaCollection formulaCollection)
        {
            EditorGUILayout.LabelField(content);
            return value;
        }

        /// <inheritdoc />
        public override object Render(Rect rect, GUIContent content, object value, FormulaCollection formulaCollection)
        {
            EditorGUILayout.LabelField(content);
            return value;
        }
    }
}