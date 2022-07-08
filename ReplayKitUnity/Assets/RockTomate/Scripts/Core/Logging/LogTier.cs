namespace HardCodeLab.RockTomate.Core.Logging
{
    /// <summary>
    /// Specifies different types of log messages.
    /// </summary>
    public enum LogTier
    {
        /// <summary>
        /// The log is an error
        /// </summary>
        Error,
        
        /// <summary>
        /// The log is a warning
        /// </summary>
        Warning,

        /// <summary>
        /// The log is a debug message
        /// </summary>
        Info,
    }
}