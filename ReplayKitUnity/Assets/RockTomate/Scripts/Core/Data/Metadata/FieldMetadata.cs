using System;
using System.Reflection;
using System.Collections.Generic;
using UnityEditor;
using HardCodeLab.RockTomate.Core.Enums;
using HardCodeLab.RockTomate.Core.Steps;
using HardCodeLab.RockTomate.Core.Extensions;
using HardCodeLab.RockTomate.Core.Attributes;

namespace HardCodeLab.RockTomate.Core.Metadata
{
    /// <summary>
    /// Used to store metadata about a field for Step metadata.
    /// </summary>
    public class FieldMetadata
    {
        /// <summary>
        /// The BaseField Info object for this field.
        /// </summary>
        private MemberInfo _memberInfo;

        /// <summary>
        /// Cached value of this field.
        /// </summary>
        private object _cachedValue;

        /// <summary>
        /// Gets the field attribute of this field.
        /// </summary>
        private readonly FieldAttribute _fieldAttribute;

        /// <summary>
        /// Actual name of the field.
        /// </summary>
        public readonly string InternalName;

        /// <summary>
        /// Name of the field.
        /// </summary>
        public string Name
        {
            get
            {
                return _fieldAttribute == null || string.IsNullOrEmpty(_fieldAttribute.Name)
                    ? InternalName
                    : _fieldAttribute.Name;
            }
        }

        /// <summary>
        /// Gets the tooltip of the field.
        /// </summary>
        public string Tooltip
        {
            get
            {
                return _fieldAttribute == null
                    ? string.Empty
                    : _fieldAttribute.Tooltip;
            }
        }

        /// <summary>
        /// Gets the category of the field metadata.
        /// </summary>
        public string Category
        {
            get
            {
                return _fieldAttribute == null
                    ? string.Empty
                    : _fieldAttribute.Category;
            }
        }

        /// <summary>
        /// Whether this field allows to be evaluated by a formula.
        /// </summary>
        public readonly FieldMode Mode;

        /// <summary>
        /// A name which will be rendered in the editor.
        /// </summary>
        public readonly string DisplayName;

        /// <summary>
        /// Whether this field is input or output.
        /// </summary>
        public readonly FieldType Type;

        /// <summary>
        /// The type this field is.
        /// </summary>
        public readonly Type ReturnType;

        /// <summary>
        /// Whether the return type of this field is a collection (e.g. array).
        /// </summary>
        public readonly bool IsCollection;

        /// <summary>
        /// Whether this field is required.
        /// </summary>
        public bool IsRequired;

        /// <summary>
        /// Creates an instance of a field metadata from field info.
        /// </summary>
        /// <param name="memberInfo">The member field info.</param>
        /// <returns>Instance of field metadata.</returns>
        public static FieldMetadata Create(MemberInfo memberInfo)
        {
            FieldAttribute fieldAttribute;
            if (!memberInfo.TryGetAttribute(out fieldAttribute))
                return null;

            var fieldType = fieldAttribute is InputFieldAttribute
                ? FieldType.Input
                : FieldType.Output;

            var returnType = ExtractReturnType(memberInfo);

            var fieldMetadata = new FieldMetadata(memberInfo.Name, fieldAttribute, fieldType, returnType)
            {
                _memberInfo = memberInfo,
            };

            if (fieldType == FieldType.Input && ((InputFieldAttribute)fieldAttribute).IsRequired)
                fieldMetadata.IsRequired = true;

            return fieldMetadata;
        }

        /// <summary>
        /// Creates an instance of an field metadata manually. This is used for testing purposes only!
        /// </summary>
        /// <param name="internalName">The internal name of the field.</param>
        /// <param name="fieldAttribute">The field attribute.</param>
        /// <param name="returnType">The return type of this field.</param>
        /// <returns>Instance of field metadata.</returns>
        public static FieldMetadata Create(string internalName, FieldAttribute fieldAttribute, Type returnType)
        {
            var fieldType = fieldAttribute is InputFieldAttribute
                ? FieldType.Input
                : FieldType.Output;

            return new FieldMetadata(internalName, fieldAttribute, fieldType, returnType);
        }

        /// <summary>
        /// Initializes the field metadata manually.
        /// </summary>
        /// <param name="internalName">The internal name of the field.</param>
        /// <param name="fieldAttribute">The field attribute.</param>
        /// <param name="fieldType">Type of the field.</param>
        /// <param name="returnType">The return type of this field.</param>
        protected FieldMetadata(string internalName, FieldAttribute fieldAttribute, FieldType fieldType, Type returnType)
        {
            Type = fieldType;
            ReturnType = returnType;
            Mode = fieldAttribute.Mode;
            IsCollection = returnType.IsCollectionArrayType();
            InternalName = internalName;
            DisplayName = !string.IsNullOrEmpty(fieldAttribute.Name)
                ? fieldAttribute.Name
                : ObjectNames.NicifyVariableName(InternalName);

            _fieldAttribute = fieldAttribute;
        }

        private static Type ExtractReturnType(MemberInfo memberInfo)
        {
            var propertyInfo = memberInfo as PropertyInfo;
            var fieldInfo = memberInfo as FieldInfo;
            Type returnType = null;

            if (propertyInfo != null)
            {
                returnType = propertyInfo.PropertyType;
            }
            else if (fieldInfo != null)
            {
                returnType = fieldInfo.FieldType;
            }

            return returnType;
        }

        /// <summary>
        /// Gets the value of this field.
        /// </summary>
        /// <param name="step">Step object this field originates from.</param>
        /// <returns>Returns an object representing this value.</returns>
        public object GetValue(Step step)
        {
            _cachedValue = _memberInfo.GetMemberValue(step);
            return _cachedValue;
        }

        /// <summary>
        /// Sets the value of this field.
        /// </summary>
        /// <param name="step">Step object this field originates from.</param>
        /// <param name="newValue">New value of this field.</param>
        public void SetValue(Step step, object newValue)
        {
            _memberInfo.SetMemberValue(step, newValue);
        }

        public override string ToString()
        {
            return Name;
        }

        public override bool Equals(object obj)
        {
            var metadata = obj as FieldMetadata;
            return metadata != null &&
                   EqualityComparer<FieldAttribute>.Default.Equals(_fieldAttribute, metadata._fieldAttribute) &&
                   InternalName == metadata.InternalName &&
                   Name == metadata.Name &&
                   Mode == metadata.Mode &&
                   Tooltip == metadata.Tooltip &&
                   Type == metadata.Type;
        }

        public override int GetHashCode()
        {
            var hashCode = 910191949;
            hashCode = hashCode * -1521134295 + EqualityComparer<FieldAttribute>.Default.GetHashCode(_fieldAttribute);
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(InternalName);
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Name);
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Tooltip);
            hashCode = hashCode * -1521134295 + Type.GetHashCode();
            return hashCode;
        }
    }
}