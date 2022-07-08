using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using HardCodeLab.RockTomate.Core.Helpers;
using HardCodeLab.RockTomate.Core.Extensions;
using HardCodeLab.RockTomate.Core.Definitions;
using HardCodeLab.RockTomate.Core.Preferences;

namespace HardCodeLab.RockTomate.Editor.Preferences
{
    /// <summary>
    /// Used to render custom inspector GUI for <see cref="RockTomatePreferences"/> asset.
    /// </summary>
    [CustomEditor(typeof(RockTomatePreferences))]
    public class RockTomatePreferencesInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            EditorGUILayout.LabelField("Settings can be modified in Preferences Menu.");
        }
    }

    /// <summary>
    /// Used to render RockTomate preferences
    /// </summary>
    public static class RockTomateSettingsDrawer
    {
        /// <summary>
        /// Extracts keywords from fields
        /// </summary>
        /// <param name="serializedObject">Serialized object which fields from which keywords will be extracted.</param>
        /// <returns>Hashset of keywords.</returns>
        public static HashSet<string> GetKeywords(SerializedObject serializedObject)
        {
            var keywords = new HashSet<string>();
            var iterator = serializedObject.GetIterator();

            keywords.Add(RockTomateDefinitions.General.AssetName.ToLower());

            for (var enterChildren = true; iterator.NextVisible(enterChildren); enterChildren = false)
            {
                foreach (var newKeyword in iterator.displayName.SplitCamelCase().Split(' '))
                {
                    keywords.Add(newKeyword);
                }
            }

            return keywords;
        }

        /// <summary>
        /// Draws all fields
        /// </summary>
        /// <param name="serializedObject"></param>
        public static void Draw(SerializedObject serializedObject)
        {
            GUI.changed = false;

            EditorGUIUtility.labelWidth = 200;
            serializedObject.Update();
            var iterator = serializedObject.GetIterator();

            for (var enterChildren = true; iterator.NextVisible(enterChildren); enterChildren = false)
            {
                if (iterator.propertyPath == "m_Script")
                    continue;

                if (iterator.propertyPath.Contains("password", StringComparison.CurrentCultureIgnoreCase))
                {
                    iterator.stringValue = EditorGUILayout.PasswordField(new GUIContent(iterator.displayName, iterator.tooltip), iterator.stringValue);
                }
                else
                {
                    EditorGUILayout.PropertyField(iterator, true);
                }
            }

            EditorGUIUtility.labelWidth = 0;

            if (GUI.changed)
            {
                serializedObject.ApplyModifiedProperties();
                EditorUtility.SetDirty(RTPreferences.Data);
                RTPreferences.Save();
            }
        }
    }
}