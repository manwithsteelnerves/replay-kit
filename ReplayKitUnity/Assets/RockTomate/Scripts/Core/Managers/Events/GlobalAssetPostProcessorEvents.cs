using UnityEditor;

namespace HardCodeLab.RockTomate.Core.Managers
{
    public delegate void AssetsEvent(string[] assetPaths);

    /// <summary>
    /// Used to manage Asset Post Processor events.
    /// </summary>
    public class GlobalAssetPostProcessorEvents : AssetPostprocessor
    {
        /// <summary>
        /// Invoked when assets have been imported into the project.
        /// </summary>
        public static event AssetsEvent AssetsImported;

        /// <summary>
        /// Invoked when assets have been deleted.
        /// </summary>
        public static event AssetsEvent AssetsDeleted;

        /// <summary>
        /// Invoked when assets have been moved within the project's root directory.
        /// </summary>
        public static event AssetsEvent AssetsMovedWithin;

        /// <summary>
        /// Invoked when assets have been moved outside the project's root directory.
        /// </summary>
        public static event AssetsEvent AssetsMovedOutside;

        private static void OnPostprocessAllAssets(
            string[] importedAssets,
            string[] deletedAssets,
            string[] movedAssets,
            string[] movedFromAssetPaths)
        {
            OnAssetsImported(importedAssets);
            OnAssetsDeleted(deletedAssets);
            OnAssetsMovedWithin(movedAssets);
            OnAssetsMovedOutside(movedFromAssetPaths);
        }

        private static void OnAssetsImported(string[] assetPaths)
        {
            var handler = AssetsImported;
            if (handler != null)
                handler(assetPaths);
        }

        private static void OnAssetsDeleted(string[] assetPaths)
        {
            var handler = AssetsDeleted;
            if (handler != null)
                handler(assetPaths);
        }

        private static void OnAssetsMovedWithin(string[] assetPaths)
        {
            var handler = AssetsMovedWithin;
            if (handler != null)
                handler(assetPaths);
        }

        private static void OnAssetsMovedOutside(string[] assetPaths)
        {
            var handler = AssetsMovedOutside;
            if (handler != null)
                handler(assetPaths);
        }
    }
}