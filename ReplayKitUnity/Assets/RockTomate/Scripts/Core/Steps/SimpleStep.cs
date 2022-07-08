using System;
using System.Collections;
using HardCodeLab.RockTomate.Core.Data;
using HardCodeLab.RockTomate.Core.Logging;

namespace HardCodeLab.RockTomate.Core.Steps
{
    /// <inheritdoc />
    /// <summary>
    /// Responsible for executing a step.
    /// </summary>
    [Serializable]
    public abstract class SimpleStep : Step
    {
        protected override IEnumerator OnExecute(JobContext context)
        {
            IsSuccess = StartStep();
            yield return null;
        }

        /// <summary>
        /// Starts an action
        /// </summary>
        /// <returns>Returns true if action was successfully executed.</returns>
        private bool StartStep()
        {
            bool isSuccess;
            try
            {
                isSuccess = OnStepStart();
            }
            catch (Exception ex)
            {
                RockLog.LogException(this, ex);
                isSuccess = false;
            }

            return isSuccess;
        }

        /// <summary>
        /// Called when action is about to begin.
        /// </summary>
        /// <returns>Returns true if action was successfully executed.</returns>
        protected abstract bool OnStepStart();
    }
}