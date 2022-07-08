using System;

namespace HardCodeLab.RockTomate.Core.Attributes
{
    /// <summary>
    /// Used to mark a static method in Step class as a method which initializes step prefs.
    /// </summary>
    public class InitPrefsMethod : Attribute
    {
        /// <summary>
        /// Category to which initialized prefs will be associated with.
        /// </summary>
        public readonly string Category;

        /// <inheritdoc />
        public InitPrefsMethod(string category = "General")
        {
            Category = category;
        }
    }
}