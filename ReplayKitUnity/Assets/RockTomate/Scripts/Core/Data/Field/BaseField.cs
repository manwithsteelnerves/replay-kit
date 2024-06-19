using System;
using UnityEngine;
using UnityEngine.Serialization;
using HardCodeLab.RockTomate.Core.Helpers;

namespace HardCodeLab.RockTomate.Core.Data
{
    /// <summary>
    /// Super-class for storing BaseField
    /// </summary>
    [Serializable]
    public abstract class BaseField : IDisposable
    {
        /// <summary>
        /// Stores the raw input of the target type.
        /// </summary>
        [SerializeField]
        private string _returnTypeName;
        
        /// <summary>
        /// Return type of this field (this is used for display purposes only).
        /// </summary>
        [SerializeField]
        [FormerlySerializedAs("ReturnType")] 
        private Type _returnType;
        
        /// <summary>
        /// The Id of this field.
        /// </summary>
        public readonly Guid Id = Guid.NewGuid();

        /// <summary>
        /// Name of the field.
        /// </summary>
        public string Name;

        /// <summary>
        /// The target type this formula will try evaluate to.
        /// </summary>
        public Type ReturnType
        {
            get
            {
                if (_returnType == null)
                    _returnType = Type.GetType(_returnTypeName);

                return _returnType;
            }
            set
            {
                _returnTypeName = value.FullName;
                _returnType = value;
            }
        }

        /// <summary>
        /// Whether or not this field is persistent.
        /// This field is used only for variables only.
        /// </summary>
        public bool IsPersistent = false;

        /// <summary>
        /// If true, this field cannot be modified.
        /// </summary>
        public bool IsReadOnly = false;

        /// <summary>
        /// Formula which will be used unless otherwise specified.
        /// </summary>
        public Formula Formula;

        /// <summary>
        /// If true, the formula will be used to evaluate the value of this field.
        /// </summary>
        public bool UseFormula
        {
            get
            {
                return Formula != null && Formula.Enabled;
            }
            set
            {
                if (Formula == null)
                    return;

                Formula.Enabled = value;
            }
        }

        /// <summary>
        /// Gets the value of the field. Returns an evaluated formula if formula is enabled.
        /// </summary>
        /// <param name="context">The job context which would assist the evaluation of the formula.</param>
        /// <returns>Object representing a value of a field.</returns>
        public abstract object GetValue(JobContext context = null);

        /// <summary>
        /// Sets the value of the field if it's not a formula.
        /// </summary>
        /// <param name="newValue">The new value of the field.</param>
        public abstract void SetValue(object newValue);

        /// <summary>
        /// Called when this field is getting disposed.
        /// </summary>
        protected virtual void OnDispose() { }

        /// <inheritdoc />
        public override string ToString()
        {
            if (Formula.Enabled)
                return Formula.Content;

            var value = GetValue();

            return value != null 
                ? value.ToString() 
                : "NULL";
        }

        /// <summary>
        /// Called when a copy of this Step is required to be made.
        /// </summary>
        /// <returns>Copy of a step instance.</returns>
        public BaseField CreateCopy()
        {
            return SerializationHelpers.CreateCopy(this);
        }
        
        protected bool Equals(BaseField other)
        {
            if (Id != other.Id)
                return false;

            if (!string.Equals(Name, other.Name))
                return false;

            if (IsReadOnly != other.IsReadOnly)
                return false;

            if (ReturnType != other.ReturnType)
                return false;

            if (!Equals(Formula, other.Formula))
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

            return Equals((BaseField)obj);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                var hashCode = (Name != null ? Name.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ IsReadOnly.GetHashCode();
                hashCode = (hashCode * 397) ^ (Formula != null ? Formula.GetHashCode() : 0);
                return hashCode;
            }
        }

        public void Dispose()
        {
            OnDispose();
            GC.SuppressFinalize(this);
        }
    }
}