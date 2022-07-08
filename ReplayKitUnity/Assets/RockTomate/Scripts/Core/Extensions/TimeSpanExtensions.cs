using System;

namespace HardCodeLab.RockTomate.Core.Extensions
{
    public static class TimeSpanExtensions
    {
        /// <summary>
        /// Formats timespan into HH:mm:ss format.
        /// </summary>
        /// <param name="timeSpan">Timespan which will be formatted.</param>
        /// <returns>Returns a formatted string.</returns>
        public static string PrettyFormat(this TimeSpan timeSpan)
        {
            return string.Format("{0:00}:{1:00}:{2:00}", timeSpan.TotalHours, timeSpan.Minutes, timeSpan.Seconds);
        }
    }
}