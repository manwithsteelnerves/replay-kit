using System;
using UnityEditor;
using System.Linq;
using UnityEngine;
using HardCodeLab.RockTomate.Core.Data;
using HardCodeLab.RockTomate.Editor.Helpers;
using HardCodeLab.RockTomate.Core.Extensions;

namespace HardCodeLab.RockTomate.Editor.Controls
{
    public abstract class FieldDrawer
    {
        public Type ReturnType;

        public abstract void Render(GUIContent content, BaseField field);

        public abstract void Render(Rect rect, GUIContent content, BaseField field);

        public abstract object Render(GUIContent content, object value, FormulaCollection formulaCollection);

        public abstract object Render(Rect rect, GUIContent content, object value, FormulaCollection formulaCollection);
    }

    /// <summary>
    /// Responsible for rendering a field as well as formula
    /// </summary>
    public abstract class FieldDrawer<T> : FieldDrawer
    {
        protected FieldDrawer()
        {
            ReturnType = typeof(T);
        }

        /// <summary>
        /// Renders the field.
        /// </summary>
        /// <returns>Returns a resultant value.</returns>
        public override object Render(GUIContent content, object value, FormulaCollection formulaCollection)
        {
            var result = OnRender(content, (T)value, formulaCollection);
            ProcessMouseEvents(GUILayoutUtility.GetLastRect());

            return result;
        }

        /// <summary>
        /// Renders the field on specific rect.
        /// </summary>
        /// <returns>Returns a resultant value.</returns>
        public override object Render(Rect rect, GUIContent content, object value, FormulaCollection formulaCollection)
        {
            var result = OnRender(rect, content, (T)value);
            ProcessMouseEvents(rect);
            return result;
        }

        /// <inheritdoc />
        public override void Render(Rect rect, GUIContent content, BaseField field)
        {
            if (field.GetValue() == null)
            {
                field.SetValue(typeof(T).MakeDefaultValue());
                GUI.changed = true;
            }

            ReturnType = field.ReturnType;

            const float controlsSpacing = 2;
            var formulaButtonSize = EditorGUIUtility.singleLineHeight;
            var formula = field.Formula;
            var fieldRect = new Rect(rect.position, new Vector2(rect.width - formulaButtonSize - controlsSpacing, rect.height));
            var formulaButtonRect = new Rect(new Vector2(rect.x + rect.width - formulaButtonSize + controlsSpacing, rect.y),
                Vector2.one * formulaButtonSize);

            if (!field.UseFormula)
            {
                EditorGUI.BeginChangeCheck();

                var newValue = Render(fieldRect, content, field.GetValue(), FormulaCollection.Create(formula));

                if (EditorGUI.EndChangeCheck())
                    field.SetValue(newValue);
            }
            else
            {
                CustomGUI.RenderFormulaField(fieldRect, content, ref formula);
            }

            CustomGUI.RenderFormulaToggleButton(formulaButtonRect, ref formula);

            ProcessMouseEvents(rect);
        }

        /// <inheritdoc />
        public override void Render(GUIContent content, BaseField field)
        {
            if (field.GetValue() == null)
            {
                if (field.ReturnType.IsValueType)
                {
                    field.SetValue(typeof(T).MakeDefaultValue());
                    GUI.changed = true;
                }
            }

            ReturnType = field.ReturnType;
            var formula = field.Formula;

            var rect = EditorGUILayout.BeginHorizontal();

            if (!field.UseFormula)
            {
                EditorGUI.BeginChangeCheck();

                var newValue = Render(content, field.GetValue(), FormulaCollection.Create(formula));

                if (EditorGUI.EndChangeCheck())
                    field.SetValue(newValue);
            }
            else
            {
                CustomGUI.RenderFormulaField(content, ref formula);
            }

            CustomGUI.RenderFormulaToggleButton(ref formula);
            EditorGUILayout.EndHorizontal();

            ProcessMouseEvents(rect);
        }

        private void ProcessMouseEvents(Rect fieldRect)
        {
            var currentEvent = Event.current;

            if (!fieldRect.Contains(currentEvent.mousePosition))
                return;

            switch (currentEvent.type)
            {
                case EventType.DragUpdated:
                    DragAndDrop.visualMode = DragAndDropVisualMode.Generic;
                    break;

                case EventType.DragPerform:

                    OnDragDone();
                    break;

            }
        }

        protected virtual void OnDragDone()
        {
            var objectReferences = DragAndDrop.objectReferences;
            if (objectReferences == null)
                return;
        }

        /// <summary>
        /// Called when field is being rendered.
        /// </summary>
        /// <returns>Returns a resultant value.</returns>
        protected abstract T OnRender(GUIContent content, T value, FormulaCollection formulaCollection);

        /// <summary>
        /// Called when field is being rendered.
        /// </summary>
        /// <param name="rect">Rect where field will be rendered.</param>
        /// <param name="content">Label of the field.</param>
        /// <param name="value">Initial value of the field.</param>
        /// <returns></returns>
        protected abstract T OnRender(Rect rect, GUIContent content, T value);
    }
}