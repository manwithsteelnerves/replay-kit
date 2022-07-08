using UnityEditor;
using UnityEditor.Callbacks;

namespace HardCodeLab.RockTomate.Core.Managers
{
    public delegate void ScriptEvent();
    public delegate void PostBuildEvent(BuildTarget buildTarget, string outputPath);

    /// <summary>
    /// Used to manage build/compilation events.
    /// </summary>
    public static class GlobalBuildEvents
    {
        /// <summary>
        /// The default callback index for events.
        /// </summary>
        private const int CallbackOrderIndex = 100;

        /// <summary>
        /// Invoked after scripts have finished compiling.
        /// </summary>
        public static event ScriptEvent ScriptsReloaded;

        /// <summary>
        /// Invoked after Unity finished building a player.
        /// </summary>
        public static event PostBuildEvent PostBuild;

        [DidReloadScripts(CallbackOrderIndex)]
        private static void OnScriptsReloaded()
        {
            var handler = ScriptsReloaded;
            if (handler != null)
                handler();
        }

        [PostProcessBuild(CallbackOrderIndex)]
        private static void OnPostprocessBuild(BuildTarget buildTarget, string outputPath)
        {
            var handler = PostBuild;
            if (handler != null)
                handler(buildTarget, outputPath);
        }
    }
}