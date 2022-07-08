using System;
using UnityEditor;

namespace HardCodeLab.RockTomate.Core.Extensions
{
    public static class BuildTargetExtensions
    {
        private static readonly Type ModuleManagerType = Type.GetType("UnityEditor.Modules.ModuleManager,UnityEditor.dll");

        private static readonly Func<string, bool> IsPlatformSupportAddedMethodDelegate = (Func<string, bool>)Delegate.CreateDelegate(
            typeof(Func<string, bool>),
            ModuleManagerType.GetMethod("IsPlatformSupportLoaded",
                System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic));

        private static readonly Func<BuildTarget, string> GetTargetStringFromBuildTargetDelegate = (Func<BuildTarget, string>)Delegate.CreateDelegate(
            typeof(Func<BuildTarget, string>),
            ModuleManagerType.GetMethod("GetTargetStringFromBuildTarget",
                System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic));

        /// <summary>
        /// Checks whether a build target is supported by this Unity Engine.
        /// </summary>
        /// <param name="buildTarget">Build target which will be checked.</param>
        /// <returns>Returns true if a given build target is supported.</returns>
        public static bool IsBuildTargetSupported(this BuildTarget buildTarget)
        {
            return IsPlatformSupportAddedMethodDelegate.Invoke(GetTargetStringFromBuildTargetDelegate(buildTarget));
        }
    }
}