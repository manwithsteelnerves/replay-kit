using System;
using HardCodeLab.RockTomate.Core.Attributes;
using HardCodeLab.RockTomate.Core.Enums;

namespace HardCodeLab.RockTomate.Core.Data
{
    [Serializable]
    [Title("Boolean")]
    public class BoolCondition : Condition<bool>
    {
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