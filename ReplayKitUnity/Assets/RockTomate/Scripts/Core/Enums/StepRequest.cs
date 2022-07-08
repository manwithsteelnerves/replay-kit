namespace HardCodeLab.RockTomate.Core.Enums
{
    /// <summary>
    /// Specifies the request a finished step may have.
    /// </summary>
    public enum StepRequest
    {
        /// <summary>
        /// There was no request. Job session will just move on to the next step.
        /// </summary>
        None,

        /// <summary>
        /// Exit the current scope unless it's a root scope.
        /// </summary>
        ExitScope,

        /// <summary>
        /// Go back to the parent of the scope.
        /// </summary>
        RootScope,

        /// <summary>
        /// Jumps over then next step.
        /// </summary>
        SkipNext,

        /// <summary>
        /// Job is completely terminated.
        /// </summary>
        TerminateJob,

        /// <summary>
        /// Pause the Job.
        /// </summary>
        Pause,
    }
}