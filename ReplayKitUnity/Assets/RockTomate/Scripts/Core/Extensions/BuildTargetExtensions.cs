using System;
using HardCodeLab.RockTomate.Core.Helpers;
using UnityEditor;

namespace HardCodeLab.RockTomate.Core.Extensions
{
    public static class BuildTargetExtensions
    {
        private static readonly Func<string, bool> IsPlatformSupportAddedMethodDelegate =
            CreateIsPlatformSupportAddedMethodDelegate();

        private static readonly Func<BuildTarget, string> GetTargetStringFromBuildTargetDelegate =
            CreateGetTargetStringFromBuildTargetDelegate();

        private static Func<string, bool> CreateIsPlatformSupportAddedMethodDelegate()
        {
            var method = InternalEditorTypes.ModuleManagerType.GetMethod("IsPlatformSupportLoaded",
                System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);

            if (method == null)
                throw new NullReferenceException("Couldn't find IsPlatformSupportLoaded");

            return (Func<string, bool>)Delegate.CreateDelegate(typeof(Func<string, bool>), method);
        }

        private static Func<BuildTarget, string> CreateGetTargetStringFromBuildTargetDelegate()
        {
            var method = InternalEditorTypes.ModuleManagerType.GetMethod("GetTargetStringFromBuildTarget",
                System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);

            if (method == null)
                throw new NullReferenceException("Couldn't find GetTargetStringFromBuildTarget");

            return (Func<BuildTarget, string>)Delegate.CreateDelegate(typeof(Func<BuildTarget, string>), method);
        }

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