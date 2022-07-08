using System;
using System.Collections;
using System.Linq;

namespace HardCodeLab.RockTomate.Core.Extensions
{
    public static class ArrayExtensions
    {
        /// <summary>
        /// Returns the first occurence of string that contains a specific substring
        /// </summary>
        /// <param name="array">Array to be checked</param>
        /// <param name="contents">Contents that will be searched.</param>
        /// <param name="startIndex">Starting index from where to begin search.</param>
        /// <param name="comparisonMode">String comparison mode.</param>
        /// <returns>Index of element which contains a substring. Returns -1 if nothing is found.</returns>
        public static int FirstIndexOfContains(this string[] array, string contents, int startIndex = 0, StringComparison comparisonMode = StringComparison.CurrentCulture)
        {
            if (startIndex >= array.Length)
                return -1;

            for (int i = startIndex; i < array.Length; i++)
            {
                if (array[i].Contains(contents, comparisonMode))
                    return i;
            }

            return -1;
        }

        // Make an array from any IEnumerable (array, list, etc.)
        public static Array MakeArray(this Type type, IEnumerable collection)
        {
            // if it's a UnityEngine.Object, then we do explicit conversion because it's different from System.Object types
            if (type == typeof(UnityEngine.Object))
                return collection.Cast<UnityEngine.Object>().ToArray();

            if (collection == null)
                return Array.CreateInstance(type, 0);
            int arrCount;
            if (collection is IList)     // Most arrays etc. implement IList
                arrCount = ((IList)collection).Count;
            else
            {
                arrCount = 0;
                foreach (object nextMember in collection)
                {
                    if (nextMember.GetType() == type)
                        ++arrCount;
                }
            }
            Array retval = Array.CreateInstance(type, arrCount);
            int ix = 0;
            foreach (object nextMember in collection)
            {
                if (nextMember == null)
                    break;

                if (nextMember.GetType() == type)
                    retval.SetValue(nextMember, ix);
                ++ix;
            }
            return retval;
        }
    }
}