using System.Diagnostics;
using UnityEditor;
using UnityEngine;
using HardCodeLab.RockTomate.Core.Helpers;
using HardCodeLab.RockTomate.Editor.Windows;
using HardCodeLab.RockTomate.Core.Definitions;
using HardCodeLab.RockTomate.Core.Logging;

namespace HardCodeLab.RockTomate.Editor.Managers
{
    /// <summary>
    /// Responsible for initializing all RockTomate menu items
    /// </summary>
    public static class EditorMenuItemManager
    {
        /// <summary>
        /// The root menu path of the RockTomate menu items
        /// </summary>
        public const string RootMenuPath = "Tools/RockTomate";

        private const string RootWindowsPath = RootMenuPath + "/Windows";
        private const string RootUtilsPath = RootMenuPath + "/Utils";

        [MenuItem(RootWindowsPath + "/Job Editor")]
        public static void JobEditor()
        {
            JobEditorWindow.InitWindow();
        }

        [MenuItem(RootWindowsPath + "/Step Browser")]
        public static void StepBrowser()
        {
            StepBrowserWindow.InitWindow();
        }

        [MenuItem(RootWindowsPath + "/Job Session Console")]
        public static void JobSessionConsoleWindow()
        {
            Windows.JobSessionConsoleWindow.InitWindow();
        }

        [MenuItem(RootWindowsPath + "/Variable Manager")]
        public static void VariableManager()
        {
            VariableManagerWindow.InitWindow();
        }

        [MenuItem(RootWindowsPath + "/Event Manager", priority = 2000)]
        public static void EventManager()
        {
            EventManagerWindow.ShowWindow();
        }
        
        [MenuItem(RootUtilsPath + "/Open Directory/RockTomate Cache", priority = 2000)]
        public static void OpenLogsFolder()
        {
            EditorUtility.RevealInFinder(RockTomateDefinitions.DirInfo.CacheDirectoryPath);
        }

        [MenuItem(RootUtilsPath + "/Open Directory/Project Root", priority = 1001)]
        public static void OpenProjectRoot()
        {
            var targetFilePath = PathHelpers.GetFullPath(PathHelpers.Combine(Application.dataPath, "../"));
            Process.Start("explorer.exe", targetFilePath);
        }

        [MenuItem(RootUtilsPath + "/Unlock Assemblies", priority = 2000)]
        public static void UnlockAssemblies()
        {
            EditorApplication.UnlockReloadAssemblies();
        }

        [MenuItem(RootUtilsPath + "/Update Current Job Metadata", priority = 2001)]
        public static void UpdateJobMetadata()
        {
            JobTracker.UpdateJobMetadata();
        }

        [MenuItem(RootUtilsPath + "/Clear/RockTomate Cache", priority = 3000)]
        public static void ClearCache()
        {
            PathHelpers.DeleteDirectory(RockTomateDefinitions.DirInfo.CacheDirectoryPath);
        }

        [MenuItem(RootUtilsPath + "/Clear/Log Entries", priority = 3001)]
        public static void ClearLogEntries()
        {
            RockLog.Clear();
        }
    }
}