using System;

namespace HardCodeLab.RockTomate.Core.Attributes
{
    /// <summary>
    /// Used to specify the title of the class
    /// </summary>
    [AttributeUsage(AttributeTargets.Class)]
    public class TitleAttribute : Attribute
    {
        /// <summary>
        /// Title of the class.
        /// </summary>
        public readonly string Title;

        /// <summary>
        /// Initializes a new instance of the <see cref="TitleAttribute"/> class.
        /// </summary>
        /// <param name="title">The title of the class.</param>
        public TitleAttribute(string title)
        {
            Title = title;
        }
    }
}