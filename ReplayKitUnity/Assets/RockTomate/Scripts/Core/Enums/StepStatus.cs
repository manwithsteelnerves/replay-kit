namespace HardCodeLab.RockTomate.Core.Enums
{
    /// <summary>
    /// States a Step can have.
    /// </summary>
    public enum StepStatus
    {
        /// <summary>
        /// Step has not been executed yet.
        /// </summary>
        None,

        /// <summary>
        /// Step is preparing (e.g. formulas are being evaluated)
        /// </summary>
        Preparing,

        /// <summary>
        /// Step is in the middle of being executed.
        /// </summary>
        Running,

        /// <summary>
        /// Step finished executing with success.
        /// </summary>
        Success,

        /// <summary>
        /// Step failed before or in the middle of execution.
        /// </summary>
        Failed,

        /// <summary>
        /// Step was skipped.
        /// </summary>
        Skipped,

        /// <summary>
        /// Step has been interrupted.
        /// </summary>
        Cancelled,
        
        /// <summary>
        /// Step state is unknown. Normally caused by an error.
        /// </summary>
        Unknown,
    }
}