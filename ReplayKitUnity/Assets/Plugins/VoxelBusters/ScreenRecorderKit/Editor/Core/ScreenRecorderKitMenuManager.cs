using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using VoxelBusters.CoreLibrary;

namespace VoxelBusters.ScreenRecorderKit.Editor
{
    internal static class ScreenRecorderKitMenuManager
    {
        #region Constants

        private const string kMenuItemPath = "Window/Voxel Busters/Screen Recorder Kit";

        #endregion

        #region Menu items

        [MenuItem(kMenuItemPath + "/Open Settings", priority = 0)]
        public static void OpenSettings()
        {
            ScreenRecorderKitSettingsEditorUtility.OpenInProjectSettings();
        }

        [MenuItem(kMenuItemPath + "/Migrate To UPM", priority = 2)]
        public static void MigrateToUPM()
        {
            ScreenRecorderKitEditorUtility.MigratePackagesToUPM();
        }

        [MenuItem(kMenuItemPath + "/Migrate To UPM", isValidateFunction: true, priority = 2)]
        private static bool ValidateMigrateToUPM()
        {
            return ScreenRecorderKitEditorUtility.CanMigratePackagesToUPM();
        }

        [MenuItem(kMenuItemPath + "/Uninstall", priority = 3)]
        public static void Uninstall()
        {
            ScreenRecorderKitSettingsEditorUtility.RemoveGlobalDefines();
            UninstallPlugin.Uninstall();
        }

        #endregion
    }
}