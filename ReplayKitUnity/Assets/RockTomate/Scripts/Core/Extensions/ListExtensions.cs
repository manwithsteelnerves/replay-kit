using System.Collections.Generic;

namespace HardCodeLab.RockTomate.Core.Extensions
{
    /// <summary>
    /// Extensions for Lists.
    /// </summary>
    public static class ListExtensions
    {
        /// <summary>
        /// Moves an item in the list from one position to another.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list">List to modify.</param>
        /// <param name="oldIndex">Index of the item that will be moved.</param>
        /// <param name="newIndex">Destination index to where item will be moved.</param>
        /// <returns>Returns true if operation has affected list.</returns>
        public static bool Move<T>(this List<T> list, int oldIndex, int newIndex)
        {
            // skip operation if old and new index values are the same
            if (oldIndex == newIndex)
                return false;

            // skip operation if old index is the first item and new index is below it
            if (oldIndex == 0 && newIndex < 0)
                return false;

            // skip operation if old index is the last item and new index goes above it
            var lastItemIndex = list.Count - 1;
            if (oldIndex == lastItemIndex && newIndex > lastItemIndex)
                return false;

            var removedItem = list[oldIndex];

            list.RemoveAt(oldIndex);
            list.Insert(newIndex, removedItem);

            return true;
        }
    }
}