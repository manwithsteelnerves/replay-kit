using System;
using HardCodeLab.RockTomate.Core.Enums;

namespace HardCodeLab.RockTomate.Core.Attributes
{
    /// <inheritdoc />
    /// <summary>
    /// Superclass for specifying field metadata.
    /// </summary>
    /// <seealso cref="T:System.Attribute" />
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property, Inherited = true)]
    public abstract class FieldAttribute : Attribute
    {
        /// <summary>
        /// Default category for field metadata.
        /// </summary>
        public const string DefaultCategory = "General";

        /// <summary>
        /// Name of the field which will show up in editor.
        /// </summary>
        public readonly string Name;
        
        /// <summary>
        /// Tooltip that will show up when user hovers his cursor over the field.
        /// </summary>
        public readonly string Tooltip;

        /// <summary>
        /// The behaviour of this field when it comes to resolving value.
        /// </summary>
        public readonly FieldMode Mode;

        /// <summary>
        /// Category of the field.
        /// </summary>
        public readonly string Category;

        protected FieldAttribute(string name, string tooltip, FieldMode fieldMode = FieldMode.Default, string category = DefaultCategory)
        {
            Name = name;
            Tooltip = tooltip;
            Mode = fieldMode;
            Category = category;
        }
    }
}