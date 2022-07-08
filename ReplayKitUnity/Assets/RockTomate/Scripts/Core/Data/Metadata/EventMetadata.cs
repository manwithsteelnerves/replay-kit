using System;
using HardCodeLab.RockTomate.Core.Macros;
using HardCodeLab.RockTomate.Core.Events;
using HardCodeLab.RockTomate.Core.Extensions;
using HardCodeLab.RockTomate.Core.Attributes;

namespace HardCodeLab.RockTomate.Core.Metadata
{
    /// <summary>
    /// Stores information about an event.
    /// </summary>
    public class EventMetadata
    {
        /// <summary>
        /// Type of the event class.
        /// </summary>
        public readonly Type EventType;

        /// <summary>
        /// Display name of the event.
        /// </summary>
        public readonly string Name;

        /// <summary>
        /// Brief, describing the functionality of the event, when it's called etc.
        /// </summary>
        public readonly string Description;

        /// <summary>
        /// All parameters of this event.
        /// </summary>
        public readonly Parameter[] Parameters;

        /// <summary>
        /// Creates an instance of <see cref="EventMetadata"/>.
        /// </summary>
        /// <param name="eventType">Type of an event.</param>
        /// <param name="name">Display name.</param>
        /// <param name="description">Description.</param>
        /// <param name="parameters">Parameters.</param>
        private EventMetadata(Type eventType, string name, string description, Parameter[] parameters)
        {
            EventType = eventType;
            Name = name;
            Description = description;
            Parameters = parameters;
        }

        /// <summary>
        /// Returns an instance of an event metadata.
        /// </summary>
        /// <param name="eventInstance">Event type to create metadata from.</param>
        /// <returns>Returns metadata instance.</returns>
        public static EventMetadata Create(BaseEvent eventInstance)
        {
            var eventType = eventInstance.GetType();
            EventAttribute eventAttribute;
            if (!eventType.TryGetAttribute(out eventAttribute))
                throw new InvalidOperationException(string.Format("Attribute for event not found for type '{0}'", eventType.FullName));

            var name = eventAttribute.Name;
            var description = eventAttribute.Description;
            var parameters = eventInstance.Parameters;
            
            return new EventMetadata(eventType, name, description, parameters);
        }
    }
}