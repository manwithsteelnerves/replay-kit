using HardCodeLab.RockTomate.Core.Macros;
using HardCodeLab.RockTomate.Core.Managers;
using HardCodeLab.RockTomate.Core.Attributes;

namespace HardCodeLab.RockTomate.Core.Events
{
    /// <summary>
    /// Event which is invoked when assets get imported into the project.
    /// </summary>
    [Event("Assets Deleted", "Called when assets have been deleted from the project.")]
    public class AssetsDeletedEvent : BaseEvent
    {
        /// <inheritdoc />
        protected override Parameter[] GetParameters()
        {
            return new[]
            {
                Parameter.Create<string[]>("AssetPaths", "Array of file paths of deleted assets."),
            };
        }
        
        /// <inheritdoc />
        protected override void OnSubscribe()
        {
            GlobalAssetPostProcessorEvents.AssetsDeleted += paths =>
            {
                OnEventInvoke(new object[] {paths}); 
            };
        }
    }
}