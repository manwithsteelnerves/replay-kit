using UnityEditor;

namespace HardCodeLab.RockTomate.Core.Managers
{
    /// <summary>
    /// Used to manage compile defines of RockTomate.
    /// </summary>
    public static class CompileDefinesManager
    {
        /// <summary>
        /// Compile preprocessor that will be defined automatically for the current platform
        /// </summary>
        private const string CompilePreprocessor = "ROCKTOMATE";

        [InitializeOnLoadMethod]
        public static void SetCompileDefines()
        {
            var buildTargetGroup = BuildPipeline.GetBuildTargetGroup(EditorUserBuildSettings.activeBuildTarget);
            var existingDefines = PlayerSettings.GetScriptingDefineSymbolsForGroup(buildTargetGroup);

            // if compile preprocessor has already been defined then do nothing
            if (existingDefines.Contains(CompilePreprocessor))
                return;

            PlayerSettings.SetScriptingDefineSymbolsForGroup(buildTargetGroup, existingDefines + ";" + CompilePreprocessor);
        }
    }
}