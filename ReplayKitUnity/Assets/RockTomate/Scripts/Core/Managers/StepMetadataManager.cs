using System;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using HardCodeLab.RockTomate.Core.Data;
using HardCodeLab.RockTomate.Core.Steps;
using HardCodeLab.RockTomate.Core.Metadata;
using HardCodeLab.RockTomate.Core.Extensions;
using HardCodeLab.RockTomate.Core.Attributes;

namespace HardCodeLab.RockTomate.Core.Managers
{
    /// <summary>
    /// Responsible for fetching and generating metadata for all unique steps.
    /// </summary>
    [InitializeOnLoad]
    public static class StepMetadataManager
    {
        private static List<Type> _stepTypes;
        private static List<string> _stepCategories;

        /// <summary>
        /// Dictionary that stores all steps' metadata that are associated with a job.
        /// </summary>
        private static readonly Dictionary<Type, StepMetadata> StepsMetadata
            = new Dictionary<Type, StepMetadata>();

        public static readonly Dictionary<string, List<Type>> CategorizedStepTypes
            = new Dictionary<string, List<Type>>();

        /// <summary>
        /// Assemblies which should be ignored
        /// </summary>
        private static readonly string[] IgnoredAssemblies =
        {
            "RockTomate.Tests",
            "RockTomate.Tests.Core",
            "RockTomate.Tests.Editor"
        };

        /// <summary>
        /// Gets all step types
        /// </summary>
        /// <returns>Returns a list of step types.</returns>
        [InitializeOnLoadMethod]
        public static List<Type> GetAllStepTypes()
        {
            if (_stepTypes != null)
                return _stepTypes;

            _stepTypes = typeof(Step).GetDerivedFrom(
                t => !t.IsAbstract && t.HasAttribute<StepDescriptionAttribute>(),
                IgnoredAssemblies
            );

            // process step categories
            foreach (var stepType in _stepTypes)
            {
                var stepMetadata = GetMetadata(stepType);
                var category = stepMetadata != null
                    ? stepMetadata.Category ?? "General"
                    : "General";

                List<Type> categoryList;
                if (CategorizedStepTypes.TryGetValue(category, out categoryList))
                {
                    categoryList.Add(stepType);
                }
                else
                {
                    categoryList = new List<Type> {stepType};
                    CategorizedStepTypes.Add(category, categoryList);
                }
            }

            return _stepTypes;
        }

        /// <summary>
        /// Gets all step categories.
        /// </summary>
        /// <returns>Returns a list of strings with step categories.</returns>
        public static List<string> GetAllStepCategories()
        {
            if (_stepCategories != null)
                return _stepCategories;

            var stepTypes = GetAllStepTypes();
            var categories = new HashSet<string>();
            _stepCategories = new List<string>();

            foreach (var stepType in stepTypes)
            {
                StepMetadata stepMetadata;
                FetchMetadata(stepType, out stepMetadata);

                if (categories.Contains(stepMetadata.Category))
                    continue;

                categories.Add(stepMetadata.Category);
                _stepCategories.Add(stepMetadata.Category);
            }

            // order step categories in alphabetical order (ignore quotes when sorting)
            _stepCategories = _stepCategories
                .OrderBy(x => x.Trim('"', '\''))
                .ToList();

            return _stepCategories;
        }

        public static List<Type> GetStepTypesByCategory(string category)
        {
            return CategorizedStepTypes[category];
        }

        /// <summary>
        /// Generates the metadata for all steps inside of a Job.
        /// </summary>
        /// <param name="job">The Job from which step metadata will be generated.</param>
        public static void GenerateMetadata(Job job)
        {
            if (job == null)
                return;

            var steps = job.GetAllSteps();

            foreach (var step in steps)
            {
                StepMetadata stepMetadata;
                FetchMetadata(step.GetType(), out stepMetadata);
            }
        }

        private static void FetchMetadata(Type stepType, out StepMetadata stepMetadata)
        {
            stepMetadata = StepMetadata.Create(stepType);
            StepMetadata existingMetadata;

            if (!StepsMetadata.TryGetValue(stepType, out existingMetadata))
            {
                StepsMetadata.Add(stepType, stepMetadata);
            }
            else
            {
                if (!existingMetadata.Equals(stepMetadata))
                {
                    StepsMetadata[stepType] = stepMetadata;
                }
            }
        }

        public static StepMetadata GetMetadata(Type stepType)
        {
            StepMetadata stepMetadata;
            if (!StepsMetadata.TryGetValue(stepType, out stepMetadata))
                FetchMetadata(stepType, out stepMetadata);

            return stepMetadata;
        }
    }
}