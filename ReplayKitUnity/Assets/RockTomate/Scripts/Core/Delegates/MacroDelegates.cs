using HardCodeLab.RockTomate.Core.Data;

namespace HardCodeLab.RockTomate.Core.Delegates
{
    public class MacroDelegates
    {
        /// <summary>
        /// Delegate for running Macro actions.
        /// </summary>
        /// <returns>Returns an object created by a macro.</returns>
        public delegate object RunMacroDelegate(JobContext context, params object[] args);
    }
}