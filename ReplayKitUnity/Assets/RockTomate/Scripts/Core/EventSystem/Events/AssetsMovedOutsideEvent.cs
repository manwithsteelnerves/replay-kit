using HardCodeLab.RockTomate.Core.Macros;
using HardCodeLab.RockTomate.Core.Managers;
using HardCodeLab.RockTomate.Core.Attributes;

namespace HardCodeLab.RockTomate.Core.Events
{
    /// <summary>
    /// Event which is invoked when assets get imported into the project.
    /// </summary>
    [Event("Assets Moved Outside", "Called when assets have been moved outside the project's root directory.")]
    public class AssetsMovedOutsideEvent : BaseEvent
    {
        /// <inheritdoc />
        protected override Parameter[] GetParameters()
        {
            return new[]
            {
                Parameter.Create<string[]>("AssetPaths", "Array of file paths of moved assets."),
            };
        }
        
        /// <inheritdoc />
        protected override void OnSubscribe()
        {
            GlobalAssetPostProcessorEvents.AssetsMovedOutside += paths =>
            {
                OnEventInvoke(new object[] {paths}); 
            };
        }
    }
}