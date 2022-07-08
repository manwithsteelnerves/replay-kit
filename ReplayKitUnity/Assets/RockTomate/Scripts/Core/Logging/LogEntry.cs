using System;

namespace HardCodeLab.RockTomate.Core.Logging
{
    /// <summary>
    /// Stores a log message info such time time, contents etc.
    /// </summary>
    public struct LogEntry
    {
        /// <summary>
        /// Time when this log message was constructed
        /// </summary>
        public readonly DateTime TimeCreated;

        /// <summary>
        /// Type of the log message
        /// </summary>
        public readonly LogTier Type;

        /// <summary>
        /// Actual log message contents
        /// </summary>
        public readonly string Content;

        /// <summary>
        /// Creates a log message
        /// </summary>
        /// <param name="type">Type of message this log is.</param>
        /// <param name="content">Actual message.</param>
        /// <returns>New instance of log message.</returns>
        public static LogEntry Create(LogTier type, string content)
        {
            return new LogEntry(type, content);
        }

        private LogEntry(LogTier type, string content)
        {
            Type = type;
            Content = content;
            TimeCreated = DateTime.Now;
        }

        /// <summary>
        /// Gets an empty LogMessage instance.
        /// </summary>
        /// <returns>A new log message instance.</returns>
        public static LogEntry Empty
        {
            get { return new LogEntry(LogTier.Info, string.Empty); }
        }

        /// <inheritdoc />
        public override string ToString()
        {
            return string.Format("{0:dd/MM/yyyy HH:mm:ss.fff} | {1,-9} | {2}", TimeCreated, Type.ToString().ToUpper(), Content);
        }
    }
}