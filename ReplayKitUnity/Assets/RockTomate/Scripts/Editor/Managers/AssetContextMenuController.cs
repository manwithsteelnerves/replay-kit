using UnityEditor;
using HardCodeLab.RockTomate.Core.Data;
using HardCodeLab.RockTomate.Core.Managers;

namespace HardCodeLab.RockTomate.Editor.Managers
{
    public static class AssetContextMenuController
    {
        private const int ContextMenuPriority = 100;

        private const string RunJobAssetMenuPath = "Assets/Run RockTomate Job";

        [MenuItem(RunJobAssetMenuPath, priority = ContextMenuPriority)]
        public static void RunJobAsset()
        {
            var selectedJob = Selection.activeObject as Job;
            JobSessionController.StartSession(selectedJob);
        }

        [MenuItem(RunJobAssetMenuPath, true)]
        public static bool RunJobAssetValidation()
        {
            return !JobSessionController.IsSessionRunning && Selection.activeObject is Job;
        }
    }
}