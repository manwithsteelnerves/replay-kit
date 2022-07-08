using System.Collections.Generic;
using RockTomate.Scripts.Core.Utils;
using HardCodeLab.RockTomate.Core.Data;
using HardCodeLab.RockTomate.Core.Enums;
using HardCodeLab.RockTomate.Core.Logging;
using HardCodeLab.RockTomate.Core.Managers;
using HardCodeLab.RockTomate.Core.Extensions;
using HardCodeLab.RockTomate.Core.Definitions;

namespace HardCodeLab.RockTomate.Core.Helpers
{
    /// <summary>
    /// Helpers for Input/Output fields
    /// </summary>
    public static class MacroHelpers
    {
        /// <summary>
        /// Replaces all formula keys with actual values resolved from JobContext variables.
        /// </summary>
        /// <param name="context">The job context from which variables wil be resolved.</param>
        /// <param name="input">Content from which variables will be resolved.</param>
        /// <returns>Object representing a resolved variable.</returns> 
        public static object ResolveVariables(JobContext context, string input)
        {
            var varMatches = RegexDefinitions.VariableRegex.Matches(input);
            var resultCount = varMatches.Count;
            var resolvedContent = input;

            if (resultCount == 0)
                return input;

            if (resultCount == 1)
            {
                var groupCollection = varMatches[0].Groups[1];
                var variableKey = groupCollection.Value;
                if (groupCollection.Length == input.Length - 2)
                {
                    BaseField field;
                    return context.TryGetField(variableKey, out field)
                        ? field.GetValue(context)
                        : input;
                }
            }

            resolvedContent = RegexDefinitions.VariableRegex.Replace(resolvedContent, match =>
            {
                var variableKey = match.Groups[1].Value;
                BaseField field;

                return context.TryGetField(variableKey, out field)
                    ? field.GetValue(context).ToString()
                    : match.Value;
            });

            return resolvedContent;
        }

        /// <summary>
        /// Recursively executes all macros and resolves its arguments.
        /// </summary>
        /// <param name="context">Job context.</param>
        /// <param name="fieldType">Type of the field.</param>
        /// <param name="input">String input.</param>
        /// <param name="resolveMacroVariables">If true, variables passed as parameters will be resolved.</param>
        /// <param name="result">Evaluated object.</param>
        /// <param name="additionalArguments">Additional arguments to pass to the base macro function (optional).</param>
        /// <returns>Returns true if macro execution was a success.</returns>
        public static bool TryRunMacro(JobContext context, FieldType fieldType, string input, bool resolveMacroVariables, out object result, params object[] additionalArguments)
        {
            var regexResult = RegexDefinitions.MacroMethodRegex.Match(input);
            if (!regexResult.Success)
            {
                result = null;
                return false;
            }

            // index 1 is the name of the method
            // index 2 is a comma separated array of arguments
            var methodName = regexResult.Groups[1].ToString();
            var rawArgsStr = regexResult.Groups[2].ToString();
            var arguments = MacroParser.ExtractMacroParameters(rawArgsStr);
            var resolvedArguments = new List<object>();

            foreach (var argMatch in arguments)
            {
                // trim whitespace and comma from arguments, skip this argument if it's empty
                var arg = argMatch.Trim(',', ' ');

                // trim double/single quotes if there are any (we're trimming spaces separately in order to preserve whitespace inside of quotes
                // this will only remove outer quotation marks
                if (arg.EndsWith("\"") && arg.StartsWith("\"") || arg.EndsWith("'") && arg.StartsWith("'"))
                {
                    arg = arg.Substring(1, arg.Length - 2);
                }
                else
                {
                    // if whitespace hasn't been escaped then we skip empty arguments
                    if (arg.IsNullOrWhiteSpace())
                        continue;
                }

                object resolvedArg = arg;
 
                // if the argument is another macro
                if (RegexDefinitions.MacroMethodRegex.IsMatch(arg))
                {
                    if (!TryRunMacro(context, fieldType, arg, resolveMacroVariables, out resolvedArg))
                    {
                        RockLog.WriteLine(LogTier.Error, string.Format("Failed to execute argument macro \"{0}\" at argument \"{1}\"", input, arg));
                        result = null;
                        return false;
                    }
                }
                // if the argument is a variable and you can resolve it
                else if (resolveMacroVariables && RegexDefinitions.VariableRegex.IsMatch(arg))
                {
                    resolvedArg = ResolveVariables(context, arg);
                }

                // add resolved argument
                resolvedArguments.Add(resolvedArg);
            }

            // add additional arguments (if any)
            resolvedArguments.AddRange(additionalArguments);

            if (!MacroManager.TryRunMacro(fieldType, context, methodName, out result, resolvedArguments.ToArray()))
            {
                RockLog.WriteLine(LogTier.Error, string.Format("Failed to execute macro: \"{0}\" with arguments \"{1}\"", methodName, resolvedArguments.ToStringContents()));
                result = null;
                return false;
            }

            return true;
        }
    }
}