using System;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEditor.IMGUI.Controls;
using HardCodeLab.RockTomate.Core.Data;
using HardCodeLab.RockTomate.Editor.Enums;
using HardCodeLab.RockTomate.Editor.Styles;
using HardCodeLab.RockTomate.Core.Managers;
using HardCodeLab.RockTomate.Editor.Managers;
using HardCodeLab.RockTomate.Editor.Delegates;
using HardCodeLab.RockTomate.Editor.Extensions;

namespace HardCodeLab.RockTomate.Editor.Controls
{
    public sealed class VariablesTreeView : TreeViewWithModel<VariableTreeElement>
    {
        private const string GenericDragId = "GenericDragColumnDragging";
        private const float RowHeight = 16f;

        private const float TypeColumnWidth = 50f;
        private const bool CanSortColumns = true;
        private const bool CanMultiSelectItems = false;

        private List<BaseField> _variables;
        private VariableTreeType _variableTreeType;

        private static bool CanEdit
        {
            get { return !JobSessionController.IsSessionRunning; }
        }

        public event VariableTreeViewChangedEvent VariableAdded;
        public event VariableTreeViewChangedEvent VariableDeleted;

        public enum VariableTreeType
        {
            Default,
            Root,
            Bank
        }

        /// <inheritdoc />
        public VariablesTreeView(TreeViewState state, MultiColumnHeader multiColumnHeader, List<BaseField> variables, VariableTreeType variableTreeType = VariableTreeType.Default)
            : base(state, multiColumnHeader, new TreeModel<VariableTreeElement>(GetVariableElements(variables, variableTreeType == VariableTreeType.Root)))
        {
            rowHeight = RowHeight;
            showBorder = true;
            customFoldoutYOffset = (RowHeight - EditorGUIUtility.singleLineHeight) * 0.5f;
            multiColumnHeader.sortingChanged += OnSortingChanged;
            _variableTreeType = variableTreeType;
            _variables = variables;
            Reload();
            ExpandAll();

            SetSelection(new List<int> { 0 }, TreeViewSelectionOptions.None);
        }

        public void SetVariablesList(List<BaseField> variables)
        {
            TreeModel = new TreeModel<VariableTreeElement>(GetVariableElements(variables,  _variableTreeType == VariableTreeType.Root));
            _variables = variables;
            Reload();
        }

        private void OnSortingChanged(MultiColumnHeader multiColumnHeader)
        {
            SortIfNeeded();
        }

        private void SortIfNeeded()
        {
            var root = rootItem;
            var rows = GetRows();

            if (rows.Count <= 1)
                return;

            if (multiColumnHeader.sortedColumnIndex == -1)
            {
                return; // No column to sort for (just use the order the data are in)
            }

            // Sort the roots of the existing tree items
            SortByMultipleColumns();
            TreeToList(root, rows);
            Repaint();
        }
        
        public enum SortOption
        {
            Persistent,
            Name,
            Type,
        }

        // Sort options per column
        private readonly SortOption[] _sortOptions =
        {
            SortOption.Persistent,
            SortOption.Name,
            SortOption.Type
        };

        private void SortByMultipleColumns()
        {
            var sortedColumns = multiColumnHeader.state.sortedColumns;

            if (sortedColumns.Length == 0)
                return;

            var myTypes = rootItem.children.Cast<TreeViewItem<VariableTreeElement>>();
            var orderedQuery = InitialOrder(myTypes, sortedColumns);
            for (int i = 1; i < sortedColumns.Length; i++)
            {
                SortOption sortOption = _sortOptions[sortedColumns[i]];
                bool toSortAscending = multiColumnHeader.IsSortedAscending(sortedColumns[i]);

                switch (sortOption)
                {
                    case SortOption.Name:
                        orderedQuery = orderedQuery.ThenBy(l => l.Data.FieldName, toSortAscending);
                        break;
                    case SortOption.Persistent:
                        orderedQuery = orderedQuery.ThenBy(l => l.Data.Field.IsPersistent, toSortAscending);
                        break;
                    case SortOption.Type:
                        orderedQuery = orderedQuery.ThenBy(l => l.Data.FieldName, toSortAscending);
                        break;
                }
            }

            rootItem.children = orderedQuery.Cast<TreeViewItem>().ToList();
        }

        private IOrderedEnumerable<TreeViewItem<VariableTreeElement>> InitialOrder(IEnumerable<TreeViewItem<VariableTreeElement>> myTypes, int[] history)
        {
            SortOption sortOption = _sortOptions[history[0]];
            bool toSortAscending = multiColumnHeader.IsSortedAscending(history[0]);

            switch (sortOption)
            {
                case SortOption.Name:
                    return myTypes.Order(l => l.Data.FieldName, toSortAscending);

                case SortOption.Persistent:
                    return myTypes.Order(l => l.Data.Field.IsPersistent, toSortAscending);

                case SortOption.Type:
                    return myTypes.Order(l => l.Data.ReturnType, toSortAscending);

                default: 
                    goto case SortOption.Name;
            }
        }

        /// <inheritdoc />
        protected override void RowGUI(RowGUIArgs args)
        {
            var item = (TreeViewItem<VariableTreeElement>)args.item;

            for (var i = 0; i < args.GetNumVisibleColumns(); i++)
            {
                item.displayName = item.Data.FieldName;
                CellGUI(args.GetCellRect(i), item, (VariableTreeViewColumn)args.GetColumn(i), ref args);
            }
        }

        private void CellGUI(Rect cellRect, TreeViewItem<VariableTreeElement> item, VariableTreeViewColumn column, ref RowGUIArgs args)
        {
            CenterRectUsingSingleLineHeight(ref cellRect);

            var field = item.Data.Field;

            // if by any chance the field is corrupted then indicate it to the user
            if (field == null)
            {
                EditorGUI.LabelField(cellRect, item.Data.FieldName);
                return;
            }

            switch (column)
            {
                case VariableTreeViewColumn.Name:

                    if (!args.isRenaming)
                        EditorGUI.LabelField(cellRect, item.Data.FieldName);

                    break;
                case VariableTreeViewColumn.Value:

                    if (!field.IsReadOnly)
                    {
                        GUI.enabled = CanEdit;

                        var fieldDrawer = EditorDrawerResolver.GetFieldDrawer(field.ReturnType);
                        fieldDrawer.Render(cellRect, GUIContent.none, field);

                        GUI.enabled = true;
                    }
                    else
                    {
                        var labelContent = field.GetPrettyContent();
                        EditorGUI.LabelField(cellRect, new GUIContent(labelContent, labelContent), EditorStyles.miniLabel);
                    }

                    break;
                case VariableTreeViewColumn.Type:

                    EditorGUI.LabelField(cellRect, item.Data.ReturnType);

                    break;
                case VariableTreeViewColumn.Persistent:

                    //todo: don't hardcode this (ironic)
                    const float toggleWidth = 16;
                    const float toggleHeight = 16;

                    cellRect = new Rect(cellRect.x + (cellRect.width / 2) - (toggleWidth / 2), cellRect.y + (cellRect.height / 2) - (toggleHeight / 2), toggleWidth, toggleHeight);

                    item.Data.Field.IsPersistent = EditorGUI.Toggle(cellRect, item.Data.Field.IsPersistent, EditorStyles.toggle);

                    break;
                default:
                    throw new ArgumentOutOfRangeException("column", column, null);
            }
        }

        public void AddVariable(BaseField newField)
        {
            if (!CanEdit)
                return;

            var newId = GetRows().Count + 1;
            var newIndex = newId - 1;
            var newFieldElement = new VariableTreeElement(newId, 0, newField, false);
            TreeModel.InsertElement(newFieldElement, TreeModel.Root, newIndex);
            SetSelection(new List<int> { newId });

            OnVariableAdded(newField);
        }

        /// <inheritdoc />
        protected override void RenameEnded(RenameEndedArgs args)
        {
            if (!CanEdit)
                return;

            if (!args.acceptedRename)
                return;

            var item = FindRows(new List<int> { args.itemID }).FirstOrDefault() as TreeViewItem<VariableTreeElement>;
            if (item == null)
                return;

            item.Data.FieldName = args.newName;
            item.displayName = item.Data.FieldName;
        }

        /// <inheritdoc />
        protected override bool CanRename(TreeViewItem item)
        {
            if (!CanEdit)
                return false;

            var field = (TreeViewItem<VariableTreeElement>)item;
            return !field.Data.IsRoot;
        }

        /// <inheritdoc />
        protected override void DoubleClickedItem(int id)
        {
            var item = (TreeViewItem<VariableTreeElement>)FindRows(new List<int> { id }).FirstOrDefault();
            if (!CanRename(item))
                return;

            BeginRename(item);
        }

        /// <inheritdoc />
        protected override Rect GetRenameRect(Rect rowRect, int row, TreeViewItem item)
        {
            var renameCellRect = multiColumnHeader.GetCellRect((int)VariableTreeViewColumn.Name, rowRect);
            const float horOffset = 2;

            renameCellRect.x += horOffset;
            renameCellRect.width -= horOffset;

            return renameCellRect;
        }

        /// <inheritdoc />
        protected override void ContextClickedItem(int id)
        {
            var menu = new GenericMenu();
            var item = (TreeViewItem<VariableTreeElement>)FindItem(id, rootItem);
            var isRootVariable = item.Data.IsRoot;
            var variableKey = string.Format("%{0}%", item.Data.FieldName);

            menu.AddItem(new GUIContent(string.Format("Copy to clipboard/\x8B%{0}\x8B%", item.Data.FieldName)), false, () =>
            {
                EditorGUIUtility.systemCopyBuffer = variableKey;
            });

            menu.AddItem(new GUIContent("Copy to clipboard/<value>"), false, () =>
            {
                var evaluatedValue = isRootVariable || _variableTreeType == VariableTreeType.Bank
                    ? item.Data.Field.GetRawValue() 
                    : item.Data.Field.GetRawValue(JobTracker.FocusedJob);

                EditorGUIUtility.systemCopyBuffer = evaluatedValue;
            });
                
            // if the variable is not built-in and editable
            if (!isRootVariable && CanEdit)
            {
                menu.AddItem(new GUIContent("Rename..."), false, () =>
                {
                    BeginRename(item);
                });

                menu.AddSeparator(string.Empty);
                
                menu.AddItem(new GUIContent("Delete"), false, () =>
                {
                    DeleteVariable(item.Data);
                });
            }

            menu.ShowAsContext();
        }

        public void DeleteVariable(VariableTreeElement variableElement)
        {
            TreeModel.RemoveElement(variableElement.Id);
            OnVariableDeleted(variableElement.Field);
        }

        public static MultiColumnHeaderState CreateDefaultMultiColumnHeaderState(float treeViewWidth)
        {
            var columns = new[]
            {
                new MultiColumnHeaderState.Column
                {
                    headerContent = new GUIContent(EditorGUIUtility.isProSkin ? CustomIcons.Get("ico_save_d") : CustomIcons.Get("ico_save"), "Whether variable changes done during job execution will be saved.\nIf enabled, then changes done a variable during job execution will be saved.\nNot applicable to variables resolved by formulas."),
                    headerTextAlignment = TextAlignment.Center,
                    sortingArrowAlignment = TextAlignment.Center,
                    canSort = CanSortColumns,
                    width = 20,
                    minWidth = 20,
                    maxWidth = 20,
                    allowToggleVisibility = false,
                    autoResize = true,
                },
                new MultiColumnHeaderState.Column
                {
                    headerContent = new GUIContent(new GUIContent("Name", "Name of the variable that will be referred to in formulas.")),
                    headerTextAlignment = TextAlignment.Left,
                    sortingArrowAlignment = TextAlignment.Right,
                    canSort = CanSortColumns,
                    maxWidth = treeViewWidth,
                    minWidth = 40,
                    allowToggleVisibility = false,
                    autoResize = true,
                },
                new MultiColumnHeaderState.Column 
                {
                    headerContent = new GUIContent("Type", "Value type of this variable."),
                    headerTextAlignment = TextAlignment.Left,
                    sortingArrowAlignment = TextAlignment.Right,
                    canSort = CanSortColumns,
                    width = TypeColumnWidth,
                    minWidth = TypeColumnWidth,
                    maxWidth = TypeColumnWidth * 3,
                    allowToggleVisibility = false,
                    autoResize = true,
                },
                new MultiColumnHeaderState.Column
                {
                    headerContent = new GUIContent("Value"),
                    headerTextAlignment = TextAlignment.Left,
                    sortingArrowAlignment = TextAlignment.Right,
                    width = 100,
                    canSort = false,
                    minWidth = 95,
                    allowToggleVisibility = false,
                    autoResize = true,
                },
            };

            Assert.AreEqual(columns.Length, Enum.GetValues(typeof(VariableTreeViewColumn)).Length,
                "Number of columns should match number of enum values: You probably forgot to update one of them.");

            var state = new MultiColumnHeaderState(columns);
            return state;
        }

        private void OnVariableAdded(BaseField variable)
        {
            var handler = VariableAdded;
            if (handler != null)
                handler(variable);
        }

        private void OnVariableDeleted(BaseField variable)
        {
            var handler = VariableDeleted;
            if (handler != null)
                handler(variable);
        }

        /// <inheritdoc />
        protected override bool CanStartDrag(CanStartDragArgs args)
        {
            if (!CanEdit)
                return false;

            var field = (TreeViewItem<VariableTreeElement>)args.draggedItem;
            return !field.Data.Field.IsReadOnly;
        }

        protected override DragAndDropVisualMode HandleDragAndDrop(DragAndDropArgs args)
        {
            if (!CanEdit)
                return DragAndDropVisualMode.None;

            // Check if we can handle the current drag data (could be dragged in from other areas/windows in the editor)
            var draggedRows = DragAndDrop.GetGenericData(GenericDragId) as List<TreeViewItem>;
            if (draggedRows == null)
                return DragAndDropVisualMode.None;

            // Parent item is null when dragging outside any tree view items.
            switch (args.dragAndDropPosition)
            {
                case DragAndDropPosition.UponItem:
                {
                    return DragAndDropVisualMode.None;
                }

                case DragAndDropPosition.BetweenItems:
                {
                    if (args.performDrop)
                    {
                        var parentData = ((TreeViewItem<VariableTreeElement>)args.parentItem).Data;
                        var insertIndex = args.insertAtIndex == -1
                            ? 0
                            : args.insertAtIndex;

                        OnDropDraggedElementsAtIndex(draggedRows, parentData, insertIndex);
                    }

                    return DragAndDropVisualMode.Move;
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

        protected override void OnDropDraggedElementsAtIndex(List<TreeViewItem> draggedRows, VariableTreeElement parent, int insertIndex)
        {
            if (!CanEdit)
                return;

            var draggedVariableElements = draggedRows
                .Cast<TreeViewItem<VariableTreeElement>>()
                .ToList();

            foreach (var draggedElement in draggedVariableElements)
            {
                var draggedVariable = draggedElement.Data.Field;
                var newIndex = insertIndex;

                var initialIndex = _variables.IndexOf(draggedVariable);
                _variables.RemoveAt(initialIndex);

                if (newIndex > initialIndex)
                    newIndex--;

                _variables.Insert(newIndex, draggedVariable);
            }
            JobTracker.SetJobDirty();

            // now do the same thing but for editor
            base.OnDropDraggedElementsAtIndex(draggedRows, parent, insertIndex);
        }

        protected override bool CanBeParent(TreeViewItem item)
        {
            return false;
        }

        /// <inheritdoc />
        protected override bool CanMultiSelect(TreeViewItem item)
        {
            return CanMultiSelectItems;
        }

        private static List<VariableTreeElement> GetVariableElements(List<BaseField> fields, bool isRootVariable)
        {
            var items = new List<VariableTreeElement> {VariableTreeElement.Root()};

            if (fields == null)
                return items;

            for (var i = 0; i < fields.Count; i++)
            {
                var variableField = fields[i];
                var variableTreeElement = new VariableTreeElement(i + 1, 0, variableField, isRootVariable);
                items.Add(variableTreeElement);
            }

            return items;
        }
    }
}