using UnityEditor;

namespace HardCodeLab.RockTomate.Core.Managers
{
    public delegate void AssetEvent(string assetPath);
    
    public class GlobalAssetPreProcessorEvents : UnityEditor.AssetModificationProcessor
    {
        /// <summary>
        /// Invoked when an asset is about to be deleted.
        /// </summary>
        public static event AssetEvent AssetWillBeDeleted;

        private static AssetDeleteResult OnWillDeleteAsset(string assetPath, RemoveAssetOptions options)
        {
            var handler = AssetWillBeDeleted;
            if (handler != null) 
                handler(assetPath);
            
            return AssetDeleteResult.DidNotDelete;
        }
    }
}