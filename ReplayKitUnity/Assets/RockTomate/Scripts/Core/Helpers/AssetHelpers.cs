using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace HardCodeLab.RockTomate.Core.Helpers
{
    public static class AssetHelpers
    {
        /// <summary>
        /// Creates an asset of ScriptableObject type in project.
        /// </summary>
        /// <typeparam name="TSObject">Type of ScriptableObject that will be created.</typeparam>
        /// <param name="filePath">File path for the new ScriptableObject</param>
        /// <returns>Instantiated a created ScriptableObject.</returns>
        public static TSObject CreateAsset<TSObject>(string filePath)
            where TSObject : ScriptableObject
        {
            var scriptableObject = ScriptableObject.CreateInstance<TSObject>();

            filePath = PathHelpers.ConvertToAssetsPath(filePath);
            filePath = AssetDatabase.GenerateUniqueAssetPath(filePath);

            AssetDatabase.CreateAsset(scriptableObject, filePath);
            AssetDatabase.SaveAssets();

            return scriptableObject;
        }
        
        /// <summary>
        /// Finds and loads assets of given type in the current Unity Project.
        /// Note that this is an expensive operation and must be used at minimum.
        /// </summary>
        /// <typeparam name="TAsset">Type of asset that will be located.</typeparam>
        /// <returns>List of loaded assets.</returns>
        public static List<TAsset> LoadAllAssetsOfType<TAsset>()
            where TAsset : UnityEngine.Object
        {
            var assets = new List<TAsset>();
            var assetGuids = AssetDatabase.FindAssets(string.Format("t:{0}", typeof(TAsset)));

            foreach (var assetGuid in assetGuids)
            {
                var assetPath = AssetDatabase.GUIDToAssetPath(assetGuid);
                var asset = AssetDatabase.LoadAssetAtPath<TAsset>(assetPath);
                if (asset == null)
                    continue;

                assets.Add(asset);
            }

            return assets;
        }
    }
}