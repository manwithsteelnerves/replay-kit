using System;
using System.Collections.Generic;
using UnityEngine;
using HardCodeLab.RockTomate.Core.Logging;
using HardCodeLab.RockTomate.Core.Managers;

namespace HardCodeLab.RockTomate.Core.Data
{
    /// <summary>
    /// Stores variable mapping data for this Job event.
    /// </summary>
    [Serializable]
    public class JobEvent
    {
        /// <summary>
        /// Whether or not this Job should be executed.
        /// </summary>
        public bool Enabled = true;

        /// <summary>
        /// Id of this <see cref="JobEvent"/> instance.
        /// </summary>
        public Guid Id;        
            
        /// <summary>
        /// Id of the Job that will run.
        /// </summary>
        public Guid JobId;

        /// <summary>
        /// Whether or not conditions should be evaluated.
        /// </summary>
        public bool ConditionsEnabled = false;

        /// <summary>
        /// Whether or not job variables will be overriden.
        /// </summary>
        public bool VariableOverridingEnabled = false;
        
        /// <summary>
        /// Conditions required for this event to occur.
        /// </summary>
        public ConditionCollection Conditions;

        /// <summary>
        /// Formula collection for the <see cref="Conditions"/> field.
        /// </summary>
        public FormulaCollection ConditionFormulaCollection;

        /// <summary>
        /// List of variable overrides.
        /// </summary>
        public List<VariableOverride> VariableOverrides = new List<VariableOverride>();
        
        private JobEvent(Guid jobId)
        {
            Id = Guid.NewGuid();
            Conditions = new ConditionCollection();
            ConditionFormulaCollection = FormulaCollection.Create(Formula.Create<Condition>());
            JobId = jobId;
        }

        /// <summary>
        /// Check if this job event should run based on its conditions.
        /// </summary>
        /// <param name="jobContext">Job context that has variable reference to event values.</param>
        /// <returns>Returns true if this Job should run.</returns>
        private bool EvaluateConditions(JobContext jobContext)
        {
            if (!ConditionsEnabled)
                return true;
            
            if (Conditions.IsEmpty)
                return true;

            return Conditions.EvaluateAll(jobContext);
        }

        /// <summary>
        /// Override job context variables with new ones.
        /// </summary>
        /// <param name="intermediateJobContext"></param>
        /// <param name="jobContext"></param>
        /// <returns></returns>
        private bool OverrideVariables(JobContext intermediateJobContext, JobContext jobContext)
        {
            if (!VariableOverridingEnabled)
                return false;

            foreach (var variableOverride in VariableOverrides)
            {
                if (!variableOverride.IsOverridable)
                    continue;

                if (!variableOverride.TryOverrideVariable(intermediateJobContext, jobContext))
                {
                    RockLog.WriteLine(LogTier.Warning, string.Format("Failed to override value for variable \"{0}\"", 
                        variableOverride.VariableName));
                }
            }
            
            return true;
        }

        /// <summary>
        /// Creates a Job Session, with all variables mapped to event argument values.
        /// </summary>
        /// <param name="jobContext">Job context that has variable reference to event values.</param>
        /// <param name="args">Event argument values.</param>
        /// <returns>Returns an instance of a Job Session.</returns>
        public JobSession CreateJobSession(JobContext jobContext, object[] args)
        {
            Job job;
            if (!JobLocator.TryGetJob(JobId, out job))
                return null;
            
            // check if event passes given conditions
            if (!EvaluateConditions(jobContext))
                return null;
            
            // create job session and override variables
            var jobSession = JobSession.Create(job);
            OverrideVariables(jobContext, jobSession.RootContext);
 
            return jobSession;
        }
        
        /// <summary>
        /// Creates a new <see cref="JobEvent"/> instance.
        /// </summary>
        /// <param name="job">Job.</param>
        /// <returns>Returns new instance.</returns>
        public static JobEvent Create(Job job)
        {
            var jobEvent = new JobEvent(job.Id);
            return jobEvent;
        }

        protected bool Equals(JobEvent other)
        {
            return Id.Equals(other.Id);
        }

        /// <inheritdoc />
        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != this.GetType()) return false;
            return Equals((JobEvent) obj);
        }

        /// <inheritdoc />
        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }
    }
}