using System.Collections;
using HardCodeLab.RockTomate.Core.Enums;

namespace HardCodeLab.RockTomate.Core.Delegates
{
    /// <summary>
    /// Delegate for action-related events.
    /// </summary>
    /// <param name="status">Status of the step when it finished.</param>
    /// <param name="request">Request this Step may have for the Job Session.</param>
    public delegate IEnumerator StepEvent(StepStatus status, StepRequest request = StepRequest.None);

    /// <summary>
    /// Delegate for scope-related events.
    /// </summary>
    public delegate IEnumerator ScopeEvent(StepRequest request = StepRequest.None);

    /// <summary>
    /// Delegate for status-related events.
    /// </summary>
    /// <param name="status">The status.</param>
    public delegate IEnumerator StepStateEvent(StepStatus status);
}