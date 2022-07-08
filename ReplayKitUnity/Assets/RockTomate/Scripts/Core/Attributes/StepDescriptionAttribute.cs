using System;

namespace HardCodeLab.RockTomate.Core.Attributes
{
    /// <inheritdoc />
    /// <summary>
    /// Stores the description of the Step.
    /// </summary>
    /// <seealso cref="T:System.Attribute" />
    [AttributeUsage(AttributeTargets.Class)]
    public class StepDescriptionAttribute : Attribute
    {

        /// <summary>
        /// The default category of the action
        /// </summary>
        public const string DefaultCategory = "General";

        /// <summary>
        /// Gets the name of the Step.
        /// </summary>
        public readonly string Name;

        /// <summary>
        /// Gets the description of the Step.
        /// </summary>
        public readonly string Description;

        /// <summary>
        /// Gets the category of the Step.
        /// </summary>
        public readonly string Category;

        public StepDescriptionAttribute(string name = "Untitled Step", string description = "n/a", string category = DefaultCategory)
        {
            Name = name;
            Description = description;
            Category = category;
        }
    }
}