using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using HardCodeLab.RockTomate.Core.Data;
using HardCodeLab.RockTomate.Core.Helpers;

namespace HardCodeLab.RockTomate.Core.Managers
{
    /// <summary>
    /// Used to discover and locate all available Jobs within the Unity project.
    /// </summary>
    public static class JobLocator
    {
        private static readonly Dictionary<Guid, Job> Jobs = new Dictionary<Guid, Job>();
        public delegate void JobLocatorEvent(Job job);

        /// <summary>
        /// Invoked when a Job has been created or imported into the project.
        /// </summary>
        public static event JobLocatorEvent JobAdded;

        /// <summary>
        /// Invoked when a Job has been removed from the project.
        /// </summary>
        public static event JobLocatorEvent JobRemoved;
        
        /// <summary>
        /// Tries to retrieve a Job by its GUID.
        /// </summary>
        /// <param name="jobId">Job id.</param>
        /// <param name="job">Found job.</param>
        /// <returns>Returns true if job has been located. Returns false if it has not been found.</returns>
        public static bool TryGetJob(Guid jobId, out Job job)
        {
            return Jobs.TryGetValue(jobId, out job);
        }

        /// <summary>
        /// Add a job to the registry.
        /// </summary>
        /// <param name="job">Job that will be registered.</param>
        /// <param name="notify">Whether or not <seealso cref="OnJobAdded"/> should be invoked if job has been successfully added.</param>
        public static void AddJob(Job job, bool notify = true)
        {
            if (Jobs.ContainsKey(job.Id))
                return;

            Jobs.Add(job.Id, job);

            if (notify)
                OnJobAdded(job);
        }

        /// <summary>
        /// Removes the job from the registry.
        /// </summary>
        /// <param name="job">Job that will be removed from the registry.</param>
        /// <param name="notify">Whether or not <seealso cref="OnJobRemoved"/> should be invoked if job has been successfully removed.</param>
        public static void RemoveJob(Job job, bool notify = true)
        {
            Jobs.Remove(job.Id);

            if (notify)
                OnJobRemoved(job);
        }

        /// <summary>
        /// Called when method has been initialized
        /// </summary>
        [InitializeOnLoadMethod]
        private static void OnInitialize()
        {
            LocateAllJobAssets();
            GlobalAssetPostProcessorEvents.AssetsImported += OnAssetsImported;
            GlobalAssetPreProcessorEvents.AssetWillBeDeleted += OnAssetWillBeDeleted;
        }

        private static void OnAssetWillBeDeleted(string assetPath)
        {
            var assetType = AssetDatabase.GetMainAssetTypeAtPath(assetPath);
            if (assetType != typeof(Job))
                return;
            
            var job = AssetDatabase.LoadAssetAtPath<Job>(assetPath);
            RemoveJob(job);
        }

        private static void OnAssetsImported(string[] assetPaths)
        {
            foreach (var path in assetPaths)
            {
                var assetType = AssetDatabase.GetMainAssetTypeAtPath(path);
                if (assetType != typeof(Job))
                    continue;
                
                var job = AssetDatabase.LoadAssetAtPath<Job>(path);
                AddJob(job);
            }
        }

        /// <summary>
        /// Loads all available job assets into a dictionary.
        /// </summary>
        private static void LocateAllJobAssets()
        {
            Jobs.Clear();

            var loadedJobAssets = AssetHelpers.LoadAllAssetsOfType<Job>();

            foreach (var job in loadedJobAssets)
            {
                // warn user if job IDs are the same
                if (Jobs.ContainsKey(job.Id))
                {
                    Debug.LogWarning(string.Format("Jobs '{0}' and '{1}' share the same GUID ({2}). To fix this, open either Job, make any minor change to it, then save.",
                        Jobs[job.Id].name, job.name, job.Id));
                    continue;
                }

                Jobs.Add(job.Id, job);
            }
        }

        private static void OnJobAdded(Job job)
        {
            var handler = JobAdded;
            if (handler != null) handler(job);
        }

        private static void OnJobRemoved(Job job)
        {
            var handler = JobRemoved;
            if (handler != null) handler(job);
        }
    }
}