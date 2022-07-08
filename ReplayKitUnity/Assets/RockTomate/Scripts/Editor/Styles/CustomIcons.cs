using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using HardCodeLab.RockTomate.Core.Helpers;
using HardCodeLab.RockTomate.Core.Definitions;

namespace HardCodeLab.RockTomate.Editor.Styles
{
    /// <summary>
    /// Used to manage a dictionary of textures
    /// </summary>
    public static class CustomIcons
    {
        private static Dictionary<string, Texture2D> _iconsDictionary;
        private static readonly string IconsPath = PathHelpers.FixSlashes(PathHelpers.Combine(RockTomateDefinitions.DirInfo.VisualsPath, "Icons"));

        /// <summary>
        /// Gets the icon.
        /// </summary>
        /// <param name="iconName">Name of the icon.</param>
        /// <returns>Texture2D containing icon data.</returns>
        public static Texture2D Get(string iconName)
        {
            return Icons[iconName];
        }

        private static Dictionary<string, Texture2D> Icons
        {
            get
            {
                if (_iconsDictionary == null)
                    LoadAllIcons();

                return _iconsDictionary;
            }
        }

        /// <summary>
        /// Loads all icons from 'Icons' folder.
        /// </summary>
        private static void LoadAllIcons()
        {
            _iconsDictionary = new Dictionary<string, Texture2D>();
            var assetGUIDs = AssetDatabase.FindAssets("t:Texture2D", new[] { IconsPath });

            foreach (var assetGuid in assetGUIDs)
            {
                var assetPath = AssetDatabase.GUIDToAssetPath(assetGuid);
                var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
                if (texture == null)
                    continue;

                _iconsDictionary.Add(texture.name, texture);
            }
        }
    }
}