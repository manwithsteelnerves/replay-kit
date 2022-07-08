using System;

namespace HardCodeLab.RockTomate.Core.Enums
{
    /// <summary>
    /// Operator types
    /// </summary>
    [Flags]
    public enum OperatorType
    {
        /// <summary>
        /// ==
        /// </summary>
        Equal = 0,

        /// <summary>
        /// !=
        /// </summary>
        NotEqual = 1,

        /// <summary>
        /// &lt;
        /// </summary>
        LessThan = 2,

        /// <summary>
        /// &gt;
        /// </summary>
        BiggerThan = 4,

        /// <summary>
        /// &lt;=
        /// </summary>
        LessOrEqual = 8,

        /// <summary>
        /// &gt;=
        /// </summary>
        BiggerOrEqual = 16,
    }
}