using System;
using UnityEditor;
using UnityEngine;
using HardCodeLab.RockTomate.Core.Data;
using HardCodeLab.RockTomate.Core.Enums;

namespace HardCodeLab.RockTomate.Editor.Controls
{
    /// <summary>
    /// Used to render condition collection
    /// </summary>
    public class ConditionCollectionDrawer : FieldDrawer<ConditionCollection>
    {
        private readonly ConditionDrawer _conditionDrawer = new ConditionDrawer();

        /// <inheritdoc />
        protected override ConditionCollection OnRender(GUIContent content, ConditionCollection value, FormulaCollection formulaCollection)
        {
            EditorGUILayout.BeginVertical();

            value.JoiningOperatorType = (LogicalOperatorType)EditorGUILayout.EnumPopup("Joining Operator", value.JoiningOperatorType);

            if (GUILayout.Button("Add Condition..."))
                ShowAddConditionMenu(value);

            EditorGUIUtility.labelWidth = 1;

            if (value.Conditions.Count == 0)
                EditorGUILayout.HelpBox("No conditions added. Will always evaluate to \"True\".", MessageType.Info);
            
            for (var i = 0; i < value.Conditions.Count; i++)
            {
                EditorGUILayout.BeginHorizontal();
                value.Conditions[i] = (Condition)_conditionDrawer.Render(GUIContent.none, value.Conditions[i], formulaCollection);

                if (GUILayout.Button("-", EditorStyles.miniButton, GUILayout.Width(16), GUILayout.Height(EditorGUIUtility.singleLineHeight)))
                    RemoveCondition(value, i);

                EditorGUILayout.EndHorizontal();
            }

            EditorGUILayout.Space();

            EditorGUIUtility.labelWidth = 0;

            EditorGUILayout.EndVertical();

            return value;
        }

        /// <inheritdoc />
        protected override ConditionCollection OnRender(Rect rect, GUIContent content, ConditionCollection value)
        {
            EditorGUI.LabelField(rect, "Condition Collection cannot be rendered in rect.");
            return value;
        }

        private void ShowAddConditionMenu(ConditionCollection conditionCollection)
        {
            var menu = new GenericMenu();

            menu.AddItem(new GUIContent("Float Condition"), false, delegate
            {
                AddCondition(conditionCollection, new FloatCondition());
            });

            menu.AddItem(new GUIContent("Integer Condition"), false, delegate
            {
                AddCondition(conditionCollection, new IntCondition());
            });

            menu.AddItem(new GUIContent("Boolean Condition"), false, delegate
            {
                AddCondition(conditionCollection, new BoolCondition());
            });

            menu.AddItem(new GUIContent("String Condition"), false, delegate
            {
                AddCondition(conditionCollection, new StringCondition());
            });

            menu.AddSeparator(string.Empty);
            
            menu.AddItem(new GUIContent("Custom Condition"), false, delegate
            {
                AddCondition(conditionCollection, new CustomCondition());
            });

            menu.ShowAsContext();
        }

        private void RemoveCondition(ConditionCollection conditionCollection, int conditionIndex)
        {
            conditionCollection.Conditions.RemoveAt(conditionIndex);
        }

        private void AddCondition(ConditionCollection conditionCollection, Condition newCondition)
        {
            conditionCollection.Conditions.Add(newCondition);
        }
    }
}