using HardCodeLab.RockTomate.Core.Data;

namespace HardCodeLab.RockTomate.Core.Extensions
{
    public static class JobContextExtensions
    {
        /// <summary>
        /// Recursively gets the base JobContext
        /// </summary>
        /// <param name="jobContext">Starting job context</param>
        /// <returns>Returns a base job context.</returns>
        public static JobContext GetBaseContext(this JobContext jobContext)
        {
            var current = jobContext.Parent;
            while (current.Parent != null)
            {
                current = current.Parent;
            }

            return current;
        }
    }
}