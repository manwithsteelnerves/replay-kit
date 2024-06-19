using System.IO;
using System.Linq;
using HardCodeLab.RockTomate.Core.Data;
using UnityEditor;
using UnityEngine;
using HardCodeLab.RockTomate.Core.Helpers;
using HardCodeLab.RockTomate.Core.Definitions;
using UnityEditorInternal;

namespace HardCodeLab.RockTomate.Core.Preferences
{
    /// <summary>
    /// Acts as an interface to quickly access RockTomate preference settings.
    /// </summary>
    public static class RTPreferences
    {
        private static RockTomatePreferences _preferencesAsset;

        /// <summary>
        /// Creates and returns a Serialized Object instance of RockTomate Preferences.
        /// </summary>
        public static SerializedObject GenerateSerializedObject()
        {
            return new SerializedObject(Data);
        }

        /// <summary>
        /// Stores RockTomate preference settings.
        /// </summary>
        public static RockTomatePreferences Data
        {
            get
            {
                if (_preferencesAsset == null)
                {
                    var assetExists = File.Exists(RockTomateDefinitions.DirInfo.PreferencesFilePath);

                    // try loading an existing asset file
                    if (assetExists)
                    {
                        _preferencesAsset = Load(RockTomateDefinitions.DirInfo.PreferencesFilePath);
                    }

                    // if preference setting file does not exist then create a new one
                    else
                    {
                        _preferencesAsset = ScriptableObject.CreateInstance<RockTomatePreferences>();
                        Save(_preferencesAsset);
                    }
                }

                return _preferencesAsset;
            }
        }

        /// <summary>
        /// Loads RockTomate preferences asset file.
        /// </summary>
        /// <param name="path">Path from which to load the asset file.</param>
        /// <returns>Preferences object.</returns>
        public static RockTomatePreferences Load(string path)
        {
            var loadedAsset = InternalEditorUtility.LoadSerializedFileAndForget(path).First();
            return (RockTomatePreferences)loadedAsset;
        }

        /// <summary>
        /// Saves specified RockTomate preferences.
        /// </summary>
        /// <param name="asset">Preferences asset to save.</param>
        public static void Save(RockTomatePreferences asset)
        {
            InternalEditorUtility.SaveToSerializedFileAndForget(new Object[] { asset },
                RockTomateDefinitions.DirInfo.PreferencesFilePath, true
            );
        }

        /// <summary>
        /// Saves a currently loaded RockTomate preferences asset.
        /// </summary>
        public static void Save()
        {
            Save(Data);
        }
    }
}