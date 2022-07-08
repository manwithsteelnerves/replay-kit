using System.Reflection;
using UnityEditor;
using UnityEngine;
using HardCodeLab.RockTomate.Core.Definitions;
using HardCodeLab.RockTomate.Core.Helpers;

namespace HardCodeLab.RockTomate.Editor.Managers
{
    [InitializeOnLoad]
    internal class AssetIconDrawer : AssetPostprocessor
    {
        private static Texture2D _targetIcon;

        private static string IconPath
        {
            get { return PathHelpers.Combine(RockTomateDefinitions.DirInfo.VisualsPath, "Icons/jobIcon.png"); }
        }

        private static void LoadIcon()
        {
            if (_targetIcon != null)
                return;

            _targetIcon = AssetDatabase.LoadAssetAtPath<Texture2D>(IconPath);
        }

        private static void AssignIconToObject(object obj)
        {
            var editorGUIUtilityType = typeof(EditorGUIUtility);
            var bindingFlags = BindingFlags.InvokeMethod | BindingFlags.Static | BindingFlags.NonPublic;
            object[] args = { obj, _targetIcon };

            editorGUIUtilityType.InvokeMember("SetIconForObject", bindingFlags, null, null, args);
        }

        //private static void OnPostprocessAllAssets(string[] importedAssets, string[] deletedAssets, string[] movedAssets, string[] movedFromAssetPaths)
        //{
        //    foreach (string path in importedAssets)
        //    {
        //        LoadIcon();

        //        if (!path.EndsWith(".asset"))
        //            return;

        //        var job = AssetDatabase.LoadAssetAtPath<Job>(path);

        //        if (job == null)
        //            return;

        //        AssignIconToObject(job);
        //    }
        //}

        public AssetIconDrawer()
        {
            LoadIcon();
        }
    }
}