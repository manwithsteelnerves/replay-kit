using System;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
using HardCodeLab.RockTomate.Core.Data;
using HardCodeLab.RockTomate.Core.Logging;
using HardCodeLab.RockTomate.Core.Managers;
using HardCodeLab.RockTomate.Core.Extensions;
using HardCodeLab.RockTomate.Core.Definitions;

namespace HardCodeLab.RockTomate
{
    /// <summary>
    /// Stores methods to run via CLI.
    /// </summary>
    public static class CLI
    {
        public const string ExternalMethodName = "HardCodeLab.RockTomate.CLI.RunJob";

        /// <summary>
        /// Runs a job (batch mode only).
        /// </summary>
        public static void RunJob()
        {
            // check if Unity is running in batch mode
            if (!RockTomateDefinitions.General.IsBatchMode)
            {
                Debug.LogError("Cannot run this unless Unity is in batch mode.");
                EditorApplication.Exit(1);
            }

            string jobPath;
            string[] parameters;
            if (!TryParseArguments(ExternalMethodName, out jobPath, out parameters))
                return;

            // try to load job asset
            var job = AssetDatabase.LoadAssetAtPath<Job>(jobPath);
            if (job == null)
            {
                Debug.LogError(string.Format("Unable to run a job at \"{0}\" because it doesn't exist.", jobPath));
                EditorApplication.Exit(1);
            }

            var jobSession = JobSession.Create(job);

            int argsCount = 0;
            foreach (var parameter in parameters)
            {
                // if this parameter maps variable
                if (parameter.Contains("="))
                {
                    var matches = RegexDefinitions.VariableMappingRegex.Matches(parameter);
                    var firstMatch = matches.OfType<Match>().FirstOrDefault();

                    if (firstMatch == null)
                        continue;

                    var results = firstMatch.Groups
                        .OfType<Group>()
                        .Select(x => x.Value)
                        .ToArray();

                    if (results.Length != 4)
                        continue;

                    var variableName = results[1].Trim('\"');
                    var variableRawValue = results[3].Trim('\"');

                    var targetVariable = jobSession.RootContext[variableName];
                    targetVariable.UseFormula = true;
                    targetVariable.Formula.Content = variableRawValue;
                }
                // if there was no mapping indicator
                else
                {
                    float decValue;
                    BaseField newVariable;
                    var rawValue = parameter.Trim('\"');

                    if (float.TryParse(rawValue, out decValue))
                    {
                        newVariable = Field<float>.Create(string.Format("arg{0}", argsCount), decValue, false, true);
                    }
                    else
                    {
                        newVariable = Field<string>.Create(string.Format("arg{0}", argsCount), rawValue, false, true);
                    }

                    jobSession.RootContext.Add(newVariable);
                    argsCount++;
                }
            }

            RockLog.FlushLogs();

            jobSession.Finished += OnJobSessionEnded;
            JobSessionController.StartSession(jobSession);
        }

        private static void OnJobSessionEnded()
        {
            EditorApplication.Exit(JobSessionController.IsSessionSuccess ? 0 : 1);
        }

        private static bool TryParseArguments(string methodName, out string jobPath, out string[] parameters)
        {
            jobPath = null;
            parameters = null;

            var allArgs = Environment.GetCommandLineArgs();
            var argStart = Array.IndexOf(allArgs, methodName) + 1;
            var argEnd = allArgs.FirstIndexOfContains("-", argStart);

            if (argEnd == -1)
                argEnd = allArgs.Length;

            int paramsLength = argEnd - argStart - 1;

            if (paramsLength == -1)
            {
                RockLog.WriteLine(LogTier.Error, "Failed to parse arguments. No job file path specified.", true);
                return false;
            }

            jobPath = allArgs[argStart];
            parameters = new string[paramsLength];
            Array.Copy(allArgs, argStart + 1, parameters, 0, paramsLength);

            return true;
        }
    }
}