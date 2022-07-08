using System;
using System.Linq;
using System.Text;
using System.Collections;
using System.Collections.Generic;

namespace HardCodeLab.RockTomate.Core.Extensions
{
    public static class EnumerableExtensions
    {
        /// <summary>
        /// Returns a list with additionally populated values.
        /// </summary>
        /// <param name="source">Original list.</param>
        /// <param name="func">Function delegate which adds instance of <see cref="TElement"/>.</param>
        /// <param name="number">Number of additional instances that will be added to the list.</param>
        /// <typeparam name="TElement">Element type.</typeparam>
        /// <returns>Returns a collection with populated items.</returns>
        public static IEnumerable<TElement> Populate<TElement>(this IEnumerable<TElement> source, Func<int, TElement> func, int number)
        {
            var newItemsList = new TElement[number];
            for (var i = 0; i < number; i++)
            {
                newItemsList[i] = func(i);
            }

            return source.Concat(newItemsList);
        }
        
        /// <summary>
        /// Counts the number of items in the enumerator.
        /// Since the average/worst complexity is O(n), it is advised to cache the result value.
        /// </summary>
        /// <param name="source">The source which items will be counted.</param>
        /// <returns>Integer, representing the number of items of the enumerable.</returns>
        public static int Count(this IEnumerable source)
        {
            var collection = source as ICollection;
            if (collection != null)
                return collection.Count;

            var result = 0;
            var enumerator = source.GetEnumerator();

            while (enumerator.MoveNext())
                result++;

            return result;
        }

        /// <summary>
        /// Gets a collection item at index.
        /// </summary>
        /// <param name="source">The collection source.</param>
        /// <param name="index">Index of an item.</param>
        /// <returns>A value at index. Returns null if index out of range.</returns>
        public static object GetItemAt(this IEnumerable source, int index)
        {
            var list = source as IList;

            if (list != null)
                return list[index];

            var arr = source as IEnumerable<object>;
            if (arr != null)
                return arr.ElementAt(index);

            var enumerator = source.GetEnumerator();

            for (int i = 0; i != index; i++)
            {
                if (!enumerator.MoveNext())
                    return null;
            }

            return enumerator.Current;
        }

        public static bool IsEmpty(this IEnumerable source)
        {
            var enumerator = source.GetEnumerator();
            return !enumerator.MoveNext();
        }

        public static void AddRange(this IList source, IEnumerable values)
        {
            foreach (var value in values)
            {
                source.Add(value);
            }
        }

        /// <summary>
        /// Creates a List of items from IEnumerable items that fall under conditions.
        /// </summary>
        /// <typeparam name="TSource">Item type.</typeparam>
        /// <param name="source">Source IEnumerable which will be converted and filtered out.</param>
        /// <param name="predicate">Conditions which filter out the items.</param>
        /// <returns>Returns a filtered List of items.</returns>
        public static List<TSource> ToList<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
        {
            var list = new List<TSource>();
            foreach (var item in source)
            {
                if (!predicate.Invoke(item))
                    continue;

                list.Add(item);
            }

            return list;
        }

        /// <summary>
        /// Appends contents' ToString() of a collection into a single string.
        /// </summary>
        /// <param name="source"></param>
        /// <param name="separator">String that separates each item</param>
        /// <param name="max">Max number of items to print out (all of them by default).</param>
        /// <returns>String with collection contents.</returns>
        public static string ToStringContents(this IEnumerable source, string separator = ", ", int max = int.MaxValue)
        {
            var nItems = 0;
            var stringBuilder = new StringBuilder();

            foreach (var item in source)
            {
                if (nItems > max)
                {
                    stringBuilder.Append("...cont");
                    break;
                }

                if (item.GetType().IsCollectionArrayType())
                {
                    stringBuilder.Append("[");
                    stringBuilder.Append(ToStringContents((IEnumerable) item));
                    stringBuilder.Append("]");
                }
                else
                {
                    stringBuilder.Append(item);
                }

                stringBuilder.Append(separator);

                nItems++;
            }

            var output = stringBuilder.ToString().TrimEnd(separator.ToCharArray());

            return output;
        }
    }
}