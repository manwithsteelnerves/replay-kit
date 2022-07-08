using System;
using System.IO;
using UnityEditor;
using HardCodeLab.RockTomate.Core.Data;
using HardCodeLab.RockTomate.Core.Helpers;
using HardCodeLab.RockTomate.Core.Logging;
using HardCodeLab.RockTomate.Core.Managers;
using HardCodeLab.RockTomate.Core.Definitions;

namespace HardCodeLab.RockTomate
{
    /// <summary>
    /// A simplified wrapper to quickly run jobs.
    /// </summary>
    public static class Jobs
    {
        /// <summary>
        /// Runs a job.
        /// </summary>
        /// <param name="jobPath">Relative path to a Job.</param>
        public static void Start(string jobPath)
        {
            // check if job file exists
            if (!File.Exists(PathHelpers.GetFullPath(jobPath)))
            {
                throw RockLog.LogException(new Exception(string.Format("Unable to run a job at {0} because it doesn't exist.", jobPath)));
            }

            var job = AssetDatabase.LoadAssetAtPath<Job>(jobPath);
            Start(job);
        }

        /// <summary>
        /// Runs a job.
        /// </summary>
        /// <param name="job">Job to run.</param>
        public static void Start(Job job)
        {
            // check if Unity is running in batch mode
            if (RockTomateDefinitions.General.IsBatchMode)
                throw new Exception("Cannot run this unless Unity is in Editor Mode.");

            JobSessionController.StartSession(job);
        }

        /// <summary>
        /// Stops a currently running job.
        /// </summary>
        public static void Stop()
        {
            JobSessionController.StopSession();
        }
    }
}