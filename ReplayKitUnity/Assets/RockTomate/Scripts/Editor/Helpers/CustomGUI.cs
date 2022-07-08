using System;
using UnityEngine;
using UnityEditor;
using HardCodeLab.RockTomate.Core.Data;
using HardCodeLab.RockTomate.Editor.Styles;

namespace HardCodeLab.RockTomate.Editor.Helpers
{
    public static class CustomGUI
    {
        public static void RenderBox(Rect rect, GUIContent content, float borderThickness, Color fillColor, Color borderColor, GUIStyle labelStyle = null)
        {
            var innerRect = new Rect(new Vector2(rect.position.x + borderThickness, rect.position.y + borderThickness),
                new Vector2(rect.width - borderThickness * 2, rect.height - borderThickness * 2));

            EditorGUI.DrawRect(rect, borderColor);
            EditorGUI.DrawRect(innerRect, fillColor);
            EditorGUI.LabelField(rect, content, labelStyle);
        }
        
        public static void RenderLargeCenteredLabel(Rect rect, GUIContent labelContent)
        {
            RenderCenteredGUILayout(rect, () =>
            {
                EditorGUILayout.LabelField(labelContent, CustomStyles.LargeCenteredLabel, 
                    GUILayout.Width(rect.width), GUILayout.Height(rect.height));
            });
        }

        public static void RenderCenteredErrorMessage(Rect rect, string message)
        {
            RenderCenteredGUILayout(rect, () =>
            {
                EditorGUILayout.LabelField(message, CustomStyles.CenteredMiniLabelStyle, 
                    GUILayout.Width(rect.width), GUILayout.Height(rect.height));
            });
        }

        public static void RenderCenteredGUILayout(Rect rect, Action render)
        {
            GUILayout.BeginArea(rect);
            EditorGUILayout.BeginHorizontal();
            GUILayout.FlexibleSpace();
            EditorGUILayout.BeginVertical();
            GUILayout.FlexibleSpace();

            render();

            GUILayout.FlexibleSpace();
            EditorGUILayout.EndVertical();
            GUILayout.FlexibleSpace();
            EditorGUILayout.EndHorizontal();
            GUILayout.EndArea();
        }
        
        public static void RenderFormulaToggleButton(Rect rect, ref Formula formula)
        {
            formula.Enabled = EditorGUI.Toggle(rect, formula.Enabled, CustomStyles.FormulaToggleStyle);
        }

        public static void RenderFormulaToggleButton(ref Formula formula)
        {
            formula.Enabled = EditorGUILayout.Toggle(
                formula.Enabled,
                CustomStyles.FormulaToggleStyle,
                GUILayout.Width(EditorGUIUtility.singleLineHeight),
                GUILayout.Height(EditorGUIUtility.singleLineHeight)
            );
        }

        public static void RenderFormulaField(GUIContent content, ref Formula formula)
        {
            formula.Content = EditorGUILayout.TextField(content, formula.Content, CustomStyles.FormulaTextFieldStyle);
        }

        public static void RenderFormulaField(Rect rect, GUIContent content, ref Formula formula)
        {
            formula.Content = EditorGUI.TextField(rect, content, formula.Content, CustomStyles.FormulaTextFieldStyle);
        }
    }
}