using System;
using HardCodeLab.RockTomate.Core.Delegates;

namespace HardCodeLab.RockTomate.Core.Macros
{
    /// <summary>
    /// Stores data about a macro.
    /// </summary>
    public struct MacroMetadata
    {
        /// <summary>
        /// Macro's expected parameters.
        /// </summary>
        public Parameter[] Parameters;

        /// <summary>
        /// Delegate which will execute a macro method.
        /// </summary>
        public MacroDelegates.RunMacroDelegate RunMacroAction;

        /// <summary>
        /// Creates macro metadata.
        /// </summary>
        /// <param name="macroType">Type of macro to generate metadata from.</param>
        /// <returns>Generated macro metadata.</returns>
        public static MacroMetadata Create(Type macroType)
        {
            if (!typeof(BaseMacro).IsAssignableFrom(macroType))
                throw new Exception("Supplied type is not macro");

            var macroMetadata = new MacroMetadata();
            var macroInstance = (BaseMacro)Activator.CreateInstance(macroType);

            macroMetadata.RunMacroAction = macroInstance.Invoke;
            macroMetadata.Parameters = macroInstance.Parameters;

            return macroMetadata;
        }
    }
}