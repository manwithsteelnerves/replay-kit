using System;
using UnityEngine;
using UnityEditor;
using UnityEditor.IMGUI.Controls;
using System.Collections.Generic;
using HardCodeLab.RockTomate.Core.Steps;
using HardCodeLab.RockTomate.Editor.Controls;
using HardCodeLab.RockTomate.Editor.Managers;
using HardCodeLab.RockTomate.Editor.Delegates;

namespace HardCodeLab.RockTomate.Editor.Windows
{
    public class StepListEditor : BaseEditor
    {
        private static readonly string TargetJobPathPrefsKey = string.Format("{0}_{1}", "JobEditorWindow", "TargetJobPath");
        private static int _idCounter;

        private TreeViewState _treeViewState;
        private MultiColumnHeaderState _multiColumnHeaderState;

        private StepsTreeView _treeView;

        public event StepTreeViewDelegates.TreeViewStepEvent SelectedStepChanged
        {
            add { _treeView.SelectedStepChanged += value; }
            remove { _treeView.SelectedStepChanged -= value; }
        }

        /// <summary>
        /// Gets and sets a path where Target job is located.
        /// </summary>
        public string TargetJobPath
        {
            get
            {
                if (string.IsNullOrEmpty(TargetJobPath))
                    TargetJobPath = EditorPrefs.GetString(TargetJobPathPrefsKey);

                return TargetJobPath;
            }
            set
            {
                TargetJobPath = value;
                EditorPrefs.SetString(TargetJobPathPrefsKey, value);
            }
        }

        /// <inheritdoc />
        public StepListEditor(Action initializationCallback = null)
            : base(initializationCallback)
        {
        }

        public void CreateAndInsertStep(Type stepType)
        {
            if (_treeView == null)
                return;
            
            _treeView.CreateAndInsertStep(stepType);
        }

        /// <inheritdoc />
        protected override void OnGUI(Rect rect)
        {
            if (JobTracker.FocusedJob == null)
                return;

            _treeView.OnGUI(rect);
        }

        /// <inheritdoc />
        protected override void OnInit(Rect rect)
        {
            _idCounter = 0;

            if (_treeViewState == null)
                _treeViewState = new TreeViewState();

            bool firstInit = _multiColumnHeaderState == null;

            var headerState = StepsTreeView.CreateDefaultMultiColumnHeaderState(rect.width);

            if (MultiColumnHeaderState.CanOverwriteSerializedFields(_multiColumnHeaderState, headerState))
                MultiColumnHeaderState.OverwriteSerializedFields(_multiColumnHeaderState, headerState);
            _multiColumnHeaderState = headerState;

            var multiColumnHeader = new StepTreeViewColumnHeader(headerState);
            if (firstInit)
                multiColumnHeader.ResizeToFit();

            var treeModel = new TreeModel<StepTreeElement>(GetData());

            _treeView = new StepsTreeView(_treeViewState, multiColumnHeader, treeModel);
            _treeView.StepAdded += step => { JobTracker.SetJobDirty(); };
            _treeView.TreeModel.ModelChanged += JobTracker.SetJobDirty;
            JobTracker.FocusedJobChanged += isNewJob =>
            {
                _treeView.TreeModel = new TreeModel<StepTreeElement>(GetData());
                _treeView.Reload();
            };
        }

        private static IList<StepTreeElement> GetData()
        {
            var steps = JobTracker.FocusedJob != null
                ? JobTracker.FocusedJob.Steps
                : new List<Step>();

            var stepElements = new List<StepTreeElement> { StepTreeElement.Root() };
            _idCounter = 0;

            foreach (var step in steps)
            {
                if (step == null)
                    continue;

                stepElements.AddRange(GetStepData(step, 0));
            }

            return stepElements;
        }

        public void ExpandAll()
        {
            if (_treeView != null)
                _treeView.ExpandAll();
        }

        public void CollapseAll()
        {
            if (_treeView != null)
                _treeView.CollapseAll();
        }

        private static IEnumerable<StepTreeElement> GetStepData(Step step, int depth)
        {
            var stepElements = new List<StepTreeElement>
            {
                new StepTreeElement(++_idCounter, depth, step)
            };

            if (!step.AllowChildren)
                return stepElements;

            foreach (var child in step.InnerScope.Steps)
            {
                stepElements.AddRange(GetStepData(child, depth + 1));
            }

            return stepElements;
        }
    }
}