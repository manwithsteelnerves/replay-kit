using System;
using HardCodeLab.RockTomate.Core.Enums;

namespace HardCodeLab.RockTomate.Core.Data
{
    public class StringCondition : Condition
    {
        public StringCondition()
        {
            ValueField1 = Field<string>.Create("ValueField1", string.Empty);
            ValueField2 = Field<string>.Create("ValueField2", string.Empty);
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