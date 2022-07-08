using System.Collections.Generic;
using HardCodeLab.RockTomate.Core.Data;
using HardCodeLab.RockTomate.Core.Steps;

namespace HardCodeLab.RockTomate.Core.Extensions
{
    /// <summary>
    /// Extensions for <see cref="Data.Job"/>
    /// </summary>
    public static class JobExtensions
    {
        /// <summary>
        /// Gets all steps of this Job (including nested ones).
        /// </summary>
        /// <param name="job">The job that will be checked.</param>
        /// <returns>List of steps.</returns>
        public static List<Step> GetAllSteps(this Job job)
        {
            var steps = new List<Step>();

            foreach (var rootStep in job.Steps)
            {
                if (rootStep == null)
                    continue;

                steps.Add(rootStep);
                steps.AddRange(rootStep.GetAllSteps());
            }

            return steps;
        }

        /// <summary>
        /// Updates step numbers of all steps.
        /// </summary>
        /// <param name="job"></param>
        public static void UpdateStepNumbers(this Job job)
        {
            var steps = job.GetAllSteps();
            for (int i = 0; i < steps.Count; i++)
            {
                steps[i].StepNumber = i + 1;
            }
        }

        /// <summary>
        /// Updates Job's steps' metadata.
        /// </summary>
        /// <param name="job">Job which steps will be updated.</param>
        public static void UpdateJobStepMetadata(this Job job)
        {
            foreach (var step in job.GetAllSteps())
            {
                step.UpdateStepMetadata();
            }
        }
    }
}