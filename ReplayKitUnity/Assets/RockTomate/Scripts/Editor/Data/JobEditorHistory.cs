using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using HardCodeLab.RockTomate.Core.Data;
using HardCodeLab.RockTomate.Core.Helpers;
using HardCodeLab.RockTomate.Core.Managers;
using HardCodeLab.RockTomate.Libraries.OdinSerializer;
using HardCodeLab.RockTomate.Core.Extensions;
using HardCodeLab.RockTomate.Core.Preferences;
using HardCodeLab.RockTomate.Core.Definitions;

namespace HardCodeLab.RockTomate.Editor.Data
{
    /// <summary>
    /// Stores history of opened jobs.
    /// </summary>
    [Serializable]
    public class JobEditorHistory
    {
        private static JobEditorHistory _data;
        private const string FileName = "RockTomateJobEditorHistory.data";

        /// <summary>
        /// Returns an instance of <see cref="JobEditorHistory"/>.
        /// </summary>
        public static JobEditorHistory Data
        {
            get
            {
                if (_data == null)
                {
                    // try loading it
                    if (File.Exists(FilePath))
                    {
                        _data = SerializationHelpers.Load<JobEditorHistory>(FilePath);
                    }
                    // if not found, create one
                    else
                    {
                        _data = new JobEditorHistory();
                        SerializationHelpers.Save(_data, FilePath);
                    }
                }

                return _data;
            }
        }

        /// <summary>
        /// File path
        /// </summary>
        public static readonly string FilePath = PathHelpers.Combine(RootVariableDefinitions.RootVariables["LibraryDir"].GetValue().ToString(), FileName);

        [InitializeOnLoadMethod]
        private static void OnLoad()
        {
            JobLocator.JobRemoved += delegate (Job job)
            {
                var removedJobId = job.Id;
                Data._recentJobAssetIds = Data._recentJobAssetIds
                    .Where(x => !x.Equals(job.Id))
                    .ToList();

                for (int i = Data._recentJobAssetIds.Count - 1; i >= 0; i--)
                {
                    var jobId = Data._recentJobAssetIds[i];
                    if (removedJobId != jobId)
                        continue;

                    Data._recentJobAssetIds.RemoveAt(i);
                }

                Save();
            };
        }

        /// <summary>
        /// Returns a list of all recent job names.
        /// </summary>
        /// <returns>List of <see cref="Job"/> instances.</returns>
        public static List<Job> GetRecentJobs()
        {
            var jobs = new List<Job>();
            foreach (var jobId in Data._recentJobAssetIds)
            {
                Job job;
                if (!JobLocator.TryGetJob(jobId, out job))
                    continue;
                 
                jobs.Add(job);
            }

            return jobs;
        }

        /// <summary>
        /// Adds a specified job to the recent list.
        /// </summary>
        /// <param name="job">Job instance.</param>
        public static void Add(Job job)
        {
            int existingJobIndex = -1;

            for (var i = 0; i < Data._recentJobAssetIds.Count; i++)
            {
                var existingJobId = Data._recentJobAssetIds[i];
                if (job.Id == existingJobId)
                {
                    existingJobIndex = i;
                    break;
                }
            }

            // if the given job has already been added
            if (existingJobIndex > -1)
            {
                // move existing job to the front
                Data._recentJobAssetIds.Move(existingJobIndex, 0);
            }
            else
            {
                Data._recentJobAssetIds.Insert(0, job.Id);

                // remove older entries if required
                if (Data._recentJobAssetIds.Count > RTPreferences.Data.MaxRecentJobHistorySize)
                    Data._recentJobAssetIds = Data._recentJobAssetIds.GetRange(0, RTPreferences.Data.MaxRecentJobHistorySize);
            }

            Save();
        }

        /// <summary>
        /// Saves this file.
        /// </summary>
        public static void Save()
        {
            SerializationHelpers.Save(Data, FilePath);
        }

        /// <summary>
        /// Clears the recent jobs history.
        /// </summary>
        public static void Clear()
        {
            Data._recentJobAssetIds.Clear();
            Save();
        }

        /// <summary>
        /// Contains a list of Ids of all recent jobs.
        /// </summary>
        [OdinSerialize]
        private List<Guid> _recentJobAssetIds = new List<Guid>();
    }
}