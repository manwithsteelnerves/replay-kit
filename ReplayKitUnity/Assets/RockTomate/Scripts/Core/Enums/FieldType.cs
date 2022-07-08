namespace HardCodeLab.RockTomate.Core.Enums
{
    /// <summary>
    /// Used to identify the type of the BaseField.
    /// </summary>
    public enum FieldType
    {
        /// <summary>
        /// The field is input, which means it can receive user input.
        /// </summary>
        Input,

        /// <summary>
        /// The field is output-only, meaning its contents are meant to be outputted to a variable.
        /// </summary>
        Output,
    }
}