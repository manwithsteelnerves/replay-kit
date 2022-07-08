using System;
using System.Linq;
using System.Collections.Generic;
using HardCodeLab.RockTomate.Core.Enums;
using HardCodeLab.RockTomate.Core.Logging;

namespace HardCodeLab.RockTomate.Core.Data
{
    /// <summary>
    /// Used to store all conditions.
    /// </summary>
    [Serializable]
    public class ConditionCollection
    {
        /// <summary>
        /// All conditions of this collection
        /// </summary>
        public List<Condition> Conditions = new List<Condition>();

        /// <summary>
        /// Joining logical operator type for all conditions
        /// </summary>
        public LogicalOperatorType JoiningOperatorType = LogicalOperatorType.And;

        /// <summary>
        /// Returns true if this condition collection has no conditions.
        /// </summary>
        public bool IsEmpty
        {
            get { return Conditions.Count == 0; }
        }
        
        /// <summary>
        /// Evaluates all conditions and returns the final value.
        /// </summary>
        /// <returns>Returns true if all conditions are true. Returns false if one or more conditions return false.</returns>
        public bool EvaluateAll(JobContext context)
        {
            // if there are no conditions to check then return true
            if (IsEmpty)
                return true;

            // evaluate the first condition
            var result = Conditions[0].Evaluate(context);

            // if the joining operation is && and the first result is false, then assume that whole condition is false
            if (!result && JoiningOperatorType == LogicalOperatorType.And)
                return false;

            for (var i = 1; i < Conditions.Count; i++)
            {
                var condition = Conditions[i];
                switch (JoiningOperatorType)
                {
                    case LogicalOperatorType.And:

                        result &= condition.Evaluate(context);

                        // if we have at least one false condition, then there's no reason to evaluate the rest
                        if (!result)
                            return false;

                        break;

                    case LogicalOperatorType.Or:
                        result |= condition.Evaluate(context);
                        break;

                    case LogicalOperatorType.Xor:
                        result ^= condition.Evaluate(context);
                        break;
                    
                    default:
                        RockLog.LogException(new ArgumentOutOfRangeException("JoiningOperatorType"));
                        break;
                }
            }

            return result;
        }

        public override string ToString()
        {
            if (IsEmpty)
                return string.Empty;

            var joiningOperator = JoiningOperatorType.ToString().ToUpper();
            return Conditions.
                Select(x => x.ToString()).
                Aggregate((a, b) => string.Format("{0} {1} {2}", a, joiningOperator, b));
        }
    }
}