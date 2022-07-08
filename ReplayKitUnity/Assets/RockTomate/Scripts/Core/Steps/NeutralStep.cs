using System.Collections;
using HardCodeLab.RockTomate.Core.Data;

namespace HardCodeLab.RockTomate.Core.Steps
{
    /// <summary>
    /// Neutral steps do nothing.
    /// This is generally used for Steps that do not carry any functional purpose and therefore are always skipped.
    /// </summary>
    public abstract class NeutralStep : Step
    {
        /// <inheritdoc />
        protected override IEnumerator OnExecute(JobContext context)
        {
            IsSuccess = true;
            yield return null;
        }
    }
}