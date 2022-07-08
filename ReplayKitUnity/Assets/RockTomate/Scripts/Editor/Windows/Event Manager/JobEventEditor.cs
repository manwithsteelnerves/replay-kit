using System.Linq;
using System.Text;
using UnityEngine;
using UnityEditor;
using HardCodeLab.RockTomate.Core.Data;
using HardCodeLab.RockTomate.Core.Managers;
using HardCodeLab.RockTomate.Core.Metadata;
using HardCodeLab.RockTomate.Editor.Helpers;
using HardCodeLab.RockTomate.Editor.Controls;

namespace HardCodeLab.RockTomate.Editor.Windows
{
    /// <summary>
    /// Responsible for rendering GUI for <see cref="JobEvent"/> instance.
    /// </summary>
    public static class JobEventEditor
    {
        private static Vector2 _scrollView = Vector2.zero;
        private static readonly ConditionCollectionDrawer ConditionDrawer = new ConditionCollectionDrawer();

        /// <summary>
        /// Renders specified <see cref="JobEvent"/> settings.
        /// Note that it must be wrapped in BeginArea and EndArea functions to work properly.
        /// </summary>
        /// <param name="rect">Rect of an area where it will be rendered.</param>
        /// <param name="eventMetadata">Event metadata.</param>
        /// <param name="jobEvent">Job event.</param>
        public static void Render(Rect rect, EventMetadata eventMetadata, JobEvent jobEvent)
        {
            Job job;
            if (!JobLocator.TryGetJob(jobEvent.JobId, out job))
            {
                CustomGUI.RenderCenteredErrorMessage(rect, "This Job does not exist anymore. Delete it from the list.");
                return;
            }

            GUILayout.BeginArea(rect);
            EditorGUILayout.BeginVertical();

            EditorGUILayout.LabelField("Job Execution Properties", EditorStyles.largeLabel, GUILayout.MinHeight(20));

            ListAvailableVariables(eventMetadata);
            EditorGUILayout.Space();
            
            _scrollView = EditorGUILayout.BeginScrollView(_scrollView);

            RenderConditionEditor(jobEvent, eventMetadata);
            RenderVariableOverridingEditor(jobEvent, eventMetadata);

            EditorGUILayout.EndScrollView();
            EditorGUILayout.EndVertical();
            GUILayout.EndArea();
        }

        private static void ListAvailableVariables(EventMetadata eventMetadata)
        {
            EditorGUILayout.HelpBox("You can use Root variables in formulas.", MessageType.Info);

            if (eventMetadata.Parameters.Length > 0)
            {
                var stringBuilder = new StringBuilder("Additionally available variables:\n");

                foreach (var parameter in eventMetadata.Parameters)
                {
                    stringBuilder.AppendFormat("\n%{0}% : {1} - {2}", parameter.Name, parameter.Type.Name, parameter.Description);
                }

                EditorGUILayout.HelpBox(stringBuilder.ToString(), MessageType.None);
            }
        }

        private static void RenderConditionEditor(JobEvent jobEvent, EventMetadata eventMetadata)
        {
            jobEvent.ConditionsEnabled = EditorGUILayout.ToggleLeft(new GUIContent("Execution Conditions", "You can specify custom conditions for invocation of this Job."), 
                jobEvent.ConditionsEnabled, EditorStyles.boldLabel, GUILayout.ExpandWidth(false));

            if (!jobEvent.ConditionsEnabled)
                return;

            jobEvent.Conditions = (ConditionCollection) ConditionDrawer.Render(GUIContent.none, jobEvent.Conditions,
                jobEvent.ConditionFormulaCollection);
        }

        private static void RenderVariableOverridingEditor(JobEvent jobEvent, EventMetadata eventMetadata)
        {
            jobEvent.VariableOverridingEnabled = EditorGUILayout.ToggleLeft(new GUIContent("Variable Overriding", "Override job variables before executing it"),
                jobEvent.VariableOverridingEnabled, EditorStyles.boldLabel, GUILayout.ExpandWidth(false));

            if (!jobEvent.VariableOverridingEnabled)
                return;

            if (GUILayout.Button(new GUIContent("Add Override...", "Select which variable to override")))
                ShowAddJobVariableContextMenu(jobEvent);

            if (jobEvent.VariableOverrides.Count == 0)
                EditorGUILayout.HelpBox("No variable overrides specified.", MessageType.Info);
            
            // list all variable overrides
            for (var i = 0; i < jobEvent.VariableOverrides.Count; i++)
            {
                var variableOverride = jobEvent.VariableOverrides[i];

                EditorGUILayout.BeginHorizontal();

                if (!variableOverride.IsCustom)
                {
                    var fieldDrawer = EditorDrawerResolver.GetFieldDrawer(variableOverride.ValueField.ReturnType);
                    EditorGUILayout.LabelField(variableOverride.VariableName, GUILayout.Width(200));
                    fieldDrawer.Render(GUIContent.none, variableOverride.ValueField);
                }
                else
                {
                    var formula = variableOverride.ValueField.Formula;
                    variableOverride.VariableName = EditorGUILayout.TextField(variableOverride.VariableName, GUILayout.Width(200));
                    CustomGUI.RenderFormulaField(GUIContent.none, ref formula);
                }

                if (GUILayout.Button("-", EditorStyles.miniButton, GUILayout.Width(EditorGUIUtility.singleLineHeight), GUILayout.Height(EditorGUIUtility.singleLineHeight)))
                    RemoveVariableOverride(jobEvent, i);

                EditorGUILayout.EndHorizontal();
            }
        }

        private static void ShowAddJobVariableContextMenu(JobEvent jobEvent)
        {
            Job job;
            if (!JobLocator.TryGetJob(jobEvent.JobId, out job))
                return;

            var menu = new GenericMenu();

            int availableVariables = 0;
            
            foreach (var jobVariable in job.Variables)
            {
                var variable = jobVariable;

                // do not show variable if it's already been added
                if (jobEvent.VariableOverrides.Any(x => x.VariableName == variable.Name))
                    continue;

                menu.AddItem(new GUIContent(string.Format("{0} : {1}", variable.Name, variable.ReturnType.Name)), false, () =>
                {
                    AddVariableOverride(jobEvent, variable);
                });

                availableVariables++;
            }

            if (job.Variables.Count <= 0 || availableVariables <= 0)
                menu.AddDisabledItem(new GUIContent("No Job Variables"));

            menu.AddSeparator(string.Empty);
            
            menu.AddItem(new GUIContent("Custom Variable"), false, () =>
            {
                var newVariable = Field<object>.Create("custom_variable", null, typeof(object), true);
                AddVariableOverride(jobEvent, newVariable, true);
            });
            
            menu.ShowAsContext();
        }

        private static void AddVariableOverride(JobEvent jobEvent, BaseField variableField, bool isCustom = false)
        {
            jobEvent.VariableOverrides.Add(VariableOverride.Create(variableField.Name, variableField.ReturnType, isCustom));
        }
        
        private static void RemoveVariableOverride(JobEvent jobEvent, int index)
        {
            jobEvent.VariableOverrides.RemoveAt(index);
        }
    }
}