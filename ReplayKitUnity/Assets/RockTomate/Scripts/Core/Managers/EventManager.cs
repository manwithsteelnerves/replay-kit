using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using HardCodeLab.RockTomate.Core.Data;
using HardCodeLab.RockTomate.Core.Events;
using HardCodeLab.RockTomate.Core.Logging;
using HardCodeLab.RockTomate.Core.Metadata;
using HardCodeLab.RockTomate.Core.Attributes;
using HardCodeLab.RockTomate.Core.Extensions;

namespace HardCodeLab.RockTomate.Core.Managers
{
    public delegate void EventManagerDataEvent();
    
    /// <summary>
    /// Used to manage all RockTomate supported events and invokes necessary Jobs.
    /// </summary>
    public static class EventManager
    {
        /// <summary>
        /// Stores all event metadata.
        /// </summary>
        public static readonly Dictionary<Type, EventMetadata> Events = new Dictionary<Type, EventMetadata>();

        /// <summary>
        /// Invoked when Event Manager data file gets deleted.
        /// </summary>
        public static event EventManagerDataEvent EventManagerDataDeleted;

        /// <summary>
        /// If true, a warning message will be printed to Unity console about deleted Event Manager data.
        /// </summary>
        public static bool NotifyEventDataDeleted = true;

        /// <summary>
        /// Called when method has been initialized
        /// </summary>
        [InitializeOnLoadMethod]
        private static void OnInitialize()
        {
            GlobalAssetPostProcessorEvents.AssetsDeleted += OnAssetsDeleted;
            InitializeEvents();
            LoadEventData();
        }

        /// <summary>
        /// Initializes all event instances and subscribes to them.
        /// </summary>
        private static void InitializeEvents() 
        {
            var eventTypes = typeof(BaseEvent).GetDerivedFrom(
                t => !t.IsAbstract && t.HasAttribute<EventAttribute>()
            );

            // initialize each event type and subscribe to it
            foreach (var eventType in eventTypes)
            {
                var eventTypeFullName = eventType.FullName ?? string.Empty;
                if (eventTypeFullName.IsNullOrWhiteSpace())
                    continue;

                // create event instance and subscribe to it
                var eventInstance = (BaseEvent) Activator.CreateInstance(eventType);
                eventInstance.Event += OnEventInvoked;

                // create event metadata for an event and cache it
                Events.Add(eventInstance.GetType(), EventMetadata.Create(eventInstance));
            }
        }

        /// <summary>
        /// Loads event data. By default, loads the built-in one.
        /// </summary>
        /// <param name="data">EventSystem data that will be loaded.</param>
        public static void LoadEventData(EventManagerData data = null)
        {
            if (data == null)
                data = EventManagerData.Data;

            // make sure that event data includes all event types
            foreach (var keyValuePair in Events)
            {
                var eventTypeFullName = keyValuePair.Key.FullName ?? string.Empty;

                // ignore this event if it's already been added
                if (data.Events.ContainsKey(eventTypeFullName))
                    continue;

                // add this event
                data.Events.Add(eventTypeFullName, new EventData());
            }

            // save changes
            AssetDatabase.SaveAssets();
        }

        /// <summary>
        /// Called when any RockTomate-supported event has been invoked.
        /// </summary>
        /// <param name="eventType">Type of an event invoked.</param>
        /// <param name="args">Event parameters.</param>
        private static void OnEventInvoked(Type eventType, object[] args)
        {
            // ignore this event invocation if a session is already in progress
            if (JobSessionController.IsSessionRunning)
                return;

            // locate event instance that has been invoked
            var eventData = EventManagerData.GetData(eventType);
            if (eventData == null)
                return;

            // check if this event has been subscribed to
            if (!eventData.IsSubscribed)
                return;

            // retrieve event metadata
            var eventMetadata = Events[eventType];

            // create intermediate job context that stores all event parameter values
            // this is used to allow condition collection to resolve event parameter values
            var interJobContext = JobContext.Empty;
            for (var i = 0; i < eventMetadata.Parameters.Length; i++)
            {
                var eventMetadataParameter = eventMetadata.Parameters[i];
                var eventParameterValue = args[i];
                
                interJobContext.Add(eventMetadataParameter.Name, eventParameterValue);
            }
            
            // get all job sessions
            var jobSessions = eventData.CreateJobSessionsForEvent(interJobContext, args);

            // check if there are any jobs to execute
            if (jobSessions.Count == 0)
                return;

            var eventName = eventMetadata.Name;

            RockLog.WriteLine(LogTier.Info, string.Format("Event \"{0}\" has been triggered. {1} job(s) will be executed.", eventName, jobSessions.Count));

            // run each job session
            JobPlanner.RunQueue(jobSessions);
        }

        /// <summary>
        /// Called when any assets get deleted.
        /// Use this to ensure that newly created event data has default data loaded.
        /// </summary>
        /// <param name="assetPaths">Path of assets that were deleted.</param>
        private static void OnAssetsDeleted(string[] assetPaths)
        {
            foreach (var assetPath in assetPaths)
            {
                if (!assetPath.Equals(EventManagerData.DataPath))
                    continue;

                if (NotifyEventDataDeleted)
                    Debug.LogWarning("Event Manager data has been deleted. Creating a new one...");

                LoadEventData();
                OnEventManagerDataDeleted();
            }
        }

        /// <summary>
        /// Retrieves specified event metadata by event type.
        /// </summary>
        /// <param name="eventType">Type of an event which metadata will be retrieved.</param>
        /// <returns>Returns event metadata instance.</returns>
        /// <exception cref="InvalidOperationException">Thrown if supplied type does not derive from <see cref="BaseEvent"/>.</exception>
        public static EventMetadata GetMetadata(Type eventType)
        {
            if (!typeof(BaseEvent).IsAssignableFrom(eventType))
                throw new InvalidOperationException(string.Format("Supplied type '{0}' does not derive from '{1}'",
                    eventType.FullName, typeof(BaseEvent).FullName));

            EventMetadata eventMetadata;
            Events.TryGetValue(eventType, out eventMetadata);
            return eventMetadata;
        }

        private static void OnEventManagerDataDeleted()
        {
            var handler = EventManagerDataDeleted;
            if (handler != null) 
                handler();
        }
    }
}