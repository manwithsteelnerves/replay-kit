using HardCodeLab.RockTomate.Core.Macros;
using HardCodeLab.RockTomate.Core.Managers;
using HardCodeLab.RockTomate.Core.Attributes;

namespace HardCodeLab.RockTomate.Core.Events
{
    /// <summary>
    /// Event which is invoked when assets get imported into the project.
    /// </summary>
    [Event("Asset Will Be Deleted", "Called when an asset is about to be deleted.")]
    public class AssetWillBeDeletedEvent : BaseEvent
    {
        /// <inheritdoc />
        protected override Parameter[] GetParameters()
        {
            return new[]
            {
                Parameter.Create<string>("AssetPath", "Path to an asset that will be deleted."),
            };
        }
        
        /// <inheritdoc />
        protected override void OnSubscribe()
        {
            GlobalAssetPreProcessorEvents.AssetWillBeDeleted += path =>
            {
                OnEventInvoke(new object[] {path}); 
            };
        }
    }
}