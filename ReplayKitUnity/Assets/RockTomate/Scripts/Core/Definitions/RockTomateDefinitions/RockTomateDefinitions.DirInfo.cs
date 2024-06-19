using System.IO;
using UnityEditor;
using UnityEngine;
using HardCodeLab.RockTomate.Core.Helpers;

namespace HardCodeLab.RockTomate.Core.Definitions
{
    public static partial class RockTomateDefinitions
    {
        /// <summary>
        /// Used to resolve file paths
        /// </summary>
        public static class DirInfo
        {
            /// <summary>
            /// The RockTomate root directory path.
            /// </summary>
            private static string _rootAssetPath = string.Empty;

            /// <summary>
            /// Directory path where RockTomate stores cached files.
            /// </summary>
            private static string _cacheDirectoryPath = string.Empty;

            /// <summary>
            /// Directory path where RockTomate stores job logs.
            /// </summary>
            private static string _logsDirectoryPath = string.Empty;

            /// <summary>
            /// The "Visuals" folder of the RockTomate asset.
            /// </summary>
            public static readonly string VisualsPath = PathHelpers.Combine(RootAssetPath, "Visuals");

            /// <summary>
            /// File path to a preferences asset file.
            /// </summary>
            public static readonly string PreferencesFilePath = PathHelpers.Combine(Directory.GetParent(Application.dataPath).FullName, "ProjectSettings/RockTomateSettings.asset");

            /// <summary>
            /// "Sessions" cache folder.
            /// </summary>
            public static readonly string SessionsCachePath = PathHelpers.Combine(CacheDirectoryPath, "Sessions");

            /// <summary>
            /// Extension of the session file.
            /// </summary>
            public const string SessionFileExtension = "session";
            
            /// <summary>
            /// "Steps" cache folder.
            /// </summary>
            public static readonly string StepsTempPath = PathHelpers.Combine(TempDirectoryPath, "Steps");

            /// <summary>
            /// Gets the RockTomate root directory path.
            /// </summary>
            public static string RootAssetPath
            {
                get
                {
                    if (string.IsNullOrEmpty(_rootAssetPath))
                    {
                        var results = AssetDatabase.FindAssets(General.AssetName);

                        foreach (var result in results)
                        {
                            var path = AssetDatabase.GUIDToAssetPath(result);

                            if (PathHelpers.GetFileName(path) != General.AssetName)
                                continue;

                            // check if it's actually a RockTomate directory
                            if (!Directory.Exists(PathHelpers.Combine(path, "Visuals")))
                                continue;

                            if (!Directory.Exists(PathHelpers.Combine(path, "Scripts")))
                                continue;

                            if (!Directory.Exists(PathHelpers.Combine(path, "Libraries")))
                                continue;

                            _rootAssetPath = path;

                            break;
                        }
                    }

                    return _rootAssetPath;
                }
            }

            /// <summary>
            /// Gets the logs directory path. If the folder doesn't exist, then it gets created.
            /// </summary>
            public static string LogsDirectoryPath
            {
                get
                {
                    if (string.IsNullOrEmpty(_logsDirectoryPath))
                    {
                        var assetsDir = PathHelpers.GetFullPath(Application.dataPath);
                        _logsDirectoryPath = 
                            PathHelpers.GetFullPath(PathHelpers.Combine(assetsDir, "../Temp/RockTomate/Logs"));
                    }

                    if (!Directory.Exists(_logsDirectoryPath))
                        Directory.CreateDirectory(_logsDirectoryPath);

                    return _logsDirectoryPath;
                }
            }

            /// <summary>
            /// Gets the temp directory path. If the folder doesn't exist, then it gets created.
            /// </summary>
            public static string TempDirectoryPath
            {
                get
                {
                    if (string.IsNullOrEmpty(_cacheDirectoryPath))
                    {
                        var assetsDir = PathHelpers.GetFullPath(Application.dataPath);
                        _cacheDirectoryPath =
                            PathHelpers.GetFullPath(PathHelpers.Combine(assetsDir, "../Temp/RockTomate/Temp/"));
                    }

                    if (!Directory.Exists(_cacheDirectoryPath))
                        Directory.CreateDirectory(_cacheDirectoryPath);

                    return _cacheDirectoryPath;
                }
            }

            /// <summary>
            /// Gets the cache directory path. If the folder doesn't exist, then it gets created.
            /// </summary>
            public static string CacheDirectoryPath
            {
                get
                {
                    if (string.IsNullOrEmpty(_cacheDirectoryPath))
                    {
                        var assetsDir = PathHelpers.GetFullPath(Application.dataPath);
                        _cacheDirectoryPath = 
                            PathHelpers.GetFullPath(PathHelpers.Combine(assetsDir, "../Temp/RockTomate/Cache/"));
                    }

                    if (!Directory.Exists(_cacheDirectoryPath))
                        Directory.CreateDirectory(_cacheDirectoryPath);

                    return _cacheDirectoryPath;
                }
            }
        }
    }
}