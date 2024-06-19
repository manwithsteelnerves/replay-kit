using System;
using System.Collections.Generic;
using UnityEngine;
using HardCodeLab.RockTomate.Core.Steps;
using HardCodeLab.RockTomate.Core.Extensions;

namespace HardCodeLab.RockTomate.Core.Data
{
    /// <inheritdoc />
    /// <summary>
    /// Stores the data on Automated Job including all of its actions.
    /// </summary>
    /// <seealso cref="T:HardCodeLab.RockTomate.Core.Data.SerializedData" />
    [Serializable]
    [CreateAssetMenu(fileName = DefaultName, menuName = "RockTomate/Job", order = 101)]
    public class Job : SerializedData
    {
        public const string DefaultName = "AutomatedJob.rock.job.asset";

        /// <summary>
        /// Instantiates an empty Job.
        /// </summary>
        public static Job Empty
        {
            get
            {
                var job = CreateInstance<Job>();
                job.TryRegisterSerializedData();
                return job;
            }
        }

        /// <summary>
        /// Root steps created for this Job. Note that these steps may have steps nested within them.
        /// Call <see cref="JobExtensions.GetAllSteps(Job)"/> to get all steps including nested ones.
        /// </summary>
        public List<Step> Steps = new List<Step>();

        /// <summary>
        /// Stores base Job variables
        /// </summary>
        public List<BaseField> Variables = new List<BaseField>();

        /// <summary>
        /// List of variable banks this job is referencing
        /// </summary>
        [SerializeField]
        public List<Field<VariableBank>> ExternalVariableBanks = new List<Field<VariableBank>>();

        /// <summary>
        /// Returns a new instance representing an exact copy of this Job instance.
        /// Note that Id of this Job will also be copied over.
        /// </summary>
        /// <returns>Instance of a Job.</returns>
        public Job CreateCopy()
        {
            var job = Empty;
            job.name = name;
            job.Id = Id;

            // copy steps
            foreach (var originalStep in Steps)
            {
                job.Steps.Add(originalStep.CreateCopy(true));
            }

            // copy variables
            foreach (var originalVariable in Variables)
            {
                job.Variables.Add(originalVariable.CreateCopy());
            }

            // copy variable bank references
            foreach (var original in ExternalVariableBanks)
            {
                var field = (Field<VariableBank>) Field<VariableBank>.Create(original.Name, (VariableBank) original.GetValue());
                field.Formula = original.Formula;
                field.UseFormula = original.UseFormula;
                job.ExternalVariableBanks.Add(field);
            }

            return job;
        }
    }
}