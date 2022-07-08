using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using HardCodeLab.RockTomate.Core.Enums;
using HardCodeLab.RockTomate.Core.Logging;
using HardCodeLab.RockTomate.Core.Helpers;
using HardCodeLab.RockTomate.Core.Metadata;
using HardCodeLab.RockTomate.Core.Extensions;
using HardCodeLab.RockTomate.Core.Definitions;
using HardCodeLab.RockTomate.Core.Preferences;

namespace HardCodeLab.RockTomate.Core.Data
{
    /// <summary>
    /// Used to store and evaluate the formula into resultant input.
    /// </summary>
    [Serializable]
    public class Formula
    {
        /// <summary>
        /// Stores the raw input of the target type.
        /// </summary>
        [SerializeField]
        private string _targetTypeName;

        /// <summary>
        /// The target type this formula will try evaluate to.
        /// </summary>
        [SerializeField]
        private Type _targetType;

        /// <summary>
        /// If true, this indicates that this formula is being used.
        /// </summary>
        public bool Enabled;

        /// <summary>
        /// Formula content.
        /// </summary>
        public string Content;

        /// <summary>
        /// The target type this formula will try evaluate to.
        /// </summary>
        public Type TargetType
        {
            get
            {
                if (_targetType == null)
                    _targetType = Type.GetType(_targetTypeName);

                return _targetType;
            }
            set
            {
                _targetTypeName = value.FullName;
                _targetType = value;
            }
        }

        /// <summary>
        /// Checks if <seealso cref="TargetType"/> is either an Array or a Collection type.
        /// </summary>
        /// <input>
        ///   <c>true</c> if this instance is target type collection; otherwise, <c>false</c>.
        /// </input>
        public bool IsTargetTypeCollection
        {
            get { return TargetType.IsCollectionArrayType(); }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Formula"/> class.
        /// </summary>
        /// <param name="fieldMetadata">BaseField Metadata from which to create a formula.</param>
        /// <returns>New instance of <see cref="Formula"/></returns>
        public static Formula Create(FieldMetadata fieldMetadata)
        {
            return new Formula(fieldMetadata.ReturnType);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Formula"/> class.
        /// </summary>
        /// <typeparam name="T">Type this formula will evaluate to.</typeparam>
        /// <param name="content">The formula content.</param>
        /// <returns>New instance of <see cref="Formula"/></returns>
        public static Formula Create<T>(string content = "")
        {
            return new Formula(typeof(T), content);
        }

        public static Formula Create(Type targetType, string content = "")
        {
            return new Formula(targetType, content);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Formula"/> class.
        /// </summary>
        /// <param name="targetType">The target type this formula will try evaluate to.</param>
        /// <param name="content">Formula content.</param>
        protected Formula(Type targetType, string content = "")
        {
            Enabled = RTPreferences.Data.FormulasEnabledByDefault;
            Content = content;
            TargetType = targetType;
        }

        /// <summary>
        /// Tries to evaluates the formula into target type.
        /// </summary>
        /// <param name="result">Outputs an evaluated result.</param>
        /// <param name="context">The data context of a current job which will be used to evaluate the formula symbols.</param>
        /// <returns>True if evaluation was a success. False if evaluation was a failure.</returns>
        public bool TryEvaluate(out object result, JobContext context)
        {
            try
            {
                if (!Enabled)
                {
                    RockLog.WriteLine(LogTier.Warning, string.Format("Won't evaluate a formula for field \"{0}\" because it's not enabled.", TargetType));
                    result = null;
                    return false;
                }

                var rawValues = RegexDefinitions.InterpolationRegex.Split(Content.Trim());
                var resolvedRawValues = new List<object>();

                foreach (var rawValue in rawValues)
                {
                    object resolvedRawValue;
                    var hasMacro = RegexDefinitions.MacroMethodRegex.IsMatch(rawValue);

                    if (hasMacro)
                    {
                        // try running all macros in the formula
                        if (!MacroHelpers.TryRunMacro(context, FieldType.Input, rawValue, true, out resolvedRawValue))
                        {
                            result = null;
                            RockLog.WriteLine(LogTier.Error, string.Format("Failed to run macro for field \"{0}\". Macro contents \"{1}\"",
                                TargetType, rawValue)
                            );
                            return false;
                        }
                    }
                    else
                    {
                        // if formula doesn't contain macros, check if it contains a variable
                        resolvedRawValue = MacroHelpers.ResolveVariables(context, rawValue);
                    }

                    resolvedRawValues.Add(resolvedRawValue);
                }

                object resultObject;

                // if there are more than 1 resolved raw values, that means we're dealing with an interpolated string
                // interpolated strings are combined into one before conversion process
                if (resolvedRawValues.Count > 1)
                {
                    var stringBuilder = new StringBuilder();

                    foreach (var obj in resolvedRawValues)
                    {
                        stringBuilder.Append(obj);
                    }

                    resultObject = stringBuilder.ToString();
                }
                else
                {
                    resultObject = resolvedRawValues[0];
                }

                // try to convert resolved object
                if (!TypeHelpers.TryConvertObject(resultObject, TargetType, out result))
                {
                    RockLog.WriteLine(LogTier.Error, string.Format("Couldn't convert from \"{0}\" to \"{1}\"",
                        resultObject.GetType().FullName, TargetType.FullName));

                    result = null;
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                RockLog.WriteLine(LogTier.Error, string.Format("Exception was thrown while trying to evaluate \"{0}\"", Content));
                RockLog.LogException(ex);
                result = null;
                return false;
            }
        }

        protected bool Equals(Formula other)
        {
            if (Enabled != other.Enabled)
                return false;

            if (!string.Equals(Content, other.Content))
                return false;

            if (TargetType != other.TargetType)
                return false;

            return true;
        }

        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj))
                return false;

            if (ReferenceEquals(this, obj))
                return true;

            if (obj.GetType() != GetType())
                return false;

            return Equals((Formula)obj);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                var hashCode = (_targetTypeName != null ? _targetTypeName.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ (_targetType != null ? _targetType.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ Enabled.GetHashCode();
                hashCode = (hashCode * 397) ^ (Content != null ? Content.GetHashCode() : 0);
                return hashCode;
            }
        }
    }
}