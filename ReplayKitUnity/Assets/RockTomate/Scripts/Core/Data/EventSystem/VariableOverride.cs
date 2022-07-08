using System;
using UnityEngine;
using HardCodeLab.RockTomate.Core.Extensions;

namespace HardCodeLab.RockTomate.Core.Data
{
    /// <summary>
    /// Stores data on variable overriding.
    /// </summary>
    [Serializable]
    public class VariableOverride
    {
        [SerializeField]
        private bool _isCustom = false;
        
        /// <summary>
        /// Name of the variable parameter value will be overriden.
        /// </summary>
        public string VariableName;

        /// <summary>
        /// Field that will resolve a new variable name.
        /// </summary>
        public BaseField ValueField;

        /// <summary>
        /// Whether this variable overrides a custom variable.
        /// </summary>
        public bool IsCustom
        {
            get { return _isCustom; }
            set
            {
                _isCustom = value;
                ValueField.UseFormula = value;
            }
        }
        
        /// <summary>
        /// Returns whether this variable mapping can be mapped to.
        /// </summary>
        public bool IsOverridable
        {
            get { return !VariableName.IsNullOrWhiteSpace(); }
        }

        private VariableOverride(BaseField variableField, bool isCustom)
        {
            VariableName = variableField.Name;
            ValueField = variableField;
            IsCustom = isCustom;
        }

        public static VariableOverride Create(string variableName, Type type, bool isCustom = false)
        {
            return Create(variableName, type.MakeDefaultValue(), type, isCustom);
        }

        public static VariableOverride Create(string variableName, object value, Type type, bool isCustom = false)
        {
            return new VariableOverride(Field<object>.Create(variableName, value, type), isCustom);
        }
        
        /// <summary>
        /// Try to override a job variable.
        /// </summary>
        /// <param name="intermediateJobContext">Job context where intermediate variables exist.</param>
        /// <param name="jobContext">Job context where variable exists.</param>
        /// <returns>Returns true if variable overriding was successful.</returns>
        public bool TryOverrideVariable(JobContext intermediateJobContext, JobContext jobContext)
        {
            if (!IsOverridable)
                return false;
            
            var newValue = ValueField.GetValue(intermediateJobContext);
            
            // create a new field if it doesn't already exist
            BaseField targetField;
            if (!jobContext.TryGetField(VariableName, out targetField))
            {
                targetField = Field<object>.Create(VariableName, newValue);
                jobContext.Add(targetField);
            }

            targetField.SetValue(newValue);
            
            return true;
        }
    }
}