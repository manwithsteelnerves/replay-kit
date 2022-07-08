using HardCodeLab.RockTomate.Core.Macros;
using HardCodeLab.RockTomate.Core.Managers;
using HardCodeLab.RockTomate.Core.Attributes;

namespace HardCodeLab.RockTomate.Core.Events
{
    /// <summary>
    /// Event which is invoked when assets get imported into the project.
    /// </summary>
    [Event("Assets Imported", "Called when new assets have been imported into the project.")]
    public class AssetsImportedEvent : BaseEvent
    {
        /// <inheritdoc />
        protected override Parameter[] GetParameters()
        {
            return new[]
            {
                Parameter.Create<string[]>("AssetPaths", "Array of file paths of imported assets."),
            };
        }

        /// <inheritdoc />
        protected override void OnSubscribe()
        {
            GlobalAssetPostProcessorEvents.AssetsImported += paths =>
            {
                OnEventInvoke(new object[] {paths}); 
            };
        }
    }
}