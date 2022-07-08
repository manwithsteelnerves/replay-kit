using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using HardCodeLab.RockTomate.Core.Data;
using HardCodeLab.RockTomate.Core.Enums;
using HardCodeLab.RockTomate.Core.Extensions;
using HardCodeLab.RockTomate.Core.Helpers;
using HardCodeLab.RockTomate.Editor.Helpers;
using HardCodeLab.RockTomate.Editor.Styles;

namespace HardCodeLab.RockTomate.Editor.Controls
{
    public class ConditionDrawer : FieldDrawer<Condition>
    {
        private FieldDrawer _fieldDrawer;

        /// <inheritdoc />
        protected override Condition OnRender(GUIContent content, Condition value, FormulaCollection formulaCollection)
        {
            _fieldDrawer = EditorDrawerResolver.GetFieldDrawer(value.ValueField1.ReturnType);

            EditorGUILayout.BeginHorizontal();

            value.ValueField1 = RenderField(value.ValueField1, value.FieldsMode);
            value.OperatorType = RenderOperatorDropdown(value.OperatorType, value.ForbiddenOperators);
            value.ValueField2 = RenderField(value.ValueField2, value.FieldsMode);
            EditorGUILayout.EndHorizontal();

            return value;
        }

        private static OperatorType RenderOperatorDropdown(OperatorType value, OperatorType? forbiddenOperators)
        {
            if (forbiddenOperators == null)
                return (OperatorType)EditorGUILayout.EnumPopup(value);

            var operatorList = Enum.GetValues(typeof(OperatorType)).Cast<OperatorType>()
                .Where(x => (x & forbiddenOperators) == 0).Select(x => x.ToString()).ToArray();

            var displayedOperatorList = operatorList.Select(x => x.SplitCamelCase()).ToArray();

            var selectedOperatorIndex = Array.IndexOf(operatorList, value.ToString());

            selectedOperatorIndex = EditorGUILayout.Popup(selectedOperatorIndex, displayedOperatorList);

            OperatorType newValue;
            if (!operatorList[selectedOperatorIndex].TryParse(out newValue))
                return value;

            return newValue;
        }

        private BaseField RenderField(BaseField field, FieldMode fieldMode)
        {
            var formula = field.Formula;

            if (fieldMode == FieldMode.FormulaOnly)
                formula.Enabled = true;

            EditorGUILayout.BeginHorizontal();

            if (_fieldDrawer != null && !formula.Enabled && fieldMode != FieldMode.FormulaOnly)
            {
                EditorGUI.BeginChangeCheck();

                var value = field.GetValue();
                value = _fieldDrawer.Render(GUIContent.none, value, FormulaCollection.Create(formula));

                if (EditorGUI.EndChangeCheck())
                    field.SetValue(value);
            }
            else
            {
                CustomGUI.RenderFormulaField(GUIContent.none, ref formula);
            }

            if (fieldMode == FieldMode.Default)
            {
                CustomGUI.RenderFormulaToggleButton(ref formula);
            }

            EditorGUILayout.EndHorizontal();

            return field;
        }

        /// <inheritdoc />
        protected override Condition OnRender(Rect rect, GUIContent content, Condition value)
        {
            EditorGUI.LabelField(rect, "Condition drawer not supported like that.");
            return value;
        }
    }
}