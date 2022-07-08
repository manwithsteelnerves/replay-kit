using System;
using System.Linq;
using System.Collections.Generic;
using HardCodeLab.RockTomate.Core.Enums;
using HardCodeLab.RockTomate.Core.Steps;
using HardCodeLab.RockTomate.Core.Helpers;
using HardCodeLab.RockTomate.Core.Extensions;
using HardCodeLab.RockTomate.Core.Attributes;

namespace HardCodeLab.RockTomate.Core.Metadata
{
    /// <summary>
    /// Stores the metadata for RockAction object.
    /// </summary>
    public class StepMetadata
    {
        /// <summary>
        /// List of input fields.
        /// </summary>
        public readonly List<FieldMetadata> InputFields = new List<FieldMetadata>();

        /// <summary>
        /// List of output fields.
        /// </summary>
        public readonly List<FieldMetadata> OutputFields = new List<FieldMetadata>();

        /// <summary>
        /// Categorized metadata of input fields.
        /// Tuple Item 1: Field category.
        /// Tuple Item 2: List of associated fields.
        /// </summary>
        public readonly Dictionary<string, List<FieldMetadata>> CategorizedInputFields = new Dictionary<string, List<FieldMetadata>>();

        /// <summary>
        /// Categorized metadata of output fields.
        /// Tuple Item 1: Field category.
        /// Tuple Item 2: List of associated fields.
        /// </summary>
        public readonly Dictionary<string, List<FieldMetadata>> CategorizedOutputFields = new Dictionary<string, List<FieldMetadata>>();

        /// <summary>
        /// Gets the name of the Step.
        /// </summary>
        public readonly string Name;

        /// <summary>
        /// Gets the description of the step.
        /// </summary>
        public readonly string Description;

        /// <summary>
        /// Gets the category of the step.
        /// </summary>
        public readonly string Category;

        /// <summary>
        /// Whether this step has any input or output fields.
        /// </summary>
        public readonly bool HasFields;

        /// <summary>
        /// Whether this step has only input fields.
        /// </summary>
        public readonly bool HasOnlyInputFields;

        /// <summary>
        /// Whether this step has only output fields.
        /// </summary>
        public readonly bool HasOnlyOutputFields;

        /// <summary>
        /// Whether this step has any input fields.
        /// </summary>
        public readonly bool HasInputFields;

        /// <summary>
        /// Whether this step has any output fields.
        /// </summary>
        public readonly bool HasOutputFields;

        /// <summary>
        /// Creates an instance of StepMetadata from Step object.
        /// </summary>
        /// <param name="step">The step type from which metadata will be based on.</param>
        /// <returns>Returns an instantiated step metadata.</returns>
        public static StepMetadata Create(Step step)
        {
            return Create(step.GetType());
        }

        /// <summary>
        /// Creates the instance of step metadata.
        /// </summary>
        /// <param name="stepType">The step type from which metadata will be based on.</param>
        /// <returns>Returns an instantiated step metadata.</returns>
        public static StepMetadata Create(Type stepType)
        {
            return new StepMetadata(stepType);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="StepMetadata"/> class.
        /// </summary>
        /// <param name="stepType">Step type from which metadata will be generated.</param>
        protected StepMetadata(Type stepType)
        {
            Name = stepType.Name;
            InitializeFields();

            StepDescriptionAttribute descriptionAttribute;
            if (stepType.TryGetAttribute(out descriptionAttribute))
            {
                Name = descriptionAttribute.Name ?? stepType.Name.SplitCamelCase();
                Description = descriptionAttribute.Description;
                Category = descriptionAttribute.Category;
            }

            var fieldInfos = stepType.GetMembers();
            foreach (var fieldInfo in fieldInfos)
            {
                var fieldMetadata = FieldMetadata.Create(fieldInfo);
                if (fieldMetadata == null)
                    continue;

                if (fieldMetadata.Type == FieldType.Input)
                {
                    AddFieldMetadataToList(ref CategorizedInputFields, ref InputFields, fieldMetadata);
                }
                else
                {
                    AddFieldMetadataToList(ref CategorizedOutputFields, ref OutputFields, fieldMetadata);
                }
            }

            HasInputFields = InputFields.Count > 0;
            HasOutputFields = OutputFields.Count > 0;
            HasFields = HasInputFields || HasOutputFields;
            HasOnlyInputFields = HasInputFields && !HasOutputFields;
            HasOnlyOutputFields = HasOutputFields && !HasInputFields;
        }

        /// <summary>
        /// Initializes field dictionaries to make sure that the first item is a non-categorized field.
        /// </summary>
        private void InitializeFields()
        {
            CategorizedInputFields.Add(FieldAttribute.DefaultCategory, new List<FieldMetadata>());
            CategorizedOutputFields.Add(FieldAttribute.DefaultCategory, new List<FieldMetadata>());
        }

        /// <summary>
        /// Adds a field metadata to the field dictionary list, sorting by category.
        /// </summary>
        /// <param name="fieldDictionary">Reference to a field dictionary to which field metadata will be added.</param>
        /// <param name="fieldList">Reference to a field list to which field metadata will be added.</param>
        /// <param name="fieldMetadata">Field metadata that will be added.</param>
        private static void AddFieldMetadataToList(ref Dictionary<string, List<FieldMetadata>> fieldDictionary, ref List<FieldMetadata> fieldList, FieldMetadata fieldMetadata)
        {
            fieldList.Add(fieldMetadata);

            // categorize the field metadata into appropriate category
            List<FieldMetadata> list;
            if (!fieldDictionary.TryGetValue(fieldMetadata.Category, out list))
            {
                list = new List<FieldMetadata> { fieldMetadata };
                fieldDictionary.Add(fieldMetadata.Category, list);
            }
            else
            {
                list.Add(fieldMetadata);
            }
        }

        protected bool Equals(StepMetadata other)
        {
            if (!string.Equals(Name, other.Name))
                return false;

            if (!string.Equals(Description, other.Description))
                return false;

            if (!string.Equals(Category, other.Category))
                return false;

            if (!CategorizedInputFields.All(other.CategorizedInputFields.Contains))
                return false;

            if (!CategorizedOutputFields.All(other.CategorizedOutputFields.Contains))
                return false;

            return true;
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

            return Equals((StepMetadata)obj);
        }

        /// <inheritdoc />
        public override int GetHashCode()
        {
            unchecked
            {
                var hashCode = (CategorizedInputFields != null ? CategorizedInputFields.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ (CategorizedOutputFields != null ? CategorizedOutputFields.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ (Name != null ? Name.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ (Description != null ? Description.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ (Category != null ? Category.GetHashCode() : 0);
                return hashCode;
            }
        }
    }
}