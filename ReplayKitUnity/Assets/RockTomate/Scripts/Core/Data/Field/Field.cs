using System;
using System.Reflection;
using System.Globalization;
using System.Collections.Generic;
using HardCodeLab.RockTomate.Core.Helpers;
using UnityEngine;
using HardCodeLab.RockTomate.Core.Logging;

namespace HardCodeLab.RockTomate.Core.Data
{
    /// <summary>
    /// Responsible for storing a value
    /// </summary>
    /// <typeparam name="T">Type this field represents.</typeparam>
    [Serializable]
    public class Field<T> : BaseField, IDisposable
    {
        /// <summary>
        /// Value of the field
        /// </summary>
        [SerializeField]
        private T _value;

        private Field(string name, T value, bool useFormula = false, bool isReadOnly = false)
        {
            Name = name.Trim('%');
            Formula = Formula.Create<T>();
            ReturnType = typeof(T);
            UseFormula = useFormula;
            IsReadOnly = isReadOnly;
            _value = value;
        }

        /// <summary>
        /// Creates an instance of a BaseField.
        /// </summary>
        /// <typeparam name="TField">The type of the field.</typeparam>
        /// <param name="name">The name of the field.</param>
        /// <param name="value">The initial value of the field.</param>
        /// <param name="useFormula">If true, this field formula will be evaluated for its value.</param>
        /// <param name="isReadOnly">If true, this field cannot be changed after set in ctor or evaluated by formula.</param>
        /// <returns>Returns an instance of a field.</returns>
        public static BaseField Create<TField>(string name, TField value, bool useFormula = false, bool isReadOnly = false)
        {
            return new Field<TField>(name, value, useFormula, isReadOnly);
        }

        public static BaseField Create(string name, object value, Type returnType, bool useFormula = false, bool isReadOnly = false)
        {
            var emptyFieldType = typeof(Field<>);
            var fieldType = emptyFieldType.MakeGenericType(returnType);
            var fieldInstance = (BaseField) Activator.CreateInstance(fieldType, BindingFlags.Instance | BindingFlags.NonPublic, null,
                new[] {name, value, useFormula, isReadOnly},
                CultureInfo.CurrentCulture);

            return fieldInstance;
        }

        /// <summary>
        /// Creates an instance of a BaseField.
        /// </summary>
        /// <typeparam name="TField">The type of the field.</typeparam>
        /// <param name="name">The name of the field.</param>
        /// <param name="func">Delegate which will resolve a value of the field.</param>
        /// <param name="useFormula">If true, this field formula will be evaluated for its value.</param>
        /// <param name="isReadOnly">If true, this field cannot be changed after set in ctor or evaluated by formula.</param>
        /// <returns>Returns an instance of a field.</returns>
        public static BaseField Create<TField>(string name, Func<TField> func, bool useFormula = false, bool isReadOnly = false)
        {
            var value = func.Invoke();
            return Create(name, value, useFormula, isReadOnly);
        }

        /// <inheritdoc />
        /// <summary>
        /// Gets the value of the field. Returns an evaluated formula if formula is enabled.
        /// </summary>
        /// <param name="context">The job context which would assist the evaluation of the formula.</param>
        /// <returns>
        /// Object representing a value of a field.
        /// </returns>
        public override object GetValue(JobContext context = null)
        {
            if (UseFormula && Formula.Enabled && context != null)
                _value = Evaluate(context);

            return _value;
        }

        /// <inheritdoc />
        /// <summary>
        /// Sets the value of the field. UseFormula will be set to false.
        /// </summary>
        /// <param name="newValue">The new value of the field.</param>
        public override void SetValue(object newValue)
        {
            if (IsReadOnly)
            {
                RockLog.WriteLine(LogTier.Error, string.Format("Unable to change value of field '{0}' because it's read-only.", Name));
                return;
            }

            object newConvertedValue;
            if (!TypeHelpers.TryConvertObject(newValue, ReturnType, out newConvertedValue))
            {
                RockLog.WriteLine(LogTier.Error,
                    string.Format("Couldn't update value of field '{0}' because conversion between types \"{1}\" and \"{2}\" failed.",
                        Name, newValue.GetType().FullName, ReturnType.FullName)
                );
                return;
            }

            _value = (T) newConvertedValue;

            UseFormula = false;
        }

        /// <summary>
        /// Evaluates the formula into a value.
        /// </summary>
        /// <param name="context">The job context which would assist the evaluation of the formula.</param>
        /// <returns>Returns an evaluated value.</returns>
        protected virtual T Evaluate(JobContext context)
        {
            object val;
            if (!Formula.TryEvaluate(out val, context))
                return default(T);

            return (T) val;
        }

        protected bool Equals(Field<T> other)
        {
            if (!base.Equals(other))
                return false;

            if (!EqualityComparer<T>.Default.Equals(_value, other._value))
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

            return Equals((Field<T>) obj);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                return (base.GetHashCode() * 397) ^ EqualityComparer<T>.Default.GetHashCode(_value);
            }
        }

        protected override void OnDispose()
        {
            if (_value is IDisposable)
                ((IDisposable)_value).Dispose();

            _value = default(T);
        }
    }
}