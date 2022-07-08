using System;
using HardCodeLab.RockTomate.Core.Enums;
using HardCodeLab.RockTomate.Core.Helpers;
using HardCodeLab.RockTomate.Core.Definitions;

namespace HardCodeLab.RockTomate.Core.Data
{
    /// <summary>
    /// Used to store output data
    /// </summary>
    [Serializable]
    public class OutputFieldData
    {
        /// <summary>
        /// Name of the variable which value will be updated.
        /// </summary>
        public string Content;

        public OutputFieldData(string content = "")
        {
            Content = content;
        }

        /// <summary>
        /// Tries to set the value of a variable with a new value.
        /// </summary>
        /// <param name="context">JobContext which variable will be modified.</param>
        /// <param name="newValue">New value of a variable.</param>
        /// <returns>Returns true if updating of variable was a success.</returns>
        public bool TrySetVariable(JobContext context, object newValue)
        {
            var rawValue = Content;
            var hasMacro = RegexDefinitions.MacroMethodRegex.IsMatch(rawValue);

            // If output field has a macro
            if (hasMacro)
            {
                object resolvedObject;
                return MacroHelpers.TryRunMacro(context, FieldType.Output, rawValue, false, out resolvedObject, newValue);
            }

            var variableName = Content.Trim('%');

            // check if variable is reachable
            if (string.IsNullOrEmpty(variableName))
                return false;

            // if variable doesn't exist then create one
            BaseField field;
            if (!context.TryGetField(variableName, out field))
            {
                field = Field<object>.Create(variableName, newValue, true);
                context.Add(field);
            }

            // update variable value with a new one
            field.SetValue(newValue);

            return true;
        }

        protected bool Equals(OutputFieldData other)
        {
            return string.Equals(Content, other.Content);
        }

        /// <inheritdoc />
        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj))
                return false;

            if (ReferenceEquals(this, obj))
                return true;

            if (obj.GetType() != GetType())
                return false;

            return Equals((OutputFieldData)obj);
        }

        /// <inheritdoc />
        public override int GetHashCode()
        {
            return (Content != null ? Content.GetHashCode() : 0);
        }
    }
}