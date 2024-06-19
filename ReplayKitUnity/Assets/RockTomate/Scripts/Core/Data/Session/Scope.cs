using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using HardCodeLab.RockTomate.Core.Data;
using HardCodeLab.RockTomate.Core.Enums;
using HardCodeLab.RockTomate.Core.Delegates;
using HardCodeLab.RockTomate.Core.Coroutines;
using HardCodeLab.RockTomate.Core.Logging;

namespace HardCodeLab.RockTomate.Core.Steps
{
    /// <summary>
    /// Scope may have different job context such as current iteration of the loop
    /// </summary>
    [Serializable]
    public class Scope
    {
        [SerializeField]
        private int _currentIndex = -1;

        [SerializeField]
        private bool _breakpointHit;

        /// <summary>
        /// Check whether this Scope has a next step available for execution.
        /// </summary>
        public bool CanExecuteNextStep
        {
            get
            {
                int nextStepIndex = CurrentIndex + 1;

                if (nextStepIndex < 0)
                    return false;

                return (nextStepIndex < Steps.Count);
            }
        }

        /// <summary>
        /// The current index of a currently running Step.
        /// </summary>
        public int CurrentIndex
        {
            get { return _currentIndex; }
            private set { _currentIndex = value; }
        }

        /// <summary>
        /// Gets the current step of the iteration.
        /// </summary>
        public Step CurrentStep
        {
            get
            {
                if (CurrentIndex == -1)
                    return null;

                if (CurrentIndex >= Steps.Count)
                    return null;

                return Steps[CurrentIndex];
            }
        }

        /// <summary>
        /// Gets the next step of the iteration.
        /// </summary>
        public Step NextStep
        {
            get
            {
                int nextIndex = CurrentIndex + 1;
                if (nextIndex == -1)
                    return null;

                if (nextIndex >= Steps.Count)
                    return null;

                return Steps[nextIndex];
            }
        }

        /// <summary>
        /// The job context of this scope.
        /// </summary>
        public JobContext ScopeContext
        {
            get { return _scopeContext; }
            set { _scopeContext = new JobContext(value); }
        }

        private JobContext _scopeContext;

        /// <summary>
        /// Child lists of this scope
        /// </summary>
        public List<Step> Steps = new List<Step>();

        /// <summary>
        /// Latest step request this Scope has.
        /// </summary>
        public StepRequest Request = StepRequest.None;

        /// <summary>
        /// Occurs when scope has finished executing required steps.
        /// </summary>
        public event ScopeEvent Exit;

        /// <summary>
        /// Occurs when scope has encountered a breakpoint.
        /// </summary>
        public event ScopeEvent BreakpointHit;

        /// <summary>
        /// Initializes a new instance of the <see cref="Scope"/> class.
        /// </summary>
        public Scope() { }

        /// <inheritdoc />
        /// <summary>
        /// Initializes a new instance of the <see cref="T:HardCodeLab.RockTomate.Core.Steps.Scope" /> class.
        /// </summary>
        /// <param name="steps">The steps that are part of this scope.</param>
        public Scope(List<Step> steps)
        {
            Steps = steps;
        }

        /// <summary>
        /// Finalizes an instance of the <see cref="Scope"/> class.
        /// </summary>
        ~Scope()
        {
            StepUnsubscribe();
        }

        /// <summary>
        /// Resets the scope behaviour as well as steps.
        /// </summary>
        public void Reset()
        {
            CurrentIndex = -1;
            Request = StepRequest.None;
            Steps.ForEach(x => x.Reset());
        }

        /// <summary>
        /// Loops through all steps and executes them.
        /// </summary>
        public IEnumerator StartExecutingSteps()
        {
            yield return EditorCoroutines.StartCoroutine(ExecuteNextStep(), this);
        }

        /// <summary>
        /// Executes a Step then increments the index.
        /// </summary>
        public IEnumerator ExecuteNextStep(int skipTo = 0)
        {
            if (skipTo > 0)
            {
                // mark previous steps as skipped
                for (int i = 0; i <= skipTo; i++)
                {
                    Steps[i].Status = StepStatus.Skipped;
                }

                CurrentIndex = skipTo - 1;
            }

            // check if there are any remaining steps left
            if (!CanExecuteNextStep)
            {
                yield return EditorCoroutines.StartCoroutine(OnExit(), this);
                yield break;
            }

            if (!_breakpointHit)
            {
                StepUnsubscribe();
                CurrentIndex++;
                StepSubscribe();
            }

            yield return EditorCoroutines.StartCoroutine(CurrentStep.Execute(ScopeContext), this);
        }

        public void StopAll()
        {
            foreach (var step in Steps)
            {
                EditorCoroutines.StopAllCoroutines(this);
                step.Interrupt();
                EditorCoroutines.StopAllCoroutines(step);
            }
        }

        /// <summary>
        /// Called when step has finished executing.
        /// </summary>
        /// <param name="status">Status of the step when it finished.</param>
        /// <param name="request">Request finished step may have for Job Session.</param>
        /// <exception cref="Exception">request</exception>
        private IEnumerator OnStepFinished(StepStatus status, StepRequest request)
        {
            switch (request)
            {
                case StepRequest.Pause:
                    _breakpointHit = true;
                    OnBreakpointHit(request);
                    break;

                case StepRequest.None:
                    yield return EditorCoroutines.StartCoroutine(ExecuteNextStep(), this);
                    break;

                case StepRequest.SkipNext:
                    if (NextStep != null && NextStep.GetType() == CurrentStep.SkipNextStepType)
                    {
                        NextStep.Status = StepStatus.Skipped;
                        StepUnsubscribe();
                        CurrentIndex++;
                        yield return EditorCoroutines.StartCoroutine(ExecuteNextStep(), this);
                    }
                    else
                    {
                        goto case StepRequest.None;
                    }

                    break;

                case StepRequest.ExitScope:
                case StepRequest.RootScope:
                case StepRequest.TerminateJob:
                    yield return EditorCoroutines.StartCoroutine(OnExit(request), this);
                    break;

                default:
                    throw RockLog.LogException(new InvalidEnumArgumentException());
            }

            _breakpointHit = false;
        }

        /// <summary>
        /// Subscribes to current step events.
        /// </summary>
        private void StepSubscribe()
        {
            if (CurrentStep == null)
                return;

            CurrentStep.Finished += OnStepFinished;
        }

        /// <summary>
        /// Unsubscribes from current step events.
        /// </summary>
        private void StepUnsubscribe()
        {
            if (CurrentStep == null)
                return;

            CurrentStep.Finished -= OnStepFinished;
        }

        /// <summary>
        /// Called when scope has no more sub-steps left to execute.
        /// </summary>
        /// <param name="request">The request that will be fulfilled by Job Session.</param>
        protected virtual IEnumerator OnExit(StepRequest request = StepRequest.None)
        {
            Request = request;
            ScopeContext.DisposeRuntimeData();

            if (Exit == null)
                yield break;

            yield return EditorCoroutines.StartCoroutine(Exit.Invoke(request), this);
        }

        /// <summary>
        /// Called when scope has encountered a Step with a breakpoint.
        /// </summary>
        /// <param name="request">The request that will be fulfilled by Job Session.</param>
        protected virtual void OnBreakpointHit(StepRequest request)
        {
            BreakpointHit.Invoke(request);
        }

        protected bool Equals(Scope other)
        {
            if (CurrentIndex != other.CurrentIndex)
                return false;

            if (_breakpointHit != other._breakpointHit)
                return false;

            if (!Equals(ScopeContext, other.ScopeContext))
                return false;

            if (!Steps.SequenceEqual(other.Steps))
                return false;

            return true;
        }

        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj))
                return false;

            if (ReferenceEquals(this, obj))
                return true;

            if (obj.GetType() != GetType())
                return false;

            return Equals((Scope)obj);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                var hashCode = (ScopeContext != null ? ScopeContext.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ (Steps != null ? Steps.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ CurrentIndex;
                return hashCode;
            }
        }
    }
}