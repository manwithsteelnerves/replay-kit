using System;
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using HardCodeLab.RockTomate.Core.Helpers;
using HardCodeLab.RockTomate.Core.Definitions;

namespace HardCodeLab.RockTomate.Core.Data
{
    /// <summary>
    /// Stores all event data.
    /// There can be only 1 event data per Unity project.
    /// </summary>
    [Serializable]
    public class EventManagerData : SerializedData
    {
        private static string _dataPath;
        private static EventManagerData _data;

        /// <summary>
        /// Default file path of this instance
        /// </summary>
        public static string DataPath
        {
            get
            {
                if (_dataPath == null)
                {
                    _dataPath = PathHelpers.ConvertToAssetsPath(Path.Combine(RockTomateDefinitions.DirInfo.RootAssetPath, "events_manager_data.asset"));
                }

                return _dataPath;
            }
        }

        /// <summary>
        /// An instance of EventSystemData
        /// </summary>
        public static EventManagerData Data
        {
            get
            {
                if (_data == null)
                {
                    _data = File.Exists(DataPath)
                        ? AssetDatabase.LoadAssetAtPath<EventManagerData>(DataPath)
                        : AssetHelpers.CreateAsset<EventManagerData>(DataPath);
                }

                return _data;
            }
        }

        /// <summary>
        /// Retrieves event data based on event type.
        /// </summary>
        /// <param name="eventType">Event type to look-up.</param>
        /// <returns>Instance of event data.</returns>
        public static EventData GetData(Type eventType)
        {
            var eventFullname = eventType.FullName ?? string.Empty;
            EventData eventData;
            Data.Events.TryGetValue(eventFullname, out eventData);
            return eventData;
        }

        /// <summary>
        /// All events mapped to key representing name of an event.
        /// </summary>
        [SerializeField]
        public Dictionary<string, EventData> Events = new Dictionary<string, EventData>();
    }
}