using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEngine.Assertions;
using UnityEditor.IMGUI.Controls;
using HardCodeLab.RockTomate.Core.Enums;
using HardCodeLab.RockTomate.Core.Steps;
using HardCodeLab.RockTomate.Editor.Enums;
using HardCodeLab.RockTomate.Editor.Styles;
using HardCodeLab.RockTomate.Core.Managers;
using HardCodeLab.RockTomate.Editor.Windows;
using HardCodeLab.RockTomate.Editor.Managers;
using HardCodeLab.RockTomate.Core.Extensions;
using HardCodeLab.RockTomate.Editor.Delegates;
using HardCodeLab.RockTomate.Editor.Helpers;

namespace HardCodeLab.RockTomate.Editor.Controls
{
    /// <summary>
    /// Responsible for rendering TreeView with all the Job steps.
    /// </summary>
    public sealed class StepsTreeView : TreeViewWithModel<StepTreeElement>
    {
        private const float RowHeight = 20f;

        private const float DescriptionColumnWidth = 150f;
        private const float EnabledColumnWidth = 60f;
        private const float SuppressedColumnWidth = 80f;
        private const float StatusBorderThickness = 1.0f;

        private const bool CanSortColumns = false;

        private static readonly Color StepStatusBorderColor = new Color(0.2f, 0.2f, 0.2f);

        private int _lineNumber;
        private StepTreeElement _selectedRow;

        private static bool CanEdit
        {
            get { return !JobSessionController.IsSessionRunning; }
        }

        public Step SelectedStep
        {
            get
            {
                return SelectedStepElement != null
                    ? SelectedStepElement.Step
                    : null;
            }
        }

        public StepTreeElement SelectedStepElement { get; private set; }

        public event StepTreeViewDelegates.TreeViewStepEvent SelectedStepChanged;
        public event StepTreeViewDelegates.TreeViewStepEvent StepAdded;

        /// <inheritdoc />
        protected override bool CanStartDrag(CanStartDragArgs args)
        {
            return CanEdit;
        }

        public StepsTreeView(TreeViewState state, MultiColumnHeader multiColumnHeader, TreeModel<StepTreeElement> model)
            : base(state, multiColumnHeader, model)
        {
            rowHeight = RowHeight;
            columnIndexForTreeFoldouts = (int) JobEditorTreeViewColumn.Description;
            customFoldoutYOffset = (RowHeight - EditorGUIUtility.singleLineHeight) * 0.5f;
            showAlternatingRowBackgrounds = true;
            showBorder = true;
            extraSpaceBeforeIconAndLabel = 10;

            Reload();
            ExpandAll();

            SetSelection(new List<int>(), TreeViewSelectionOptions.FireSelectionChanged);
            StepTracker.OnStepSelectionLost += (sender, args) => { SetSelection(new List<int>(), TreeViewSelectionOptions.FireSelectionChanged); };
        }

        protected override IList<TreeViewItem> BuildRows(TreeViewItem root)
        {
            var rows = base.BuildRows(root);
            return rows;
        }

        /// <inheritdoc />
        public override void OnGUI(Rect rect)
        {
            int lastRowVisible;
            GetFirstAndLastVisibleRows(out _lineNumber, out lastRowVisible);
            _lineNumber += 1;
            base.OnGUI(rect);
        }

        protected override void RowGUI(RowGUIArgs args)
        {
            var item = (TreeViewItem<StepTreeElement>) args.item;
            var isExpanded = GetExpanded().Contains(item.id);

            EditorGUI.BeginChangeCheck();

            if (JobSessionController.IsSessionRunning && item.Data.Step.Status == StepStatus.Running)
            {
                if (item.hasChildren)
                {
                    SetExpanded(item.id, true);
                }
                else
                {
                    SetSelection(new List<int> {item.id}, TreeViewSelectionOptions.RevealAndFrame);
                }
            }

            for (var i = 0; i < args.GetNumVisibleColumns(); i++)
            {
                CellGUI(args.GetCellRect(i), item, (JobEditorTreeViewColumn) args.GetColumn(i));
            }

            if (EditorGUI.EndChangeCheck())
                JobTracker.SetJobDirty();

            if (item.Data.HasChildren && !isExpanded)
                _lineNumber += item.Data.Step.GetAllSteps().Count;

            _lineNumber++;
        }

        protected override bool CanBeParent(TreeViewItem item)
        {
            var stepItem = (TreeViewItem<StepTreeElement>) item;
            return stepItem.Data.AllowChildren;
        }

        /// <inheritdoc />
        protected override void SelectionChanged(IList<int> selectedIds)
        {
            base.SelectionChanged(selectedIds);

            var selectedId = selectedIds.FirstOrDefault();
            _selectedRow = TreeModel != null
                ? TreeModel.Find(selectedId)
                : null;

            OnSelectedStepChanged(_selectedRow);
        }

        /// <inheritdoc />
        protected override void ContextClickedItem(int id)
        {
            if (!CanEdit)
                return;

            var stepTreeElement = TreeModel.Find(id);
            var isStepRoot = stepTreeElement.Parent == TreeModel.Root;
            var isNeutralStep = stepTreeElement.Step is NeutralStep;

            var menu = new GenericMenu();

            // run this
            if (!isNeutralStep)
            {
                menu.AddItem(new GUIContent("Run/Run This"), false, () => RunSingleStep(id));
            }
            else
            {
                menu.AddDisabledItem(new GUIContent("Run/Run This"), false);
            }

            // run from here
            if (isStepRoot)
            {
                menu.AddItem(new GUIContent("Run/Run From Here"), false, () => RunJobFromStep(id));
            }
            else
            {
                menu.AddDisabledItem(new GUIContent("Run/Run From Here"));
            }

            menu.AddSeparator(string.Empty);

            // duplicate
            menu.AddItem(new GUIContent("Duplicate"), false, () => DuplicateStep(id));

            menu.AddSeparator(string.Empty);

            // move up
            if (CanMoveUp(id))
                menu.AddItem(new GUIContent("Move Up"), false, () => MoveUp(id));
            else
                menu.AddDisabledItem(new GUIContent("Move Up"));

            // move down
            if (CanMoveDown(id))
                menu.AddItem(new GUIContent("Move Down"), false, () => MoveDown(id));
            else
                menu.AddDisabledItem(new GUIContent("Move Down"));

            menu.AddSeparator(string.Empty);

            // delete
            menu.AddItem(new GUIContent("Delete"), false, () => DeleteStep(id));

            menu.ShowAsContext();
        }

        /// <summary>
        /// Starts the job from a step of specified id.
        /// </summary>
        /// <param name="id">Id from where to start the job.</param>
        private void RunJobFromStep(int id)
        {
            var stepIndex = TreeModel.Root.Children.FindIndex(x => x.Id == id);
            JobSessionController.StartSession(JobTracker.FocusedJob, stepIndex);
        }

        /// <summary>
        /// Runs only a single step inside of a Job.
        /// </summary>
        /// <param name="id">Id of the Step that will run.</param>
        private void RunSingleStep(int id)
        {
            var step = TreeModel.Find(id).Step;
            JobSessionController.RunSingleStep(JobTracker.FocusedJob, step);
        }

        private void DeleteStep(int id)
        {
            if (!CanEdit)
                return;

            var stepElement = TreeModel.Find(id);
            var parentElement = stepElement != null ? stepElement.Parent : null;
            if (parentElement == null)
                return;

            // if Step that we want to delete is selected, deselect it first
            var selectedId = GetSelection().FirstOrDefault();
            if (id == selectedId)
                SetSelection(new List<int>(), TreeViewSelectionOptions.FireSelectionChanged);

            if (parentElement.Step != null)
            {
                parentElement.Step.InnerScope.Steps.Remove(stepElement.Step);
            }
            else
            {
                JobTracker.FocusedJob.Steps.Remove(stepElement.Step);
            }

            TreeModel.RemoveElement(id);
            StepTracker.DeselectStep(stepElement.Step.Id);
            JobTracker.SetJobDirty();
        }

        private void DuplicateStep(int id)
        {
            if (!CanEdit)
                return;

            var newId = TreeModel.GenerateUniqueId();
            var originalStepElement = TreeModel.Find(id);
            if (originalStepElement == null)
                return;

            var insertionIndex = originalStepElement.Parent.Children.IndexOf(originalStepElement) + 1;
            var originalStep = originalStepElement.Step;
            var parentStepElement = originalStepElement.Parent;

            var clonedStep = originalStep.CreateCopy();

            if (parentStepElement == null)
            {
                Debug.LogError("Failed to clone a Step!");
                return;
            }

            var targetList = parentStepElement.Step != null
                ? parentStepElement.Step.InnerScope.Steps
                : JobTracker.FocusedJob.Steps;

            if (insertionIndex >= targetList.Count)
            {
                targetList.Add(clonedStep);
            }
            else
            {
                targetList.Insert(insertionIndex, clonedStep);
            }

            var clonedStepElement = CreateStepElements(originalStepElement.Depth, clonedStep);
            clonedStepElement.Id = newId;
            TreeModel.InsertElement(clonedStepElement, originalStepElement.Parent, insertionIndex);

            SetSelection(new List<int> {newId}, TreeViewSelectionOptions.RevealAndFrame | TreeViewSelectionOptions.FireSelectionChanged);
            JobTracker.SetJobDirty();
        }

        private void MoveUp(int id)
        {
            Move(id, -1);
        }

        private void MoveDown(int id)
        {
            Move(id, 1);
        }

        private void Move(int id, int indexDelta)
        {
            if (!CanEdit)
                return;

            if (indexDelta == 0)
                return;

            var stepElement = TreeModel.Find(id);
            var parentStepElement = stepElement.Parent;

            List<Step> targetStepList;

            if (parentStepElement != null && parentStepElement.Step != null)
            {
                targetStepList = parentStepElement.Step.InnerScope.Steps;
            }
            else
            {
                targetStepList = JobTracker.FocusedJob.Steps;
            }

            if (parentStepElement == null)
                return;

            var currentIndex = parentStepElement.Children.IndexOf(stepElement);
            var newIndex = Mathf.Clamp(currentIndex + indexDelta, 0, targetStepList.Count - 1);

            // shift the item in the list and skip entire operation if nothing changed
            if (!targetStepList.Move(currentIndex, newIndex))
                return;

            // move step in the editor
            TreeModel.RemoveElement(id);
            TreeModel.InsertElement(stepElement, parentStepElement, newIndex);
            SetSelection(new List<int> {id}, TreeViewSelectionOptions.RevealAndFrame | TreeViewSelectionOptions.FireSelectionChanged);
            JobTracker.SetJobDirty();
        }

        private bool CanMoveUp(int id)
        {
            return CanMove(id, -1);
        }

        private bool CanMoveDown(int id)
        {
            return CanMove(id, +1);
        }

        private bool CanMove(int id, int indexDelta)
        {
            if (indexDelta == 0)
                return false;

            var stepElement = TreeModel.Find(id);
            var parentStepElement = stepElement.Parent;
            if (parentStepElement == null)
                return false;

            // move step in the backend
            var targetStepListCount = parentStepElement.Step != null
                ? parentStepElement.Step.InnerScope.Steps.Count
                : JobTracker.FocusedJob.Steps.Count;

            if (targetStepListCount <= 1)
                return false;

            var currentIndex = parentStepElement.Children.IndexOf(stepElement);
            var newIndex = Mathf.Clamp(currentIndex + indexDelta, 0, targetStepListCount);

            // check if the new index does over the limits
            if (newIndex >= targetStepListCount)
                return false;

            // check if there's any point in moving a step
            if (newIndex == currentIndex)
                return false;

            return true;
        }

        private StepTreeElement CreateStepElements(int depth, Step step)
        {
            var id = TreeModel.GenerateUniqueId();
            var stepElement = new StepTreeElement(id, depth, step);
            SetExpanded(id, true);

            if (!step.AllowChildren)
                return stepElement;

            foreach (var childStep in step.Children)
            {
                var childStepElement = CreateStepElements(depth + 1, childStep);
                childStepElement.Parent = stepElement;
                stepElement.Children.Add(childStepElement);
            }

            return stepElement;
        }

        protected override void KeyEvent()
        {
            if (!CanEdit)
                return;

            var currentEvent = Event.current;
            if (currentEvent.type != EventType.KeyDown)
                return;

            if (SelectedStep == null)
                return;

            var targetStepId = GetSelection().First();

            // delete functionality for MacOSX
            if (SystemInfo.operatingSystemFamily == OperatingSystemFamily.MacOSX && currentEvent.keyCode == KeyCode.Backspace)
            {
                DeleteStep(targetStepId);
            }
            // delete functionality for Linux/Windows
            else if ((SystemInfo.operatingSystemFamily == OperatingSystemFamily.Windows || SystemInfo.operatingSystemFamily == OperatingSystemFamily.Windows)
                     && currentEvent.keyCode == KeyCode.Delete)
            {
                DeleteStep(targetStepId);
            }
            else if (currentEvent.keyCode == KeyCode.F2)
            {
                if (SelectedStepElement.AllParentsEnabled && SelectedStepElement.Parent.Enabled)
                {
                    SelectedStep.Enabled = !SelectedStep.Enabled;
                    JobTracker.SetJobDirty();
                }
            }
            // when holding down SHIFT key...
            else if (currentEvent.shift)
            {
                // duplicate command
                if (currentEvent.keyCode == KeyCode.D)
                {
                    DuplicateStep(targetStepId);
                }
                // vertical re-ordering of steps
                else if (currentEvent.keyCode == KeyCode.UpArrow)
                {
                    MoveUp(targetStepId);
                }
                else if (currentEvent.keyCode == KeyCode.DownArrow)
                {
                    MoveDown(targetStepId);
                }
            }

            currentEvent.Use();
        }

        /// <summary>
        /// Creates and inserts step at the root of all steps
        /// </summary>
        /// <param name="stepType">Type of step that will be instantiated and added</param>
        public void CreateAndInsertStep(Type stepType)
        {
            CreateAndInsertStep(stepType, TreeModel.Root, JobTracker.FocusedJob.Steps.Count);
        }

        private void CreateAndInsertStep(Type stepType, StepTreeElement parent, int insertIndex)
        {
            var newId = TreeModel.GenerateUniqueId();
            var newStep = Step.Create(stepType);
            var newStepElement = new StepTreeElement(newId, parent.Depth, newStep);

            var targetList = parent.Step != null
                ? parent.Step.InnerScope.Steps
                : JobTracker.FocusedJob.Steps;

            if (insertIndex >= targetList.Count)
            {
                targetList.Add(newStep);
            }
            else
            {
                targetList.Insert(insertIndex, newStep);
            }

            // apply changes in the editor
            TreeModel.InsertElement(newStepElement, parent, insertIndex);

            // expand the parent and select the newly created step
            SetExpanded(newId, true);
            SetExpanded(parent.Id, true);

            OnStepAdded(newStepElement);
            SetSelection(new List<int> {newId}, TreeViewSelectionOptions.FireSelectionChanged | TreeViewSelectionOptions.RevealAndFrame);
        }

        /// <inheritdoc />
        protected override DragAndDropVisualMode HandleDragAndDrop(DragAndDropArgs args)
        {
            if (!CanEdit)
                return DragAndDropVisualMode.Rejected;

            var draggedStepType = DragAndDrop.GetGenericData(StepBrowserWindow.StepTypeDragDataHandle) as Type;
            if (draggedStepType == null)
                return base.HandleDragAndDrop(args);

            switch (args.dragAndDropPosition)
            {
                case DragAndDropPosition.UponItem:
                case DragAndDropPosition.BetweenItems:

                    if (args.performDrop)
                    {
                        var parentTreeItem = ((TreeViewItem<StepTreeElement>) args.parentItem).Data;
                        var insertIndex = args.insertAtIndex == -1
                            ? 0
                            : args.insertAtIndex;

                        CreateAndInsertStep(draggedStepType, parentTreeItem, insertIndex);
                    }

                    return DragAndDropVisualMode.Generic;

                case DragAndDropPosition.OutsideItems:

                    if (args.performDrop)
                    {
                        var insertIndex = TreeModel.Root.Children != null ? TreeModel.Root.Children.Count : 0;
                        CreateAndInsertStep(draggedStepType, TreeModel.Root, insertIndex);
                    }

                    return DragAndDropVisualMode.Generic;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        protected override void OnDropDraggedElementsAtIndex(List<TreeViewItem> draggedRows, StepTreeElement parent, int insertIndex)
        {
            if (!CanEdit)
                return;

            var draggedStepElements = draggedRows
                .Cast<TreeViewItem<StepTreeElement>>()
                .ToList();

            foreach (var draggedElement in draggedStepElements)
            {
                var targetJob = JobTracker.FocusedJob;
                var newParentStep = parent.Step;
                var draggedStep = draggedElement.Data.Step;
                var newIndex = insertIndex;
                int initialIndex;

                // remove dragged step from their old parents
                var oldParentStepElement = draggedElement.Data.Parent;
                var oldParentStep = oldParentStepElement != null ? oldParentStepElement.Step : null;

                // check if we're dealing with a root
                if (oldParentStep == null)
                {
                    //targetJob.Steps.FindIndex(0, x => x.Equals(draggedStep));
                    initialIndex = targetJob.Steps.IndexOf(draggedStep);
                    targetJob.Steps.RemoveAt(initialIndex);
                }
                else
                {
                    initialIndex = oldParentStep.Children.IndexOf(draggedStep);
                    oldParentStep.Children.RemoveAt(initialIndex);
                }

                if (newIndex > initialIndex)
                    newIndex--;

                // insert dragged steps into new parents
                // check if we're dealing with a root
                if (newParentStep == null)
                {
                    targetJob.Steps.Insert(newIndex, draggedStep);
                }
                else
                {
                    // insert dragged steps into new parent
                    newParentStep.Children.Insert(newIndex, draggedStep);
                }
            }

            JobTracker.SetJobDirty();

            // now do the same thing but for editor
            base.OnDropDraggedElementsAtIndex(draggedRows, parent, insertIndex);
        }

        private static readonly GUIStyle _lineNumberLabelStyle = new GUIStyle(EditorStyles.miniLabel) {alignment = TextAnchor.MiddleRight};

        private void CellGUI(Rect cellRect, TreeViewItem<StepTreeElement> item, JobEditorTreeViewColumn column)
        {
            CenterRectUsingSingleLineHeight(ref cellRect);

            var stepElement = item.Data;
            var isNeutral = stepElement.IsNeutral;
            var rect = cellRect;
            var indentDiff = GetContentIndent(item);

            switch (column)
            {
                case JobEditorTreeViewColumn.LineNumber:

                    if (isNeutral)
                        break;


                    EditorGUI.LabelField(cellRect, _lineNumber.ToString(), _lineNumberLabelStyle);

                    break;
                case JobEditorTreeViewColumn.Description:

                    rect.x += indentDiff;
                    rect.width -= indentDiff;
                    var useEnabledStyle = !isNeutral && stepElement.AllParentsEnabled && stepElement.Enabled;

                    if (isNeutral)
                    {
                        GUI.Label(rect, stepElement.Description, CustomStyles.DescriptionTextNeutralStyle);
                    }
                    else if (!useEnabledStyle)
                    {
                        GUI.Label(rect, stepElement.Description, CustomStyles.DescriptionTextDisabledStyle);
                    }
                    else
                    {
                        GUI.Label(rect, stepElement.Description);
                    }

                    break;
                case JobEditorTreeViewColumn.Enabled:

                    if (isNeutral)
                        break;

                    GUI.enabled = stepElement.AllParentsEnabled && stepElement.Parent.Enabled;

                    rect.x += rect.width / 2 - 8;
                    rect.width = rect.height;
                    stepElement.Enabled = EditorGUI.Toggle(rect, stepElement.Enabled);

                    GUI.enabled = true;

                    break;
                case JobEditorTreeViewColumn.Ignore:

                    if (isNeutral)
                        break;

                    rect.x += rect.width / 2 - 8;
                    rect.width = rect.height;
                    stepElement.IsSuppressed = EditorGUI.Toggle(rect, stepElement.IsSuppressed);

                    break;
                case JobEditorTreeViewColumn.Status:

                    if (isNeutral)
                        break;

                    CustomGUI.RenderBox(rect, new GUIContent(stepElement.Status, "Current status of the Step"),
                        StatusBorderThickness, stepElement.StatusColor, StepStatusBorderColor,
                        CustomStyles.CenteredMiniLabelStyle);

                    break;
                default:
                    throw new ArgumentOutOfRangeException("column", column, null);
            }
        }

        public static MultiColumnHeaderState CreateDefaultMultiColumnHeaderState(float treeViewWidth)
        {
            var columns = new[]
            {
                new MultiColumnHeaderState.Column
                {
                    contextMenuText = "Row Number",
                    headerTextAlignment = TextAlignment.Left,
                    width = 25,
                    canSort = false,
                    minWidth = 25,
                    maxWidth = 25,
                    allowToggleVisibility = true,
                    autoResize = true,
                },
                new MultiColumnHeaderState.Column
                {
                    headerContent = new GUIContent("Description"),
                    headerTextAlignment = TextAlignment.Left,
                    canSort = CanSortColumns,
                    maxWidth = treeViewWidth,
                    width = DescriptionColumnWidth,
                    minWidth = 70,
                    allowToggleVisibility = false,
                    autoResize = true,
                },
                new MultiColumnHeaderState.Column
                {
                    headerContent = new GUIContent(new GUIContent("Enabled", "Whether or not you want to run this Step.")),
                    headerTextAlignment = TextAlignment.Center,
                    canSort = CanSortColumns,
                    width = EnabledColumnWidth,
                    minWidth = EnabledColumnWidth,
                    maxWidth = EnabledColumnWidth,
                    allowToggleVisibility = false,
                    autoResize = true,
                },
                new MultiColumnHeaderState.Column
                {
                    headerContent = new GUIContent("Suppressed", "If enabled, Job will continue running even if this Step failed."),
                    headerTextAlignment = TextAlignment.Center,
                    canSort = CanSortColumns,
                    width = SuppressedColumnWidth,
                    minWidth = SuppressedColumnWidth,
                    maxWidth = SuppressedColumnWidth,
                    allowToggleVisibility = false,
                    autoResize = true,
                },
                new MultiColumnHeaderState.Column
                {
                    headerContent = new GUIContent("Status"),
                    headerTextAlignment = TextAlignment.Right,
                    width = 100,
                    canSort = CanSortColumns,
                    minWidth = 95,
                    maxWidth = 95,
                    allowToggleVisibility = false,
                    autoResize = true,
                },
            };

            Assert.AreEqual(columns.Length, Enum.GetValues(typeof(JobEditorTreeViewColumn)).Length,
                "Number of columns should match number of enum values: You probably forgot to update one of them.");

            var state = new MultiColumnHeaderState(columns);
            return state;
        }

        private void OnSelectedStepChanged(StepTreeElement stepElement)
        {
            SelectedStepElement = stepElement;
            if (SelectedStepChanged != null)
                SelectedStepChanged(stepElement);
        }

        private void OnStepAdded(StepTreeElement stepElement)
        {
            if (StepAdded != null)
                StepAdded(stepElement);
        }

        protected override bool CanMultiSelect(TreeViewItem item)
        {
            return false;
        }
    }
}