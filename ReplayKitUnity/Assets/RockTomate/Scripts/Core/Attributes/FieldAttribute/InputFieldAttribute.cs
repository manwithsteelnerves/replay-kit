using HardCodeLab.RockTomate.Core.Enums;

namespace HardCodeLab.RockTomate.Core.Attributes
{
    /// <inheritdoc />
    /// <summary>
    /// Specifies that a given field or property will be exposed in RockAction property editor.
    /// </summary>
    /// <seealso cref="FieldAttribute" />
    public sealed class InputFieldAttribute : FieldAttribute
    {
        /// <summary>
        /// Specifies whether this input field is required for the Step to run.
        /// </summary>
        public readonly bool IsRequired;

        /// <inheritdoc />
        /// <summary>
        /// Initializes a new instance of the <see cref="InputFieldAttribute" /> class.
        /// </summary>
        /// <param name="name">Name of the field which will show up in editor.</param>
        /// <param name="tooltip">Tooltip that will show up when user hovers his cursor over the field.</param>
        /// <param name="fieldMode">Specify how would you want field to resolve its value.</param>
        /// <param name="required">Specify whether this input field is required for the Step to run.</param>
        /// <param name="category">Field category.</param>
        public InputFieldAttribute(string name = "", string tooltip = "", FieldMode fieldMode = FieldMode.Default, bool required = false, string category = DefaultCategory)
            : base(name, tooltip, fieldMode, category)
        {
            IsRequired = required;
        }
    }
}