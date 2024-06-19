using System;
using System.Linq;
using System.Collections.Generic;
using HardCodeLab.RockTomate.Core.Definitions;
using UnityEngine;

namespace HardCodeLab.RockTomate.Core.Data
{
    /// <summary>
    /// Used to store and update the data context such as variables throughout the automation process.
    /// Mainly used by Fields to evaluate their formulas.
    /// JobContext has a one-way reference to its parent which forms into hierarchical references.
    /// </summary>
    [Serializable]
    public class JobContext
    {
        private JobContext parent;

        /// <summary>
        /// Dictionary representing job variables this job context contains
        /// The key is what is used by the formula parser to map it to an actual value.
        /// </summary>
        private readonly Dictionary<string, BaseField> _jobVars = new Dictionary<string, BaseField>();

        /// <summary>
        /// Dictionary representing runtime job variables this job context contains.
        /// These variables are disposed once Job finishes.
        /// </summary>
        private readonly Dictionary<string, BaseField> _runtimeVars = new Dictionary<string, BaseField>();

        /// <summary>
        /// Dictionary representing all bank variables this job context references
        /// The key is what is used by the formula parser to map it to an actual value.
        /// </summary>
        private readonly Dictionary<string, BaseField> _bankVars = new Dictionary<string, BaseField>();

        /// <summary>
        /// Session associated to this context.
        /// </summary>
        public JobSession Session { get; set; }
        
        /// <summary>
        /// The parent JobContext. Session is updated as well.
        /// </summary>
        public JobContext Parent
        {
            get { return parent; }
            set
            {
                // verify that both context instances are different
                if (Equals(value))
                    throw new InvalidOperationException("Current JobContext cannot be parent to itself.");
                
                parent = value;
            }
        }

        /// <summary>
        /// Id of the Job this JobContext is associated with.
        /// </summary>
        public readonly Guid JobId;

        /// <summary>
        /// Returns a new instance of an empty Job Context.
        /// </summary>
        public static JobContext Empty
        {
            get
            {
                return new JobContext(Job.Empty, null);
            }
        }
        
        /// <summary>
        /// Initializes a new instance of the <see cref="JobContext"/> from a Job.
        /// </summary>
        /// <param name="job">The job from which data will be generated.</param>
        /// <param name="session">Session associated with this Job Context.</param>
        public JobContext(Job job, JobSession session)
        {
            JobId = job.Id;
            Session = session;
            GenerateData(job);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="T:HardCodeLab.RockTomate.Core.Data.JobContext" /> class
        /// and makes another JobContext its parent.
        /// The parent's session is automatically assigned.
        /// </summary>
        /// <param name="parent">The parent job context.</param>
        public JobContext(JobContext parent)
        {
            Parent = parent;
            Session = parent.Session;
            JobId = parent.JobId;
        }

        /// <summary>
        /// Generates data from the Job and maps it onto a dictionary.
        /// </summary>
        /// <param name="job">Job from which data will be generated.</param>
        private void GenerateData(Job job)
        {
            // add job variables
            foreach (var variable in job.Variables)
            {
                Add(variable, false);
            }

            // add all variables from variable banks (avoid duplicates)
            foreach (var variablesBankPath in job.ExternalVariableBanks)
            {
                var variableBank = (VariableBank) variablesBankPath.GetValue(this);
                if (variableBank == null)
                    continue;

                Add(variableBank);
            }
        }

        /// <summary>
        /// Gets or sets the <see cref="BaseField"/> with the specified key.
        /// Also searches for the key in the parent job context if there is one.
        /// </summary>
        /// <param name="key">The key of the field</param>
        /// <param name="checkRootVars">If true, built-in variables will be searched as well.</param>
        /// <param name="checkVarBanks">If true, variable banks will be searched as well.</param>
        /// <returns>A field object.</returns>
        public BaseField this[string key, bool checkRootVars = true, bool checkVarBanks = true]
        {
            get
            {
                key = key.Trim('%');

                BaseField field;

                // search in runtime variables of this job context
                if (_runtimeVars.TryGetValue(key, out field))
                    return field;

                // search in variables list of this job context
                if (_jobVars.TryGetValue(key, out field))
                    return field;

                // search variable banks
                if (checkVarBanks && _bankVars.TryGetValue(key, out field))
                    return field;
                
                // search in parent job context if possible
                if (Parent != null && Parent.TryGetField(key, out field, false))
                    return field;

                // search in built-in variables list
                if (checkRootVars && RootVariableDefinitions.RootVariables.TryGetValue(key, out field))
                    return field;

                return null;
            }
            set
            {
                key = key.Trim('%');

                if (_runtimeVars.ContainsKey(key))
                {
                    _runtimeVars[key] = value;
                    return;
                }

                if (_jobVars.ContainsKey(key))
                {
                    _jobVars[key] = value;
                    return;
                }

                if (Parent != null)
                {
                    Parent[key] = value;
                }
            }
        }

        /// <summary>
        /// Tries the get field by a given key.
        /// </summary>
        /// <param name="key">The key of the field.</param>
        /// <param name="field">The result field.</param>
        /// <param name="checkRootVars">If true, built-in variables will be checked as well.</param>
        /// <param name="checkVarBanks">If true, variable banks will be searched as well.</param>
        /// <returns>Returns true if field was found.</returns>
        public bool TryGetField(string key, out BaseField field, bool checkRootVars = true, bool checkVarBanks = true)
        {
            field = this[key, checkRootVars, checkVarBanks];
            return field != null;
        }

        /// <summary>
        /// Checks if a field with specific key exists.
        /// </summary>
        /// <param name="key">Key which will be checked.</param>
        /// <returns>Returns true if field exists.</returns>
        public bool HasField(string key)
        {
            return this[key] != null;
        }

        /// <summary>
        /// Adds a variable to variable bank. If the field of the same name already exists, it will be ignored.
        /// </summary>
        /// <param name="field">The field which represents variable data.</param>
        private void AddToVariableBank(BaseField field)
        {
            if (_bankVars.ContainsKey(field.Name))
                return;

            _bankVars.Add(field.Name, field);
        }

        /// <summary>
        /// Adds all variables from a given variable bank.
        /// </summary>
        /// <param name="variableBank">Variable bank from which to extract variables from.</param>
        public void Add(VariableBank variableBank)
        {
            foreach (var variable in variableBank.Variables)
            {
                AddToVariableBank(variable);
            }
        }

        /// <summary>
        /// Adds a dynamic field to the context. If it already exists, it will be replaced.
        /// </summary>
        /// <typeparam name="T">Value type that field predicate returns.</typeparam>
        /// <param name="name">Name of the field.</param>
        /// <param name="predicate">Predicate that returns a given value.</param>
        public void Add<T>(string name, Func<T> predicate)
        {
            var field = DynamicField<T>.Create(name, predicate);
            Add(field, true);
        }

        /// <summary>
        /// Adds a field to the context. If it already exists, it will be replaced.
        /// </summary>
        /// <typeparam name="T">Value type that field predicate returns.</typeparam>
        /// <param name="name">Name of the field.</param>
        /// <param name="value">Field value.</param>
        public void Add<T>(string name, T value)
        {
            var field = Field<T>.Create(name, value);
            Add(field, true);
        }

        /// <summary>
        /// Adds a new context. If the field of the same name already exists, it will be replaced.
        /// </summary>
        /// <param name="field">The field which represents variable data.</param>
        public void Add(BaseField field)
        {
            Add(field, true);
        }

        /// <summary>
        /// Adds a new field.
        /// </summary>
        /// <param name="field">The field which represents variable data.</param>
        /// <param name="runtimeOnly">If true, the field will be added to runtime list of fields instead unless job vars already has a key.</param>
        private void Add(BaseField field, bool runtimeOnly)
        {
            if (_jobVars.ContainsKey(field.Name))
            {
                _jobVars[field.Name] = field;
            }
            else
            {
                if (runtimeOnly)
                {
                    _runtimeVars.Add(field.Name, field);
                }
                else
                {
                    _jobVars.Add(field.Name, field);
                }
            }
        }

        /// <summary>
        /// Disposes of all runtime data.
        /// </summary>
        public void DisposeRuntimeData()
        {
            foreach (var runtimeField in _runtimeVars.Values)
            {
                runtimeField.Dispose();
            }

            _runtimeVars.Clear();
        }

        protected bool Equals(JobContext other)
        {
            if (!Equals(Parent, other.Parent))
                return false;

            if (!JobId.Equals(other.JobId))
                return false;

            if (!_jobVars.SequenceEqual(other._jobVars))
                return false;

            if (!Equals(_jobVars, other._jobVars))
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

            return Equals((JobContext) obj);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                var hashCode = (Parent != null ? Parent.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ JobId.GetHashCode();
                hashCode = (hashCode * 397) ^ (_jobVars != null ? _jobVars.GetHashCode() : 0);
                return hashCode;
            }
        }
    }
}