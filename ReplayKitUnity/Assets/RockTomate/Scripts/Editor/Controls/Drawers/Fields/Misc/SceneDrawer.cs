using UnityEditor;
using UnityEngine;
using HardCodeLab.RockTomate.Core.Data;

namespace HardCodeLab.RockTomate.Editor.Controls
{
    public class UnitySceneDrawer : FieldDrawer<UnityScene>
    {
        /// <inheritdoc />
        protected override UnityScene OnRender(GUIContent content, UnityScene value, FormulaCollection formulaCollection)
        {
            value.Asset = (SceneAsset)EditorGUILayout.ObjectField(content, value.Asset, typeof(SceneAsset), false);
            return value;
        }

        /// <inheritdoc />
        protected override UnityScene OnRender(Rect rect, GUIContent content, UnityScene value)
        {
            value.Asset = (SceneAsset)EditorGUI.ObjectField(rect, content, value.Asset, typeof(SceneAsset), false);
            return value;
        }
    }
}