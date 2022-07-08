using System;
using HardCodeLab.RockTomate.Core.Events;

namespace HardCodeLab.RockTomate.Core.Attributes
{
    /// <summary>
    /// Used to give information about <seealso cref="BaseEvent"/>.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class)]
    public class EventAttribute : Attribute
    {
        /// <summary>
        /// Display name of the event.
        /// </summary>
        public readonly string Name;

        /// <summary>
        /// Brief description describing an event.
        /// </summary>
        public readonly string Description;

        /// <summary>
        /// Ctor.
        /// </summary>
        /// <param name="name">Display name of the event.</param>
        /// <param name="description">Brief description describing the event.</param>
        public EventAttribute(string name, string description)
        {
            Name = name;
            Description = description;
        }
    }
}