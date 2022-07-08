using System;
using HardCodeLab.RockTomate.Core.Enums;

namespace HardCodeLab.RockTomate.Core.Data
{
    public class CustomCondition : Condition
    {
        public CustomCondition()
        {
            FieldsMode = FieldMode.FormulaOnly;

            ValueField1 = Field<object>.Create("ValueField1", default(object));
            ValueField2 = Field<object>.Create("ValueField2", default(object));
        }

        /// <inheritdoc />
        public override bool Evaluate(JobContext context)
        {
            var value1 = (string)ValueField1.GetValue(context);
            var value2 = (string)ValueField2.GetValue(context);

            switch (OperatorType)
            {
                case OperatorType.Equal:
                    return value1 == value2;

                case OperatorType.NotEqual:
                    return value1 != value2;

                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        /// <inheritdoc />
        public override OperatorType? ForbiddenOperators
        {
            get
            {
                return OperatorType.LessOrEqual |
                       OperatorType.BiggerOrEqual |
                       OperatorType.BiggerThan |
                       OperatorType.LessThan;
            }
        }
    }
}