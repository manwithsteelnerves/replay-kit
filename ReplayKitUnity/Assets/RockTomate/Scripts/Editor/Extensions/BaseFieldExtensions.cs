using System;
using System.Collections;
using HardCodeLab.RockTomate.Core.Data;
using HardCodeLab.RockTomate.Core.Extensions;

namespace HardCodeLab.RockTomate.Editor.Extensions
{
    public static class BaseFieldExtensions
    {
        /// <summary>
        /// Gets preview field value in human-readable form.
        /// </summary>
        /// <param name="baseField">Field which values will be extracted.</param>
        /// <returns>Returns field value in human-readable form.</returns>
        public static string GetPrettyContent(this BaseField baseField)
        {
            if (baseField.IsDynamic())
                return "<dynamic variable>";

            if (baseField.ReturnType.IsCollectionArrayType())
            {
                var collection = (IEnumerable)baseField.GetValue();
                return string.Format("[{0}]", collection.ToStringContents(max: 20));
            }

            if (baseField.ReturnType != typeof(string) && !baseField.ReturnType.IsValueType)
                return string.Format("<{0}>", baseField.ReturnType.FullName);

            return baseField.GetValue().ToString();
        }

        /// <summary>
        /// Gets the raw value of the field.
        /// </summary>
        /// <param name="baseField">Field which values will be extracted.</param>
        /// <param name="job">Job from which variables will be used.</param>
        /// <returns>Returns values in human readable form.</returns>
        public static string GetRawValue(this BaseField baseField, Job job = null)
        {
            string fieldValue;

            var fieldObject = job == null
                ? baseField.GetValue()
                : baseField.GetValue(new JobContext(job, null));

            if (fieldObject.GetType().IsCollectionArrayType())
            {
                var collection = (IEnumerable)fieldObject;
                fieldValue = collection.ToStringContents(Environment.NewLine);
            }
            else
            {
                fieldValue = fieldObject.ToString();
            }

            return fieldValue;
        }
        
        /// <summary>
        /// Checks whether a given field is dynamic or not.
        /// </summary>
        /// <param name="baseField">Field to check.</param>
        /// <returns>Returns true if the field is dynamic.</returns>
        public static bool IsDynamic(this BaseField baseField)
        {
            return baseField.GetType().GetGenericTypeDefinition() == typeof(DynamicField<>);
        }
    }
}