using HardCodeLab.RockTomate.Core.Enums;

namespace HardCodeLab.RockTomate.Core.Attributes
{
    /// <inheritdoc />
    /// <summary>
    /// Used to store information about output field.
    /// </summary>
    /// <seealso cref="FieldAttribute" />
    public sealed class OutputFieldAttribute : FieldAttribute
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OutputFieldAttribute"/> class.
        /// </summary>
        /// <param name="name">Name of the field which will show up in editor.</param>
        /// <param name="tooltip">Tooltip that will show up when user hovers his cursor over the field.</param>
        /// <param name="category">Field category.</param>
        public OutputFieldAttribute(string name = "", string tooltip = "", string category = DefaultCategory)
            : base(name, tooltip, FieldMode.NoFormula, category)
        {
        }
    }
}