using System;
using HardCodeLab.RockTomate.Core.Enums;

namespace HardCodeLab.RockTomate.Core.Attributes
{
    /// <inheritdoc />
    /// <summary>
    /// Specifies that a given field/property is a macro
    /// </summary>
    /// <seealso cref="T:System.Attribute" />
    [AttributeUsage(AttributeTargets.Class, Inherited = false)]
    public class MacroAttribute : Attribute
    {
        /// <summary>
        /// The key associated with this macro.
        /// </summary>
        public readonly string Key;

        /// <summary>
        /// The type of field this Macro targets
        /// </summary>
        public readonly FieldType FieldType;

        /// <inheritdoc />
        /// <summary>
        /// Initializes a new instance of the <see cref="T:HardCodeLab.RockTomate.Core.Attributes.MacroAttribute" /> class.
        /// </summary>
        /// <param name="fieldType">The type of field this macro targets.</param>
        /// <param name="key">The key that will be associated with this macro.</param>
        public MacroAttribute(FieldType fieldType, string key)
        {
            FieldType = fieldType;
            Key = key;
        }
    }
}