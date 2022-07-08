using System;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using HardCodeLab.RockTomate.Core.Data;
using HardCodeLab.RockTomate.Core.Steps;
using HardCodeLab.RockTomate.Core.Managers;
using HardCodeLab.RockTomate.Core.Attributes;
using HardCodeLab.RockTomate.Core.Definitions;
using HardCodeLab.RockTomate.Core.Helpers;

namespace HardCodeLab.RockTomate.Core.Extensions
{
    /// <summary>
    /// Extensions for Step class.
    /// </summary>
    public static class StepExtensions
    {
        /// <summary>
        /// Gets all nested steps of this step.
        /// </summary>
        /// <param name="step">The step.</param>
        /// <returns></returns>
        public static List<Step> GetAllSteps(this Step step)
        {
            var steps = new List<Step>();
            if (step == null || step.Children == null)
                return steps;

            foreach (var childStep in step.Children)
            {
                steps.Add(childStep);
                steps.AddRange(childStep.GetAllSteps());
            }

            return steps;
        }

        /// <summary>
        /// Gets all fields with <see cref="InputFieldAttribute"/>.
        /// </summary>
        /// <param name="step">Step which fields will be fetched.</param>
        /// <returns>Array of fields.</returns>
        public static FieldInfo[] GetFields(this Step step)
        {
            return GetFields(step.GetType());
        }

        /// <summary>
        /// Creates a temporary directory for a given step
        /// </summary>
        /// <param name="step">Step for which a directory will be made.</param>
        /// <returns>Returns a path to temp step directory.</returns>
        public static string MakeTempDirectory(this Step step)
        {
            var newTempDirPath = PathHelpers.Combine(RockTomateDefinitions.DirInfo.StepsTempPath, string.Format("{0}-{1}", step.GetType().Name, step.Id.ToString()));

            // delete an existing temp directory if it already exists
            if (Directory.Exists(newTempDirPath))
                Directory.Delete(newTempDirPath, true);

            Directory.CreateDirectory(newTempDirPath);

            return newTempDirPath;
        }

        /// <summary>
        /// Gets all fields with <see cref="InputFieldAttribute"/>.
        /// </summary>
        /// <param name="stepType">The type of the Step which fields will be fetched.</param>
        /// <returns>Array of fields.</returns>
        public static FieldInfo[] GetFields(this Type stepType)
        {
            return stepType
                .GetFields()
                .Where(x =>
                    x.HasAttribute<InputFieldAttribute>() &&
                    (x.IsPublic || x.HasAttribute<SerializeField>()))
                .ToArray();
        }

        /// <summary>
        /// Updates step metadata of a step to match with the step metadata manager.
        /// </summary>
        /// <param name="step">Step which metadata will be updated</param>
        public static void UpdateStepMetadata(this Step step)
        {
            var newMetadata = StepMetadataManager.GetMetadata(step.GetType());
            var newInputFields = newMetadata.InputFields;
            var newOutputFields = newMetadata.OutputFields;

            // remove old formula data
            step.Formulas = step.Formulas
                .Where(x => newInputFields.Any(y => y.InternalName.Equals(x.Key)))
                .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);

            // add missing formulas
            foreach (var inputField in newInputFields)
            {
                FormulaCollection formulaCollection;
                if (step.Formulas.TryGetValue(inputField.InternalName, out formulaCollection))
                    continue;

                formulaCollection = FormulaCollection.Create(Formula.Create(inputField));
                step.Formulas.Add(inputField.InternalName, formulaCollection);
            }

            // remove old output data
            step.OutputFieldData = step.OutputFieldData
                .Where(x => newOutputFields.Any(y => y.InternalName.Equals(x.Key)))
                .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);

            // add missing output data
            foreach (var outputField in newOutputFields)
            {
                OutputFieldData outputData;
                if (!step.OutputFieldData.TryGetValue(outputField.InternalName, out outputData))
                {
                    outputData = new OutputFieldData();
                    step.OutputFieldData.Add(outputField.InternalName, outputData);
                }
            }
        }
    }
}