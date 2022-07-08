using System.Linq;
using System.Text.RegularExpressions;

namespace HardCodeLab.RockTomate.Core.Helpers
{
    /// <summary>
    /// Helper methods for strings.
    /// </summary>
    public static class StringHelpers
    {
        /// <summary>
        /// Inserts spaces in camel-case string. E.g. "RockTomate" would be "Rock Tomate".
        /// </summary>
        /// <param name="input">Text which will be modified.</param>
        /// <returns>Returns a modified string.</returns>
        public static string SplitCamelCase(this string input)
        {
            return Regex.Replace(input, "(?<!^)([A-Z][a-z]|(?<=[a-z])[A-Z])", " $1", RegexOptions.Compiled).Trim();
        }

        /// <summary>
        /// Returns a string array that contains the substrings in this instance that are delimited by specified indexes.
        /// </summary>
        /// <param name="source">The original string.</param>
        /// <param name="index">An index that delimits the substrings in this string.</param>
        /// <returns>An array whose elements contain the substrings in this instance that are delimited by one or more indexes.</returns>
        public static string[] SplitAt(this string source, params int[] index)
        {
            if (index.Length == 0)
                return new[] { source };

            index = index.Distinct().OrderBy(x => x).ToArray();
            string[] output = new string[index.Length + 1];
            int pos = 0;

            for (int i = 0; i < index.Length; pos = index[i++])
                output[i] = source.Substring(pos, index[i] - pos);

            output[index.Length] = source.Substring(pos);
            return output;
        }
    }
}