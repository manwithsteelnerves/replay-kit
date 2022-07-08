using System;
using System.IO;
using System.Text;
using System.Diagnostics;
using System.Collections.Generic;
using UnityEngine;
using Debug = UnityEngine.Debug;
using HardCodeLab.RockTomate.Core.Steps;
using HardCodeLab.RockTomate.Core.Helpers;
using HardCodeLab.RockTomate.Core.Definitions;

namespace HardCodeLab.RockTomate.Core.Logging
{
    public delegate void FlushEvent(string filePath);

    public delegate void LogEvent(LogEntry entry);

    /// <summary>
    /// RockTomate's dedicated logging system.
    /// </summary>
    [DebuggerStepThrough]
    public static class RockLog
    {
        /// <summary>
        /// The current index of the logger
        /// </summary>
        private static int _currentLogIndex;

        /// <summary>
        /// Maximum size of logs that are kept in the memory before it gets flushed into file.
        /// </summary>
        private const int MaxLogSize = 64;

        /// <summary>
        /// Name of the log file name.
        /// </summary>
        private const string LogFileName = "logs";

        /// <summary>
        /// Stores log message that hasn't been flushed yet.
        /// </summary>
        private static readonly string[] Logs = new string[MaxLogSize];

        /// <summary>
        /// A line separator used when inserting a line in logs.
        /// </summary>
        private static readonly string LineSeparator = new string('=', 100);

        /// <summary>
        /// Default stack trace log options for all log types.
        /// </summary>
        private static readonly Dictionary<LogType, StackTraceLogType> _defaultStackTraceLogs
            = new Dictionary<LogType, StackTraceLogType>();

        /// <summary>
        /// Whether or not to always log messages to Unity console.
        /// </summary>
        public static bool AlwaysLogToConsole = false;
        
        /// <summary>
        /// Invoked when message has been logged but not flushed.
        /// </summary>
        public static event LogEvent MessageLogged;

        /// <summary>
        /// Invoked when logs have been flushed to a text file.
        /// </summary>
        public static event FlushEvent LogsFlushed;

        /// <summary>
        /// File path to a log file that stores all flushed messages.
        /// </summary>
        public static readonly string LogFilePath
            = PathHelpers.Combine(RockTomateDefinitions.DirInfo.LogsDirectoryPath, string.Format("{0}.txt", LogFileName));

        /// <summary>
        /// Inserts a line in logs. Useful for splitting data
        /// </summary>
        public static void InsertLine()
        {
            WriteLine(LogEntry.Create(LogTier.Info, LineSeparator), false);
        }

        /// <summary>
        /// Logs an exception.
        /// </summary>
        /// <param name="exception">Exception that will be logged.</param>
        public static Exception LogException(Exception exception)
        {
            var messageContent = string.Format("EXCEPTION THROWN: {0}", exception.Message);
            WriteLine(LogTier.Error, messageContent, true);
            return exception;
        }

        /// <summary>
        /// Logs an exception.
        /// </summary>
        /// <param name="step">Step which will be referenced.</param>
        /// <param name="exception">Exception that will be logged.</param>
        public static void LogException(Step step, Exception exception)
        {
            var messageContent = string.Format("Step \"{0}\" at ROW {1}: EXCEPTION THROWN {2}",
                step.StepMetadata.Name, step.StepNumber, exception.Message);
            WriteLine(LogTier.Error, messageContent, true);
        }

        /// <summary>
        /// Writes message to a logger.
        /// If the max size has been exceeded contents will automatically be flushed to a text file.
        /// </summary>
        /// <param name="step">Step which will be referenced.</param>
        /// <param name="logType">Type of the log message.</param>
        /// <param name="message">Contents of the message.</param>
        public static void WriteLine(Step step, LogTier logType, string message)
        {
            message = string.Format("Step \"{0}\" at ROW {1}: {2}", step.StepMetadata.Name, step.StepNumber, message);
            WriteLine(logType, message);
        }

        /// <summary>
        /// Writes message to a logger.
        /// If the max size has been exceeded contents will automatically be flushed to a text file.
        /// </summary>
        /// <param name="step">Step which will be referenced.</param>
        /// <param name="logType">Type of the log message.</param>
        /// <param name="message">Contents of the message.</param>
        /// <param name="highlight">If true, this message log will be surrounded by lines</param>
        public static void WriteLine(Step step, LogTier logType, string message, bool highlight)
        {
            message = string.Format("Step \"{0}\" at row {1}: {2}", step.StepMetadata.Name, step.StepNumber, message);
            WriteLine(logType, message, highlight);
        }

        /// <summary>
        /// Writes message to a logger.
        /// If the max size has been exceeded contents will automatically be flushed to a text file.
        /// </summary>
        /// <param name="logType">Type of the log message.</param>
        /// <param name="message">Contents of the message.</param>
        /// <param name="highlight">If true, this message log will be surrounded by lines</param>
        public static void WriteLine(LogTier logType, string message, bool highlight)
        {
            if (highlight)
                InsertLine();

            WriteLine(logType, message);

            if (highlight)
                InsertLine();
        }

        /// <summary>
        /// Writes message to a logger of type <see cref="LogTier.Info"/>.
        /// If the max size has been exceeded contents will automatically be flushed to a text file.
        /// </summary>
        /// <param name="message">Contents of the message.</param>
        public static void WriteLine(string message)
        {
            WriteLine(LogTier.Info, message);
        }
        
        /// <summary>
        /// Writes message to a logger.
        /// If the max size has been exceeded contents will automatically be flushed to a text file.
        /// </summary>
        /// <param name="logType">Type of the log message.</param>
        /// <param name="message">Contents of the message.</param>
        public static void WriteLine(LogTier logType, string message)
        {
            var logMessage = LogEntry.Create(logType, message);
            WriteLine(logMessage, true);
        }

        /// <summary>
        /// Writes text to a log file.
        /// If the max size has been exceeded contents will automatically be flushed to a text file.
        /// </summary>
        /// <param name="entry">Contents of the message.</param>
        /// <param name="notify">Whether <see cref="OnMessageLogged"/> should be invoked.</param>
        internal static void WriteLine(LogEntry entry, bool notify)
        {
            Logs[_currentLogIndex] = entry.ToString();

            // always print to console if Unity is running in batch mode
            if (RockTomateDefinitions.General.IsBatchMode)
            {
                DisableStackTracingLog();
                Debug.LogFormat("[{0}][{1}] {2}", RockTomateDefinitions.General.AssetName.ToUpper(), entry.Type, entry.Content);
                RestoreStackTracingLog();
            }

            if (AlwaysLogToConsole)
                Debug.Log(entry);
            
            if (notify)
                OnMessageLogged(entry);

            if (_currentLogIndex >= MaxLogSize - 1)
            {
                FlushLogs();
                return;
            }

            _currentLogIndex++;
        }

        /// <summary>
        /// Deletes logs file.
        /// </summary>
        public static void Clear()
        {
            if (!File.Exists(LogFilePath))
                return;

            File.Delete(LogFilePath);
        }

        /// <summary>
        /// Writes pending log messages to a text file if any.
        /// </summary>
        public static void FlushLogs()
        {
            if (_currentLogIndex == 0)
                return;

            using (var stream = new StreamWriter(LogFilePath, true, Encoding.UTF8))
            {
                for (var i = 0; i <= _currentLogIndex; i++)
                {
                    if (string.IsNullOrEmpty(Logs[i]))
                        continue;

                    stream.WriteLine(Logs[i]);
                    Logs[i] = string.Empty;
                }
            }

            _currentLogIndex = 0;
            OnLogsFlushed(LogFilePath);
        }

        /// <summary>
        /// Restores stack tracing log for all log types.
        /// </summary>
        private static void RestoreStackTracingLog()
        {
            foreach (LogType logType in Enum.GetValues(typeof(LogType)))
            {
                Application.SetStackTraceLogType(logType, _defaultStackTraceLogs[logType]);
            }
        }

        /// <summary>
        /// Disables stack tracing log for all log types, saving current ones in the process
        /// </summary>
        private static void DisableStackTracingLog()
        {
            foreach (LogType logType in Enum.GetValues(typeof(LogType)))
            {
                _defaultStackTraceLogs[logType] = Application.GetStackTraceLogType(logType);
                Application.SetStackTraceLogType(logType, StackTraceLogType.None);
            }
        }

        /// <summary>
        /// Invoked whenever a new message has been logged but not flushed.
        /// </summary>
        /// <param name="entry">Contents of the message.</param>
        private static void OnMessageLogged(LogEntry entry)
        {
            if (MessageLogged != null)
                MessageLogged.Invoke(entry);
        }

        /// <summary>
        /// Invoked whenever logs has been flushed to a text file.
        /// </summary>
        /// <param name="filePath">File path into which logs have been flushed.</param>
        private static void OnLogsFlushed(string filePath)
        {
            if (LogsFlushed != null)
                LogsFlushed.Invoke(filePath);
        }
    }
}