using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using HardCodeLab.RockTomate.Core.Data;
using HardCodeLab.RockTomate.Editor.Styles;
using HardCodeLab.RockTomate.Core.Extensions;
using HardCodeLab.RockTomate.Editor.Attributes;
using HardCodeLab.RockTomate.Editor.Helpers;

namespace HardCodeLab.RockTomate.Editor.Controls.Collections
{
    [FieldDrawerTarget(typeof(IEnumerable))]
    public class CollectionDrawer : FieldDrawer
    {
        /// <inheritdoc />
        public override void Render(Rect rect, GUIContent content, BaseField field)
        {
            EditorGUI.LabelField(rect, "Collection drawer not supported like that.");
        }

        /// <inheritdoc />
        public override void Render(GUIContent content, BaseField field)
        {
            EditorGUILayout.LabelField("Collection drawer not supported like that.");
        }

        public override object Render(GUIContent content, object value, FormulaCollection formulaCollection)
        {
            var valueType = ReturnType;

            if (!valueType.IsCollectionArrayType())
            {
                EditorGUILayout.LabelField(string.Format("[{0}] Supplied type ({1}) is not a collection!", content.text, valueType.Namespace));
                return value;
            }

            // initialize a collection if it hasn't been initialized before
            if (value == null)
            {
                value = valueType.IsArray
                    ? Activator.CreateInstance(ReturnType, 0)
                    : Activator.CreateInstance(ReturnType);

                GUI.changed = true;
            }

            var isDirty = false;
            var collection = (IEnumerable)value;
            var itemType = valueType.GetListItemType();
            var listType = typeof(List<>).MakeGenericType(itemType);
            var list = (IList)Activator.CreateInstance(listType, collection);
            var itemTypeDrawer = EditorDrawerResolver.GetFieldDrawer(itemType);

            EditorGUI.BeginChangeCheck();

            EditorGUILayout.BeginVertical();

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField(new GUIContent(string.Format("{0} ({1})", content.text, list.Count), content.tooltip));

            if (GUILayout.Button(new GUIContent("Add", "Add item to the list."), EditorStyles.miniButton, GUILayout.Width(35), GUILayout.Height(EditorGUIUtility.singleLineHeight)))
            {
                list.Add(itemType.MakeDefaultValue());
                formulaCollection.ChildFormulas.Add(Formula.Create(itemType));
                isDirty = true;
            }

            EditorGUILayout.EndHorizontal();

            EditorGUI.indentLevel++;

            for (int i = 0; i < list.Count; i++)
            {
                var formula = formulaCollection.ChildFormulas[i];
                var guiContent = new GUIContent(string.Format("[{0}]", i));

                EditorGUILayout.BeginHorizontal();

                if (!formula.Enabled)
                {
                    list[i] = itemTypeDrawer.Render(guiContent, list[i], formulaCollection);
                }
                else
                {
                    CustomGUI.RenderFormulaField(guiContent, ref formula);
                }

                CustomGUI.RenderFormulaToggleButton(ref formula);

                if (GUILayout.Button("-", EditorStyles.miniButton, GUILayout.Width(EditorGUIUtility.singleLineHeight), GUILayout.Height(EditorGUIUtility.singleLineHeight)))
                {
                    list.RemoveAt(i);
                    formulaCollection.ChildFormulas.RemoveAt(i);
                    isDirty = true;
                }

                EditorGUILayout.EndHorizontal();
            }

            EditorGUILayout.EndVertical();

            EditorGUI.indentLevel--;

            isDirty |= EditorGUI.EndChangeCheck();

            if (isDirty)
            {
                if (valueType.IsArray)
                {
                    return itemType.MakeArray(list);
                }

                return list;
            }

            return value;
        }

        /// <inheritdoc />
        public override object Render(Rect rect, GUIContent content, object value, FormulaCollection formulaCollection)
        {
            EditorGUI.LabelField(rect, string.Format("[{0}] Collections cannot be rendered in rect space.", content.text));
            return value;
        }
    }
}