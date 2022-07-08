using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using HardCodeLab.RockTomate.Core.Steps;
using HardCodeLab.RockTomate.Core.Logging;
using HardCodeLab.RockTomate.Core.Metadata;
using HardCodeLab.RockTomate.Core.Extensions;

namespace HardCodeLab.RockTomate.Core.Data
{
    /// <summary>
    /// Used to manage multiple formulas and evaluate value from them.
    /// </summary>
    [Serializable]
    public class FormulaCollection
    {
        /// <summary>
        /// Main formula. This is what normally used if target type is not a list/array
        /// </summary>
        public Formula MainFormula;

        /// <summary>
        /// Sub-formulas. These are used to evaluate items of array/collections.
        /// </summary>
        public List<Formula> ChildFormulas = new List<Formula>();

        /// <summary>
        /// Determines whether this formula collection has a formula enabled (root or child).
        /// </summary>
        public bool Enabled
        {
            get
            {
                if (MainFormula.Enabled)
                    return true;

                if (ChildFormulas.Count == 0)
                    return false;

                return ChildFormulas.Any(x => x.Enabled);
            }
        }

        /// <inheritdoc />
        private FormulaCollection(Formula mainFormula)
        {
            MainFormula = mainFormula;
        }

        public static FormulaCollection Create(Formula rootFormula)
        {
            return new FormulaCollection(rootFormula);
        }

        /// <summary>
        /// Tries to set data of the field.
        /// </summary>
        /// <param name="step">Step associated with this formula collection</param>
        /// <param name="fieldMetadata">Target field metadata that will be affected</param>
        /// <param name="context">Job context.</param>
        /// <returns>Returns true if data was set successfully. Returns false, if it failed to do so.</returns>
        public bool TryEvaluate(Step step, FieldMetadata fieldMetadata, JobContext context = null)
        {
            if (!Enabled)
                return true;

            // if the target type is not a collection, then evaluate only root formula and return its value
            if (MainFormula.Enabled)
            {
                object evaluatedResult;
                var isSuccess = MainFormula.TryEvaluate(out evaluatedResult, context);

                if (!isSuccess)
                    return false;

                fieldMetadata.SetValue(step, evaluatedResult);
                return true;
            }

            var itemType = fieldMetadata.ReturnType.GetListItemType();
            var listType = typeof(List<>).MakeGenericType(itemType);
            var itemList = (IList)Activator.CreateInstance(listType, (IEnumerable)fieldMetadata.GetValue(step));
            var newList = (IList)Activator.CreateInstance(listType);

            for (var i = 0; i < itemList.Count; i++)
            {
                // increment by 1 and check if formula exists
                if (i == ChildFormulas.Count)
                    break;

                // check if formula is actually enabled
                var itemFormula = ChildFormulas[i];
                if (!itemFormula.Enabled)
                {
                    newList.Add(itemList[i]);
                    continue;
                }

                itemFormula.TargetType = typeof(IEnumerable<object>);

                object itemResult;
                if (!itemFormula.TryEvaluate(out itemResult, context))
                {
                    RockLog.WriteLine(step, LogTier.Error, string.Format("Failed to evaluate formula for collection field \"{0}\" at index {1}", fieldMetadata.DisplayName, i));
                    return false;
                }

                newList.AddRange((IEnumerable)itemResult);
            }

            // create a new type depending on whether return type is an array of list
            var newListValue = fieldMetadata.ReturnType.IsArray
                ? itemType.MakeArray(newList)
                : newList;

            // set field value
            fieldMetadata.SetValue(step, newListValue);
            return true;
        }
    }
}