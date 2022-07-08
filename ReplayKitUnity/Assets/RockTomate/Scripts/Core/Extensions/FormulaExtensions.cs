using HardCodeLab.RockTomate.Core.Data;

namespace HardCodeLab.RockTomate.Core.Extensions
{
    public static class FormulaExtensions
    {
        public static bool IsCollectionValid(this FormulaCollection formulaCollection)
        {
            if (formulaCollection.MainFormula.Enabled)
                return formulaCollection.MainFormula.IsValid();

            if (formulaCollection.ChildFormulas.Count == 0)
                return true;

            foreach (var childFormula in formulaCollection.ChildFormulas)
            {
                if (!childFormula.IsValid())
                    return false;
            }

            return true;
        }

        public static bool IsValid(this Formula formula)
        {
            if (formula.Enabled && formula.Content.IsNullOrWhiteSpace())
                return false;

            return true;
        }
    }
}