using System;
using System.ComponentModel;
using HardCodeLab.RockTomate.Core.Enums;
using HardCodeLab.RockTomate.Core.Helpers;
using HardCodeLab.RockTomate.Core.Logging;

namespace HardCodeLab.RockTomate.Core.Data
{
    /// <summary>
    /// Superclass for evaluating conditions.
    /// </summary>
    [Serializable]
    public abstract class Condition
    {
        /// <summary>
        /// Specifies the operator which will be used to evaluate this condition.
        /// </summary>
        public OperatorType OperatorType = OperatorType.Equal;

        /// <summary>
        /// Specifies the operations which are not allowed for this condition.
        /// Null means that all operators are allowed.
        /// Mainly used by BoolCondition in editor to disallow unnecessary operators
        /// </summary>
        public virtual OperatorType? ForbiddenOperators
        {
            get { return null; }
        }

        /// <summary>
        /// Field representing a first value.
        /// </summary>
        public BaseField ValueField1;

        /// <summary>
        /// Field representing a second value.
        /// </summary>
        public BaseField ValueField2;

        /// <summary>
        /// Specifies the behaviour of the fields.
        /// </summary>
        public FieldMode FieldsMode = FieldMode.Default;

        /// <summary>
        /// Evaluates this condition by comparing two values.
        /// </summary>
        /// <param name="context"></param>
        /// <returns>Returns true if the condition is true or false if the condition is false.</returns>
        public abstract bool Evaluate(JobContext context);

        /// <inheritdoc />
        public override string ToString()
        {
            return string.Format("'{0}' {1} '{2}'", ValueField1, OperatorType.ToString().SplitCamelCase(), ValueField2);
        }
    }

    /// <inheritdoc />
    /// <summary>
    /// Used to determine the condition by comparing two T values.
    /// </summary>
    /// <typeparam name="T">Value type that will be compared</typeparam>
    [Serializable]
    public class Condition<T> : Condition
        where T : IComparable
    {
        public Condition()
        {
            var useFormula = FieldsMode == FieldMode.FormulaOnly;

            ValueField1 = Field<T>.Create("ValueField1", default(T), useFormula);
            ValueField2 = Field<T>.Create("ValueField2", default(T), useFormula);
        }

        /// <inheritdoc />
        /// <summary>
        /// Evaluates this condition.
        /// </summary>
        /// <param name="context"></param>
        /// <returns>Returns true if the condition is true or false if the condition is false.</returns>
        /// <exception cref="T:System.Exception"></exception>
        public override bool Evaluate(JobContext context)
        {
            var value1 = (T)ValueField1.GetValue(context);
            var value2 = (T)ValueField2.GetValue(context);

            switch (OperatorType)
            {
                case OperatorType.Equal:

                    return value1.Equals(value2);

                case OperatorType.NotEqual:

                    return !value1.Equals(value2);

                case OperatorType.LessThan:

                    return value1.CompareTo(value2) < 0;

                case OperatorType.BiggerThan:

                    return value1.CompareTo(value2) > 0;

                case OperatorType.LessOrEqual:

                    return value1.CompareTo(value2) <= 0;

                case OperatorType.BiggerOrEqual:

                    return value1.CompareTo(value2) >= 0;

                default:
                    throw RockLog.LogException(new InvalidEnumArgumentException());
            }
        }
    }
}