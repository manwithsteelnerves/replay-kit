using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using HardCodeLab.RockTomate.Core.Data;
using HardCodeLab.RockTomate.Core.Steps;

namespace HardCodeLab.RockTomate.Editor.Managers
{
    /// <summary>
    /// Used to track a currently selected step.
    /// </summary>
    public class StepTracker : UnityEditor.AssetModificationProcessor
    {
        private static readonly Dictionary<Guid, StepWrapper> CreatedStepWrappers = new Dictionary<Guid, StepWrapper>();

        public delegate void StepDeselectionEvent(Guid guid);
        public static event EventHandler OnStepSelectionLost;
        public static event StepDeselectionEvent OnStepDeselected;

        public static Step SelectedStep
        {
            get
            {
                var stepWrapper = Selection.activeObject as StepWrapper;
                if (stepWrapper == null)
                    return null;

                return stepWrapper.Step;
            }
            set
            {
                if (value == null)
                {
                    Selection.SetActiveObjectWithContext(null, null);
                    return;
                }

                StepWrapper stepWrapper;
                if (!CreatedStepWrappers.TryGetValue(value.Id, out stepWrapper))
                {
                    stepWrapper = ScriptableObject.CreateInstance<StepWrapper>();
                    stepWrapper.Step = value;
                    CreatedStepWrappers.Add(value.Id, stepWrapper);
                }

                Selection.SetActiveObjectWithContext(stepWrapper, null);
            }
        }

        public static void DeselectStep(Guid id)
        {
            if (!CreatedStepWrappers.ContainsKey(id))
                return;

            CreatedStepWrappers.Remove(id);

            if (OnStepDeselected != null)
                OnStepDeselected.Invoke(id);
        }

        [InitializeOnLoadMethod]
        private static void EventsSubscribe()
        {
            Selection.selectionChanged += OnSelectionChanged;
            JobTracker.FocusedJobChanged += OnJobChanged;
        }

        private static void OnJobChanged(bool isNewJob)
        {
            CreatedStepWrappers.Clear();
            if (isNewJob)
                SelectedStep = null;
        }

        private static void OnSelectionChanged()
        {
            var stepWrapper = Selection.activeObject as StepWrapper;
            if (stepWrapper == null)
            {
                if (OnStepSelectionLost != null)
                    OnStepSelectionLost.Invoke(null, EventArgs.Empty);
            }
        }
    }
}