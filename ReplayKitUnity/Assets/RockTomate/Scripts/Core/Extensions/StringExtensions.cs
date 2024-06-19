using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HardCodeLab.RockTomate.Core.Extensions
{
    /// <summary>
    /// Extensions for String
    /// </summary>
    public static class StringExtensions
    {
        /// <summary>
        /// Replaces the specific part of the string at specific index and length/
        /// </summary>
        /// <param name="text">The text which will be modified.</param>
        /// <param name="index">The index at which replacement will begin.</param>
        /// <param name="length">The length of the text from index where replacement will occur.</param>
        /// <param name="replacement">Text that will replace.</param>
        /// <returns>String with replaced text.</returns>
        public static string Replace(this string text, int index, int length, string replacement)
        {
            var builder = new StringBuilder();
            builder.Append(text.Substring(0, index));
            builder.Append(replacement);
            builder.Append(text.Substring(index + length));
            return builder.ToString();
        }

        public static string TrimStart(this string target, string trimString)
        {
            if (string.IsNullOrEmpty(trimString)) return target;

            string result = target;
            while (result.StartsWith(trimString))
            {
                result = result.Substring(trimString.Length);
            }

            return result;
        }

        /// <summary>
        /// Determines whether a given string is empty or contains only whitespace characters.
        /// </summary>
        /// <param name="str">String to check.</param>
        /// <returns>Returns true if string is empty or null or contains only whitespace characters.</returns>
        public static bool IsNullOrWhiteSpace(this string str)
        {
            if (string.IsNullOrEmpty(str))
                return true;

            foreach (var @char in str)
            {
                if (!char.IsWhiteSpace(@char))
                    return false;
            }

            return true;
        }

        /// <summary>
        /// Filters out all non-alphanumeric characters from a string.
        /// Whitespace is also excluded
        /// </summary>
        /// <param name="str">String that will be filtered.</param>
        /// <returns>Filtered string.</returns>
        public static string AlphanumOnly(this string str)
        {
            var strBuilder = new StringBuilder();

            foreach (var c in str)
            {
                if (!char.IsLetterOrDigit(c) || char.IsWhiteSpace(c))
                    continue;

                strBuilder.Append(c);
            }

            return strBuilder.ToString();
        }

        public static bool Contains(this string source, string other, StringComparison comparisonMode)
        {
            return source.IndexOf(other, comparisonMode) != -1;
        }
    }
}