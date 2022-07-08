using UnityEditor;
using UnityEngine;
using HardCodeLab.RockTomate.Core.Data;
using HardCodeLab.RockTomate.Core.Steps;
using HardCodeLab.RockTomate.Core.Managers;
using HardCodeLab.RockTomate.Core.Metadata;
using HardCodeLab.RockTomate.Editor.Styles;
using HardCodeLab.RockTomate.Editor.Managers;

namespace HardCodeLab.RockTomate.Editor.Inspectors
{
    /// <summary>
    /// Used to render step properties
    /// </summary>
    [CustomEditor(typeof(StepWrapper))]
    public class StepPropertiesCustomInspector : UnityEditor.Editor
    {
        private StepMetadata SelectedStepMetadata
        {
            get
            {
                if (SelectedStep == null)
                    return null;

                return SelectedStep.StepMetadata;
            }
        }

        private StepWrapper StepWrapper
        {
            get { return (StepWrapper)target; }
        }

        /// <summary>
        /// Step which properties will be rendered.
        /// </summary>
        private Step SelectedStep
        {
            get { return StepWrapper.Step; }
        }

        private void RenderStepProperties()
        {
            var drawer = EditorDrawerResolver.GetStepDrawer(SelectedStep.GetType());
            drawer.DrawerWidth = EditorGUIUtility.currentViewWidth;
            drawer.Render(SelectedStep);
        }

        private void RenderStepDescription()
        {
            if (SelectedStep == null)
                return;

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            // render step name
            EditorGUILayout.LabelField(SelectedStepMetadata.Name, EditorStyles.largeLabel, GUILayout.Height(20));

            // render step description
            if (!string.IsNullOrEmpty(SelectedStepMetadata.Description))
                EditorGUILayout.LabelField(SelectedStepMetadata.Description, CustomStyles.WordWrapMiniLabelStyle);

            EditorGUILayout.EndVertical();
        }

        /// <inheritdoc />
        public override void OnInspectorGUI()
        {
            if (JobSessionController.IsSessionRunning)
            {
                EditorGUILayout.HelpBox("Cannot modify Step properties while Job is running!", MessageType.Warning);
            }

            GUI.enabled = !JobSessionController.IsSessionRunning;

            if (SelectedStep != null && JobTracker.FocusedJob != null)
            {
                RenderStepDescription();
                RenderStepProperties();
            }

            GUI.enabled = true;
        }

        /// <inheritdoc />
        protected override void OnHeaderGUI()
        {
        }

        /// <inheritdoc />
        public override bool RequiresConstantRepaint()
        {
            return true;
        }

        private void OnEnable()
        {
            StepTracker.OnStepDeselected += guid =>
            {
                if (SelectedStep == null || SelectedStep.Id == guid)
                {
                    StepWrapper.Step = null;
                }
            };

            JobTracker.FocusedJobChanged += isNewJob =>
            {
                if (isNewJob)
                {
                    StepWrapper.Step = null;
                }
            };
        }
    }
}