using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using VoxelBusters.CoreLibrary;

namespace VoxelBusters.RecorderKit.Editor
{
    internal static class RecorderKitMenuManager
    {
        #region Constants

        private const string kMenuItemPath = "Window/Voxel Busters/Recorder Kit";

        #endregion

        #region Menu items

        [MenuItem(kMenuItemPath + "/Open Settings", priority = 0)]
        public static void OpenSettings()
        {
            RecorderKitSettingsEditorUtility.OpenInProjectSettings();
        }

        [MenuItem(kMenuItemPath + "/Migrate To UPM", priority = 2)]
        public static void MigrateToUPM()
        {
            RecorderKitEditorUtility.MigratePackagesToUPM();
        }

        [MenuItem(kMenuItemPath + "/Migrate To UPM", isValidateFunction: true, priority = 2)]
        private static bool ValidateMigrateToUPM()
        {
            return RecorderKitEditorUtility.CanMigratePackagesToUPM();
        }

        [MenuItem(kMenuItemPath + "/Uninstall", priority = 3)]
        public static void Uninstall()
        {
            RecorderKitSettingsEditorUtility.RemoveGlobalDefines();
            UninstallPlugin.Uninstall();
        }

        #endregion
    }
}