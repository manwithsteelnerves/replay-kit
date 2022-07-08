using HardCodeLab.RockTomate.Core.Macros;
using HardCodeLab.RockTomate.Core.Managers;
using HardCodeLab.RockTomate.Core.Attributes;

namespace HardCodeLab.RockTomate.Core.Events
{
    /// <summary>
    /// Event which is invoked when assets get imported into the project.
    /// </summary>
    [Event("Script Compilation Finished", "Called when script compilation has ended.")]
    public class ScriptCompilationFinishedEvent : BaseEvent
    {
        /// <inheritdoc />
        protected override Parameter[] GetParameters()
        {
            return null;
        }

        /// <inheritdoc />
        protected override void OnSubscribe()
        {
            GlobalBuildEvents.ScriptsReloaded += OnEventInvoke;
        }
    }
}