namespace HardCodeLab.RockTomate.Core.Enums
{
    /// <summary>
    /// The behaviour of the field.
    /// </summary>
    public enum FieldMode
    {
        /// <summary>
        /// Can resolve field value directly or through formula.
        /// </summary>
        Default,

        /// <summary>
        /// Can resolve field value only directly.
        /// </summary>
        NoFormula,

        /// <summary>
        /// Can resolve field value only through formula.
        /// </summary>
        FormulaOnly,
    }
}