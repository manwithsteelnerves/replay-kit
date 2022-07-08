using System;
using System.Collections;
using System.Collections.Generic;
using HardCodeLab.RockTomate.Core.Data;
using HardCodeLab.RockTomate.Core.Coroutines;
using UnityEngine;

namespace HardCodeLab.RockTomate.Core.Managers
{
    /// <summary>
    /// Used to queue multiple jobs to run.
    /// </summary>
    public static class JobPlanner
    {
        /// <summary>
        /// Determines whether a queue of jobs is in progress or not.
        /// </summary>
        public static bool InProgress { get; private set; }

        /// <summary>
        /// Runs the queue of jobs.
        /// This method will terminate immediately.
        /// </summary>
        /// <param name="jobSessions">List of all job sessions that will run.</param>
        public static void RunQueue(IEnumerable<JobSession> jobSessions)
        {
            EditorCoroutines.StartCoroutine(RunQueueInternal(jobSessions), jobSessions);
        }

        private static IEnumerator RunQueueInternal(IEnumerable<JobSession> jobSessions)
        {
            InProgress = true;

            foreach (var jobSession in jobSessions)
            {
                JobSessionController.StartSession(jobSession);

                // yield until job session ends then move onto the next one
                while (JobSessionController.IsSessionRunning)
                    yield return null;
            }

            InProgress = false;
            yield return null;
        }
    }
}