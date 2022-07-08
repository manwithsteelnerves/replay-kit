using System;
using System.Collections.Generic;
using UnityEngine;

namespace HardCodeLab.RockTomate.Core.Data
{
    /// <summary>
    /// Stores event data for specific event, such as Jobs to invoke and variables to pass.
    /// </summary>
    [Serializable]
    public class EventData
    {
        /// <summary>
        /// Whether or not this event is being listened to.
        /// </summary>
        public bool IsSubscribed = false;
        
        /// <summary>
        /// Stores all Jobs and their variable mappings that will be invoked if this event passes.
        /// </summary>
        [SerializeField]
        public List<JobEvent> JobEvents = new List<JobEvent>();

        /// <summary>
        /// Invokes all jobs, passing parameters in the process.
        /// </summary>
        /// <param name="jobContext">Job context that has variable reference to event values.</param>
        /// <param name="args">Event argument values.</param>
        public List<JobSession> CreateJobSessionsForEvent(JobContext jobContext, object[] args)
        {
            var jobSessions = new List<JobSession>();

            // create job sessions for each job
            foreach (var jobEvent in JobEvents)
            {
                if (!jobEvent.Enabled)
                    continue;
                
                var jobSession = jobEvent.CreateJobSession(jobContext, args);
                if (jobSession == null)
                    continue;
                
                jobSessions.Add(jobSession);
            }

            return jobSessions;
        }
    }
}