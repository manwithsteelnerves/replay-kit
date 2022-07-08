using System;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEditor.IMGUI.Controls;

namespace HardCodeLab.RockTomate.Editor.Controls
{
    public class TreeViewWithModel<T> : TreeView
        where T : TreeElement
    {
        private const string GenericDragId = "GenericDragColumnDragging";

        private readonly List<TreeViewItem> _treeRows = new List<TreeViewItem>(100);
        public event Action TreeChanged;

        private TreeModel<T> _treeModel;

        public TreeModel<T> TreeModel
        {
            get { return _treeModel; }
            set
            {
                if (value == null)
                    return;

                if (_treeModel != null)
                    _treeModel.ModelChanged -= ModelChanged;

                _treeModel = value;

                if (_treeModel != null)
                    _treeModel.ModelChanged += ModelChanged;
            }
        }

        public event Action<IList<TreeViewItem>> BeforeDroppingDraggedItems;

        protected TreeViewWithModel(TreeViewState state, MultiColumnHeader multiColumnHeader, TreeModel<T> model)
            : base(state, multiColumnHeader)
        {
            Init(model);
            ResizeToColumnsFit();
        }

        private void Init(TreeModel<T> model)
        {
            TreeModel = model;
        }

        private void ModelChanged()
        {
            if (TreeChanged != null)
                TreeChanged.Invoke();
            Reload();
        }

        public void ResizeToColumnsFit()
        {
            if (multiColumnHeader != null)
                multiColumnHeader.ResizeToFit();
        }

        protected override TreeViewItem BuildRoot()
        {
            return new TreeViewItem<T>(TreeModel.Root.Id, -1, TreeModel.Root.Name, TreeModel.Root);
        }

        protected override IList<TreeViewItem> BuildRows(TreeViewItem root)
        {
            if (TreeModel.Root == null)
            {
                Debug.LogError("tree model root is null. did you call SetData()?");
            }

            _treeRows.Clear();

            if (TreeModel.Root != null && TreeModel.Root.HasChildren)
                AddChildrenRecursive(TreeModel.Root, 0, _treeRows);

            // We still need to setup the child parent information for the rows since this 
            // information is used by the TreeView internal logic (navigation, dragging etc)
            SetupParentsAndChildrenFromDepths(root, _treeRows);

            return _treeRows;
        }

        protected static void TreeToList(TreeViewItem root, IList<TreeViewItem> result)
        {
            if (root == null)
                throw new NullReferenceException("root");
            if (result == null)
                throw new NullReferenceException("result");

            result.Clear();

            if (root.children == null)
                return;

            Stack<TreeViewItem> stack = new Stack<TreeViewItem>();
            for (int i = root.children.Count - 1; i >= 0; i--)
                stack.Push(root.children[i]);

            while (stack.Count > 0)
            {
                TreeViewItem current = stack.Pop();
                result.Add(current);

                if (current.hasChildren && current.children[0] != null)
                {
                    for (int i = current.children.Count - 1; i >= 0; i--)
                    {
                        stack.Push(current.children[i]);
                    }
                }
            }
        }
        
        private void AddChildrenRecursive(T parent, int depth, IList<TreeViewItem> newRows)
        {
            foreach (var treeElement in parent.Children)
            {
                var child = (T)treeElement;
                var item = new TreeViewItem<T>(child.Id, depth, child.Name, child);
                newRows.Add(item);

                if (child.HasChildren)
                {
                    if (IsExpanded(child.Id))
                    {
                        AddChildrenRecursive(child, depth + 1, newRows);
                    }
                    else
                    {
                        item.children = CreateChildListForCollapsedParent();
                    }
                }
            }
        }

        protected override IList<int> GetAncestors(int id)
        {
            return TreeModel.GetAncestors(id);
        }

        protected override IList<int> GetDescendantsThatHaveChildren(int id)
        {
            return TreeModel.GetDescendantsThatHaveChildren(id);
        }

        // Dragging
        //-----------

        protected override bool CanStartDrag(CanStartDragArgs args)
        {
            return true;
        }

        protected override void SetupDragAndDrop(SetupDragAndDropArgs args)
        {
            DragAndDrop.PrepareStartDrag();
            var draggedRows = GetRows().Where(item => args.draggedItemIDs.Contains(item.id)).ToList();
            DragAndDrop.SetGenericData(GenericDragId, draggedRows);
            DragAndDrop.objectReferences = new UnityEngine.Object[] { }; // this IS required for dragging to work
            string title = draggedRows.Count == 1 ? draggedRows[0].displayName : "< Multiple >";
            DragAndDrop.StartDrag(title);
        }

        protected override DragAndDropVisualMode HandleDragAndDrop(DragAndDropArgs args)
        {
            // Check if we can handle the current drag data (could be dragged in from other areas/windows in the editor)
            var draggedRows = DragAndDrop.GetGenericData(GenericDragId) as List<TreeViewItem>;
            if (draggedRows == null)
                return DragAndDropVisualMode.None;

            // Parent item is null when dragging outside any tree view items.
            switch (args.dragAndDropPosition)
            {
                case DragAndDropPosition.UponItem:
                case DragAndDropPosition.BetweenItems:
                    {
                        bool validDrag = ValidDrag(args.parentItem, draggedRows);
                        if (args.performDrop && validDrag)
                        {
                            var parentData = ((TreeViewItem<T>)args.parentItem).Data;
                            var insertIndex = args.insertAtIndex == -1
                                ? 0
                                : args.insertAtIndex;

                            OnDropDraggedElementsAtIndex(draggedRows, parentData, insertIndex);
                        }
                        return validDrag
                            ? DragAndDropVisualMode.Move
                            : DragAndDropVisualMode.None;
                    }

                case DragAndDropPosition.OutsideItems:
                    {
                        if (args.performDrop)
                            OnDropDraggedElementsAtIndex(draggedRows, TreeModel.Root, TreeModel.Root.Children.Count);

                        return DragAndDropVisualMode.Move;
                    }
                default:
                    Debug.LogError("Unhandled enum " + args.dragAndDropPosition);
                    return DragAndDropVisualMode.None;
            }
        }

        protected virtual void OnDropDraggedElementsAtIndex(List<TreeViewItem> draggedRows, T parent, int insertIndex)
        {
            if (BeforeDroppingDraggedItems != null)
                BeforeDroppingDraggedItems.Invoke(draggedRows);

            var draggedElements = new List<TreeElement>();
            foreach (var x in draggedRows)
                draggedElements.Add(((TreeViewItem<T>)x).Data);

            var selectedIDs = draggedElements.Select(x => x.Id).ToArray();
            TreeModel.MoveElements(parent, insertIndex, draggedElements);
            SetSelection(selectedIDs, TreeViewSelectionOptions.FireSelectionChanged);
        }

        private static bool ValidDrag(TreeViewItem parent, List<TreeViewItem> draggedItems)
        {
            TreeViewItem currentParent = parent;
            while (currentParent != null)
            {
                if (draggedItems.Contains(currentParent))
                    return false;
                currentParent = currentParent.parent;
            }
            return true;
        }
    }
}