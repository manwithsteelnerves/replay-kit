using System;
using System.Linq;
using System.Collections.Generic;
using HardCodeLab.RockTomate.Editor.Controls;

namespace HardCodeLab.RockTomate.Editor.Extensions
{
    public static class TreeViewExtensions
    {
        public static IOrderedEnumerable<T> Order<T, TKey>(this IEnumerable<T> source, Func<T, TKey> selector, bool ascending)
        {
            if (ascending)
            {
                return source.OrderBy(selector);
            }
            else
            {
                return source.OrderByDescending(selector);
            }
        }

        public static IOrderedEnumerable<T> ThenBy<T, TKey>(this IOrderedEnumerable<T> source, Func<T, TKey> selector, bool ascending)
        {
            if (ascending)
            {
                return source.ThenBy(selector);
            }
            else
            {
                return source.ThenByDescending(selector);
            }
        }

        public static IList<TElement> GetSelectedElements<TElement>(this TreeViewWithModel<TElement> sourceTreeView)
            where TElement : TreeElement
        {
            var selectedIds = sourceTreeView.GetSelection();
            var selectedElements = sourceTreeView.GetElementsById(selectedIds);
            return selectedElements;
        }

        public static IList<TElement> GetElementsById<TElement>(this TreeViewWithModel<TElement> sourceTreeView, IEnumerable<int> ids)
            where TElement : TreeElement
        {
            var selectedElements = new List<TElement>();

            foreach (var selectedId in ids)
            {
                var treeElement = sourceTreeView.TreeModel.Find(selectedId);
                selectedElements.Add(treeElement);
            }

            return selectedElements;
        }
    }
}