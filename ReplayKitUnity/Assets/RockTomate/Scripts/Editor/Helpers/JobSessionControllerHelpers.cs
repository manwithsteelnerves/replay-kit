using HardCodeLab.RockTomate.Core.Managers;
using HardCodeLab.RockTomate.Core.Extensions;

namespace HardCodeLab.RockTomate.Editor.Helpers
{
    public class JobSessionControllerHelpers
    {
        private const string DefaultElapsedTimePrefix = "Elapsed:";

        /// <summary>
        /// Gets pretty printed elapsed time of the latest Job Session
        /// </summary>
        /// <returns>Human-readable form of elapsed time of latest job session.</returns>
        public static string GetPrettyElapsedTime(string elapsedTimePrefix = DefaultElapsedTimePrefix)
        {
            var startTime = JobSessionController.StartTime;

            if (startTime == null)
                return string.Format("{0} {1}", elapsedTimePrefix, "n/a");

            return string.Format("{0} {1}", elapsedTimePrefix, string.Format(JobSessionController.ElapsedTime.PrettyFormat()));
        }
    }
}