using UnityEditor;
using HardCodeLab.RockTomate.Core.Macros;
using HardCodeLab.RockTomate.Core.Managers;
using HardCodeLab.RockTomate.Core.Attributes;

namespace HardCodeLab.RockTomate.Core.Events
{
    [Event("Project Built", "Called after Unity successfully finished building a project.")]
    public class PostBuildEvent : BaseEvent
    {
        /// <inheritdoc />
        protected override Parameter[] GetParameters()
        {
            return new[]
            {
                Parameter.Create<BuildTarget>("BuildTarget", "Build target of this build command."),
                Parameter.Create<string>("OutputPath", "Output path to the built project."),
            };
        }

        /// <inheritdoc />
        protected override void OnSubscribe()
        {
            GlobalBuildEvents.PostBuild += (buildTarget, outputPath) =>
            {
                OnEventInvoke(new object[] {buildTarget, outputPath});
            };
        }
    }
}