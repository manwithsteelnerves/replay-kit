using UnityEngine;
using UnityEditor;
using HardCodeLab.RockTomate.Core.Data;
using HardCodeLab.RockTomate.Core.Enums;
using HardCodeLab.RockTomate.Core.Steps;
using HardCodeLab.RockTomate.Core.Managers;
using HardCodeLab.RockTomate.Core.Metadata;
using HardCodeLab.RockTomate.Editor.Helpers;
using HardCodeLab.RockTomate.Core.Extensions;
using HardCodeLab.RockTomate.Editor.Managers;
using HardCodeLab.RockTomate.Core.Preferences;

namespace HardCodeLab.RockTomate.Editor.Controls
{
    /// <summary>
    /// A super-class for drawing step editor controls
    /// </summary>
    public class StepDrawer
    {
        /// <summary>
        /// How much of gap is there between edges of the window
        /// </summary>
        private const float FieldTypeToolbarHorizontalMargin = 50;

        private float FieldTypeToolbarWidth
        {
            get { return DrawerWidth - FieldTypeToolbarHorizontalMargin * 2; }
        }

        private FieldType _currentFieldType = FieldType.Input;

        private FieldType CurrentFieldType
        {
            get { return _currentFieldType; }
            set
            {
                if (_currentFieldType == value)
                    return;

                _currentFieldType = value;
                GUIUtility.keyboardControl = 0;
            }
        }

        private static readonly string[] FieldTypeToolbarOptions = { "Input Fields", "Output Fields" };

        /// <summary>
        /// Gets a default step drawer.
        /// </summary>
        public static readonly StepDrawer Default = new StepDrawer();

        /// <summary>
        /// Width of the drawer. Anything below 0 will assume the whole width.
        /// </summary>
        public float DrawerWidth = -1;

        /// <summary>
        /// Renders the default step controls.
        /// </summary>
        /// <param name="step">Step which will be modified</param>
        public virtual void Render(Step step)
        {
            var stepMetadata = StepMetadataManager.GetMetadata(step.GetType());

            EditorGUI.BeginChangeCheck();

            RenderBaseFields(step, stepMetadata);

            if (stepMetadata.HasFields)
            {
                RenderStepFields(step, stepMetadata);
            }

            if (EditorGUI.EndChangeCheck())
                JobTracker.SetJobDirty();
        }

        protected virtual void RenderStepFields(Step step, StepMetadata stepMetadata)
        {
            EditorGUILayout.Space();

            RenderFieldTypeToolbar(stepMetadata);

            if (stepMetadata.HasOnlyInputFields || CurrentFieldType == FieldType.Input)
            {
                RenderInputFields(step, stepMetadata);
            }

            if (stepMetadata.HasOnlyOutputFields || CurrentFieldType == FieldType.Output)
            {
                RenderOutputFields(step, stepMetadata);
            }
        }

        protected virtual void RenderFieldTypeToolbar(StepMetadata stepMetadata)
        {
            EditorGUILayout.BeginHorizontal();
            GUILayout.FlexibleSpace();

            if (stepMetadata.HasOnlyOutputFields)
            {
                GUILayout.Toolbar(0, new[] { "Output Fields" }, GUILayout.Width(FieldTypeToolbarWidth));
            }
            else if (stepMetadata.HasOnlyInputFields)
            {
                GUILayout.Toolbar(0, new[] { "Input Fields" }, GUILayout.Width(FieldTypeToolbarWidth));
            }
            else if (stepMetadata.HasFields)
            {
                CurrentFieldType = (FieldType)GUILayout.Toolbar((int)CurrentFieldType, FieldTypeToolbarOptions, GUILayout.Width(FieldTypeToolbarWidth));
            }

            GUILayout.FlexibleSpace();
            EditorGUILayout.EndHorizontal();
        }

        protected virtual void RenderBaseFields(Step step, StepMetadata stepMetadata)
        {
            EditorGUILayout.PrefixLabel("Notes");
            step.Notes = EditorGUILayout.TextField(step.Notes, EditorStyles.textArea, GUILayout.Height(RTPreferences.Data.NotesFieldHeight));
        }

        /// <summary>
        /// Renders input fields of the step
        /// </summary>
        /// <param name="step">Step which input fields will be rendered.</param>
        /// <param name="stepMetadata">Step metadata.</param>
        protected virtual void RenderInputFields(Step step, StepMetadata stepMetadata)
        {
            if (stepMetadata.InputFields.Count == 0)
                return;

            foreach (var fieldKeyPair in stepMetadata.CategorizedInputFields)
            {
                var category = fieldKeyPair.Key;
                var inputFields = fieldKeyPair.Value;

                RenderFieldCategoryHeader(category);

                foreach (var inputField in inputFields)
                {
                    FormulaCollection formulaCollection;
                    if (!step.Formulas.TryGetValue(inputField.InternalName, out formulaCollection))
                        continue;

                    RenderInputField(step, inputField, formulaCollection, inputField.GetValue(step));
                }
            }
        }

        /// <summary>
        /// Renders output fields of the step
        /// </summary>
        /// <param name="step">Step which output fields will be rendered.</param>
        /// <param name="stepMetadata">Step metadata.</param>
        protected virtual void RenderOutputFields(Step step, StepMetadata stepMetadata)
        {
            if (stepMetadata.OutputFields.Count == 0)
                return;

            foreach (var fieldKeyPair in stepMetadata.CategorizedOutputFields)
            {
                var category = fieldKeyPair.Key;
                var outputFields = fieldKeyPair.Value;

                RenderFieldCategoryHeader(category);

                foreach (var outputField in outputFields)
                {
                    OutputFieldData outputFieldData;
                    if (!step.OutputFieldData.TryGetValue(outputField.InternalName, out outputFieldData))
                        continue;

                    RenderOutputField(outputField, outputFieldData);
                }
            }
        }

        private static void RenderInputField(Step step, FieldMetadata inputField, FormulaCollection formulaCollection, object currentValue)
        {
            var formula = formulaCollection.MainFormula;
            var displayName = inputField.IsRequired
                ? string.Format("{0} *", inputField.DisplayName)
                : inputField.DisplayName;

            var tooltip = string.Format("- {0} -\n{1}", inputField.ReturnType.GetPrettyTypeName(), inputField.Tooltip).Trim('\n');
            var guiContent = new GUIContent(displayName, tooltip);

            switch (inputField.Mode)
            {
                case FieldMode.FormulaOnly:
                    formula.Enabled = true;
                    break;
                case FieldMode.NoFormula:
                    formula.Enabled = false;
                    break;
            }

            EditorGUILayout.BeginHorizontal();

            if (formula.Enabled)
                CustomGUI.RenderFormulaField(guiContent, ref formula);

            if (!formula.Enabled && inputField.Mode != FieldMode.FormulaOnly)
            {
                var field = EditorDrawerResolver.GetFieldDrawer(inputField.ReturnType);
                if (field == null)
                {
                    EditorGUILayout.LabelField(string.Format("Couldn't render field for \"{0}\" object!", inputField.Name), EditorStyles.miniLabel);
                }
                else
                {
                    EditorGUI.BeginChangeCheck();

                    field.ReturnType = inputField.ReturnType;
                    var newValue = field.Render(guiContent, currentValue, formulaCollection);

                    if (EditorGUI.EndChangeCheck())
                        inputField.SetValue(step, newValue);
                }
            }

            if (inputField.Mode != FieldMode.NoFormula)
            {
                CustomGUI.RenderFormulaToggleButton(ref formula);
            }

            EditorGUILayout.EndHorizontal();
        }

        protected static void RenderVariableField(BaseField variableField)
        {
            var guiContent = new GUIContent(variableField.Name);
            var variableFieldDrawer = EditorDrawerResolver.GetFieldDrawer(variableField.ReturnType);

            EditorGUI.BeginChangeCheck();

            variableFieldDrawer.ReturnType = variableField.ReturnType;
            variableFieldDrawer.Render(guiContent, variableField);

            if (EditorGUI.EndChangeCheck())
                JobTracker.SetJobDirty();
        }

        private static void RenderOutputField(FieldMetadata outputField, OutputFieldData outputFieldData)
        {
            var guiContent = new GUIContent(outputField.DisplayName,
                string.Format("- {0} -\n{1}", outputField.ReturnType.GetPrettyTypeName(), outputField.Tooltip).Trim('\n'));

            outputFieldData.Content = EditorGUILayout.TextField(guiContent, outputFieldData.Content);
        }

        private static void RenderFieldCategoryHeader(string name)
        {
            if (name.IsNullOrWhiteSpace())
                return;

            EditorGUILayout.Space();
            EditorGUILayout.LabelField(name, EditorStyles.boldLabel);
        }
    }
}