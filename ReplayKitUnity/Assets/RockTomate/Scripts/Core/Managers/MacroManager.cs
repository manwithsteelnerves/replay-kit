using System;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using HardCodeLab.RockTomate.Core.Data;
using HardCodeLab.RockTomate.Core.Enums;
using HardCodeLab.RockTomate.Core.Macros;
using HardCodeLab.RockTomate.Core.Extensions;
using HardCodeLab.RockTomate.Core.Attributes;
using HardCodeLab.RockTomate.Core.Helpers;
using HardCodeLab.RockTomate.Core.Logging;

namespace HardCodeLab.RockTomate.Core.Managers
{
    using MacroDictionary_T = Dictionary
    <
        string,
        List<MacroMetadata>
    >;

    /// <summary>
    /// Used to store cached delegates for running macros.
    /// </summary>
    public static class MacroManager
    {
        /// <summary>
        /// The macro actions for input fields which were generated.
        /// </summary>
        private static readonly MacroDictionary_T InputMacros = new MacroDictionary_T();

        /// <summary>
        /// The macro actions for output fields which were generated.
        /// </summary>
        private static readonly MacroDictionary_T OutputMacros = new MacroDictionary_T();

        /// <summary>
        /// Generates the macro dictionary.
        /// </summary>
        [InitializeOnLoadMethod]
        private static void FetchMacros()
        {
            InputMacros.Clear();
            OutputMacros.Clear();

            // get all macro classes
            var macroTypes = typeof(BaseMacro).GetDerivedFrom(
                t => t.IsClass && !t.IsAbstract
            );

            // iterate through each macro class
            foreach (var macroType in macroTypes)
            {
                MacroAttribute macroAttribute;
                if (!macroType.TryGetAttribute(out macroAttribute))
                    continue;

                // determine whether it's an input or output macro
                var targetDictionary = macroAttribute.FieldType == FieldType.Input
                    ? InputMacros
                    : OutputMacros;

                // create a macro metadata for that macro type
                var newMetadata = MacroMetadata.Create(macroType);

                List<MacroMetadata> macroDelegates;
                if (targetDictionary.TryGetValue(macroAttribute.Key, out macroDelegates))
                {
                    macroDelegates.Add(newMetadata);
                }
                else
                {
                    macroDelegates = new List<MacroMetadata>
                    {
                        newMetadata
                    };

                    targetDictionary.Add(macroAttribute.Key, macroDelegates);
                }
            }
        }

        /// <summary>
        /// Determines whether the Macro exists.
        /// </summary>
        /// <param name="type">The type of field a macro is.</param>
        /// <param name="key">The name of the macro.</param>
        /// <returns>
        /// Returns true if specified macro exists.
        /// </returns>
        public static bool HasMacro(FieldType type, string key)
        {
            // determine whether this macro is for input for output field
            var targetDictionary = type == FieldType.Input
                ? InputMacros
                : OutputMacros;

            return targetDictionary.ContainsKey(key);
        }

        /// <summary>
        /// Tries the run macro.
        /// </summary>
        /// <param name="type">The type of field a macro is.</param>
        /// <param name="context">Job context.</param>
        /// <param name="macroKey">The name of the macro.</param>
        /// <param name="arguments">Arguments for that macro.</param>
        /// <param name="result">Output result of a macro.</param>
        /// <returns>Returns true if macro was successfully executed. Returns false if macro failed to execute.</returns>
        public static bool TryRunMacro(FieldType type, JobContext context, string macroKey, out object result, object[] arguments)
        {
            try
            {
                // determine whether this macro is for input for output field
                var targetDictionary = type == FieldType.Input
                    ? InputMacros
                    : OutputMacros;

                // get matching macros based on its keyword
                List<MacroMetadata> macroMetadataList;
                if (!targetDictionary.TryGetValue(macroKey, out macroMetadataList))
                {
                    RockLog.WriteLine(LogTier.Error, string.Format("The macro \"{0}\" does not exist.", macroKey));
                    result = null;
                    return false;
                }

                // check if there's a matching macro function by its return type
                foreach (var macroMetadata in macroMetadataList)
                {
                    var macroParameters = macroMetadata.Parameters;
                    var macroDelegate = macroMetadata.RunMacroAction;

                    // check if macro type is valid
                    if (BaseMacro.ValidateParameters(arguments, macroParameters))
                    {
                        result = macroDelegate.Invoke(context, arguments);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                RockLog.LogException(ex);
                result = null;
                return false;
            }

            RockLog.WriteLine(LogTier.Error, string.Format("Couldn't find a macro overload for \"{0}\" that takes {1} argument(s).",
                macroKey, arguments.Length));
            result = null;
            return false;
        }
    }
}