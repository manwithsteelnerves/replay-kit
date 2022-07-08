using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace HardCodeLab.RockTomate.Core.Helpers
{
    /// <summary>
    /// Regex-related helper functions.
    /// </summary>
    public static class RegexHelpers
    {
        public static List<Group> GetGroupCapturesByName(MatchCollection matchCollection, string groupName)
        {
            var groups = new List<Group>();

            foreach (Match match in matchCollection)
            {
                groups.Add(match.Groups[groupName]);
            }

            return groups;
        }
    }
}