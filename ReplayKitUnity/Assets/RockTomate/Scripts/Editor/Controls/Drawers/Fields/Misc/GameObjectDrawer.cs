using System;
using UnityEditor;
using UnityEngine;
using HardCodeLab.RockTomate.Core.Data;
using HardCodeLab.RockTomate.Editor.Helpers;

namespace HardCodeLab.RockTomate.Editor.Controls
{
    public class GameObjectDrawer : FieldDrawer<UnityGameObject>
    {
        private const float DropDownButtonWidth = 20;

        /// <inheritdoc />
        protected override UnityGameObject OnRender(GUIContent content, UnityGameObject unityGameObject, FormulaCollection formulaCollection)
        {
            var dropDownLabelContent = new GUIContent(string.Empty, string.Format("Current search mode: \"{0}\"", unityGameObject.FindType));

            EditorGUILayout.BeginHorizontal();

            switch (unityGameObject.FindType)
            {
                case UnityGameObject.GameObjectFindType.Default:

                    unityGameObject.Value = (GameObject)EditorGUILayout.ObjectField(content, unityGameObject.Value, typeof(GameObject), true);
                    break;

                case UnityGameObject.GameObjectFindType.Tag:

                    unityGameObject.Tag = EditorGUILayout.TextField(content, unityGameObject.Tag);
                    break;

                case UnityGameObject.GameObjectFindType.Name:

                    unityGameObject.Name = EditorGUILayout.TextField(content, unityGameObject.Name);
                    break;
            }

            if (EditorGUILayout.DropdownButton(dropDownLabelContent, FocusType.Passive, GUILayout.Width(DropDownButtonWidth)))
            {
                EditorUtils.ShowEnumContextMenu(unityGameObject.FindType, newValue =>
                {
                    unityGameObject.FindType = newValue;
                });
            }

            EditorGUILayout.EndHorizontal();

            return unityGameObject;
        }

        /// <inheritdoc />
        protected override UnityGameObject OnRender(Rect rect, GUIContent content, UnityGameObject unityGameObject)
        {
            var fieldDrawerRect = new Rect(rect.x, rect.y, rect.width - DropDownButtonWidth, rect.height);
            var dropDownRect = new Rect(rect.x + fieldDrawerRect.width + 3, rect.y, DropDownButtonWidth, rect.height);
            var dropDownLabelContent = new GUIContent(string.Empty, string.Format("Current search mode: \"{0}\"", unityGameObject.FindType));

            switch (unityGameObject.FindType)
            {
                case UnityGameObject.GameObjectFindType.Default:

                    unityGameObject.Value = (GameObject)EditorGUI.ObjectField(fieldDrawerRect, content, unityGameObject.Value, typeof(GameObject), true);
                    break;

                case UnityGameObject.GameObjectFindType.Tag:

                    unityGameObject.Tag = EditorGUI.TextField(fieldDrawerRect, content, unityGameObject.Tag);
                    break;

                case UnityGameObject.GameObjectFindType.Name:

                    unityGameObject.Name = EditorGUI.TextField(fieldDrawerRect, content, unityGameObject.Name);
                    break;

                default:
                    throw new ArgumentOutOfRangeException();
            }

            if (EditorGUI.DropdownButton(dropDownRect, dropDownLabelContent, FocusType.Passive))
            {
                EditorUtils.ShowEnumContextMenu(unityGameObject.FindType, newValue =>
                {
                    unityGameObject.FindType = newValue;
                });
            }

            return unityGameObject;
        }
    }
}