using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using HardCodeLab.RockTomate.Core.Data;
using HardCodeLab.RockTomate.Core.Enums;
using HardCodeLab.RockTomate.Core.Helpers;
using HardCodeLab.RockTomate.Core.Logging;
using HardCodeLab.RockTomate.Core.Managers;
using HardCodeLab.RockTomate.Core.Metadata;
using HardCodeLab.RockTomate.Core.Delegates;
using HardCodeLab.RockTomate.Core.Attributes;
using HardCodeLab.RockTomate.Core.Coroutines;
using HardCodeLab.RockTomate.Core.Extensions;

namespace HardCodeLab.RockTomate.Core.Steps
{
    /// <summary>
    /// Step is what makes the automated job. Step can be an action, or a logic such as branching.
    /// </summary>
    [Serializable]
    public abstract class Step
    {
        /// <summary>
        /// Whether a breakpoint has already been hit here.
        /// </summary>
        private bool _breakpointHit;

        [SerializeField]
        private Guid _id = Guid.NewGuid();

        /// <summary>
        /// This step state is used if this Step is not being run from <see cref="JobSessionController"/>
        /// </summary>
        [NonSerialized]
        private StepState _localRuntimeState;

        /// <summary>
        /// Specifies what's the request of the step after it finished executing.
        /// </summary>
        protected StepRequest PostExecutionRequest = StepRequest.None;

        /// <summary>
        /// Specifies step number in the job list.
        /// </summary>
        [NonSerialized]
        public int StepNumber = -1;

        /// <summary>
        /// If true, JobSession will pause at this Step.
        /// </summary>
        public bool BreakHere = false;

        /// <summary>
        /// Whether or not this Step is enabled.
        /// </summary>
        public bool Enabled = true;

        /// <summary>
        /// Notes for this Step.
        /// </summary>
        public string Notes;

        /// <summary>
        /// If true, failed step won't terminate the whole job.
        /// </summary>
        public bool IsSuppressed = false;

        /// <summary>
        /// Stores all the formulas of input fields. The key is input field's name.
        /// </summary>S
        public Dictionary<string, FormulaCollection> Formulas = new Dictionary<string, FormulaCollection>();

        /// <summary>
        /// Stores all output field data. The key is output field's name.
        /// </summary>
        public Dictionary<string, OutputFieldData> OutputFieldData = new Dictionary<string, OutputFieldData>();

        /// <summary>
        /// The inner scope of this step.
        /// </summary>
        public Scope InnerScope = new Scope();

        /// <summary>
        /// Occurs when step has finished executing.
        /// </summary>
        public event StepEvent Finished;

        /// <summary>
        /// Occurs when step has started executing.
        /// </summary>    
        public event StepEvent Started;

        /// <summary>
        /// A unique identifier of this Step
        /// </summary>
        public Guid Id
        {
            get { return _id; }
            private set { _id = value; }
        }

        /// <summary>
        /// Returns true if the current Step is running.
        /// </summary>
        public bool IsRunning
        {
            get { return Status == StepStatus.Preparing || Status == StepStatus.Running; }
        }

        /// <summary>
        /// Sub-steps of this step.
        /// </summary>
        public List<Step> Children
        {
            get { return InnerScope.Steps; }
        }

        /// <summary>
        /// The status of this step.
        /// </summary>
        public StepStatus Status
        {
            get
            {
                var runtimeState = RuntimeState;

                return runtimeState != null
                    ? runtimeState.Status
                    : StepStatus.None;  // todo: this must be switched to Unknown once step states are properly retrieved
            }
            set
            {
                var runtimeState = RuntimeState;

                if (runtimeState == null)
                    return;

                runtimeState.Status = value;

                // if failed or skipped, then change child steps' statuses as well
                if (value == StepStatus.Failed || value == StepStatus.Skipped)
                {
                    foreach (var child in Children)
                    {
                        child.Status = StepStatus.Skipped;
                    }
                }
            }
        }

        /// <summary>
        /// If true, this Step can execute sub-steps (false by default).
        /// </summary>
        public virtual bool AllowChildren
        {
            get { return false; }
        }

        /// <summary>
        /// Gets the text that would specify the current status of this step.
        /// </summary>
        public virtual string InProgressText
        {
            get { return "In Progress"; }
        }

        /// <summary>
        /// Specifies what type of step will be skipped if <see cref="StepRequest.SkipNext"/> is passed.
        /// </summary>
        public virtual Type SkipNextStepType
        {
            get { return typeof(Step); }
        }

        /// <summary>
        /// Specifies if this Step was executed with no errors.
        /// </summary>
        [OutputField(tooltip: "Specifies if this Step was executed with no errors.")]
        public bool IsSuccess { get; protected set; }

        /// <summary>
        /// Gets the step metadata of this Step.
        /// </summary>
        public StepMetadata StepMetadata
        {
            get { return StepMetadataManager.GetMetadata(GetType()); }
        }

        /// <summary>
        /// Gets the runtime state of this Step. If no session is running, null is returned.
        /// Cache the returned value where possible.
        /// </summary>
        public StepState RuntimeState
        {
            get
            {
                return this.GetStepStateFromLatestSession();
            }
        }

        protected Step()
        {
            // resolve all formula of this step
            var inputFields = StepMetadata.InputFields;

            foreach (var inputField in inputFields)
            {
                var formula = Formula.Create(inputField);
                Formulas.Add(inputField.InternalName, FormulaCollection.Create(formula));
            }

            // create all output fields for this step
            var outputFields = StepMetadata.OutputFields;

            foreach (var outputField in outputFields)
            {
                OutputFieldData.Add(outputField.InternalName, new OutputFieldData());
            }
        }

        /// <summary>
        /// Creates an instance of <see cref="Step"/>, initializing any un-initialized Input Fields in the process.
        /// </summary>
        /// <typeparam name="T">Type of step to create.</typeparam>
        /// <returns>Initialized Step.</returns>
        public static T Create<T>()
            where T : Step, new()
        {
            return (T) Create(typeof(T));
        }

        /// <summary>
        /// Creates an instance of <see cref="Step"/>, initializing any un-initialized Input Fields in the process.
        /// </summary>
        /// <param name="stepType">Type of step to create</param>
        /// <returns>Initialized Step.</returns>
        public static Step Create(Type stepType)
        {
            if (stepType == typeof(Step) || !typeof(Step).IsAssignableFrom(stepType))
                throw new InvalidOperationException("Invalid type supplied.");

            var step = (Step) Activator.CreateInstance(stepType);

            // initialize all uninitialized members
            foreach (var stepField in step.GetFields())
            {
                InputFieldAttribute fieldAttribute;
                if (!stepField.TryGetAttribute(out fieldAttribute))
                    continue;

                // no need to initialize a value for something that will be resolved by a formula
                if (fieldAttribute.Mode == FieldMode.FormulaOnly)
                    continue;

                var value = stepField.GetValue(step);
                if (!value.IsNullOrEmpty())
                    continue;

                stepField.SetValue(step, stepField.FieldType.MakeDefaultValue());
            }

            return step;
        }

        /// <summary>
        /// Executes this step.
        /// </summary>
        /// <param name="context">Current job context.</param>
        public IEnumerator Execute(JobContext context)
        {
            yield return EditorCoroutines.StartCoroutine(OnStarted(), this);

            if (!Enabled || this is NeutralStep)
            {
                yield return EditorCoroutines.StartCoroutine(OnFinished(StepStatus.Skipped), this);
                yield break;
            }

            if (!_breakpointHit && BreakHere)
            {
                _breakpointHit = true;
                yield return EditorCoroutines.StartCoroutine(OnFinished(StepStatus.None), this);
                yield break;
            }

            RockLog.WriteLine(this, LogTier.Info, "Preparing the execution...");

            Status = StepStatus.Preparing;
            yield return null;

            if (!EvaluateInputFieldValues(context) || !ValidateData())
            {
                var request = IsSuppressed
                    ? PostExecutionRequest
                    : StepRequest.TerminateJob;

                yield return EditorCoroutines.StartCoroutine(OnFinished(StepStatus.Failed, request), this);
                yield break;
            }

            Reset();

            RockLog.WriteLine(this, LogTier.Info, "Preparation has finished. Beginning the execution...");
            Status = StepStatus.Running;

            yield return null;
            yield return EditorCoroutines.StartCoroutine(OnExecute(context), this);

            if (!IsSuccess)
                OnFail();

            RockLog.WriteLine(this, LogTier.Info, "Done executing the Step. Calling post-execution operation...");
            OnPostExecute();
            RockLog.WriteLine(this, LogTier.Info, "Finished calling post-execution operation.");

            UpdateVariables(context);

            var newStatus = IsSuccess
                ? StepStatus.Success
                : StepStatus.Failed;

            var newPostExecutionRequest = PostExecutionRequest;

            if (!IsSuccess && !IsSuppressed)
                newPostExecutionRequest = StepRequest.TerminateJob;

            // if the inner scope exited with a Terminate Job request, then this Step must also be terminated with such request.
            if (!IsSuppressed && AllowChildren && InnerScope.Request == StepRequest.TerminateJob)
            {
                newPostExecutionRequest = InnerScope.Request;
            }

            yield return EditorCoroutines.StartCoroutine(OnFinished(newStatus, newPostExecutionRequest), this);

            _breakpointHit = false;
            yield return null;
        }

        /// <summary>
        /// Interrupts this Step and its children (if any).
        /// </summary>
        public void Interrupt()
        {
            if (!IsRunning)
                return;

            RockLog.WriteLine(this, LogTier.Info, "Interrupting the Step...");
            InnerScope.StopAll();

            OnInterrupt();
            Status = StepStatus.Cancelled;
            RockLog.WriteLine(this, LogTier.Info, "Done interrupting the Step.");
        }

        /// <summary>
        /// Resets the runtime state of this Step. This doesn't reset the input data.
        /// </summary>
        public void Reset()
        {
            RockLog.WriteLine(this, LogTier.Info, "Resetting the Step...");
            OnReset();
            Status = StepStatus.None;
            RockLog.WriteLine(this, LogTier.Info, "Finished resetting the Step.");
        }

        /// <summary>
        /// Creates a copy of this Step.
        /// </summary>
        /// <param name="retainId">If true, the ID of this step will be copied over. If not, a new one will be assigned instead.</param>
        /// <returns>Returns a copy of this Step.</returns>
        public Step CreateCopy(bool retainId = false)
        {
            var copy = SerializationHelpers.CreateCopy(this);

            if (!retainId)
                RefreshId(copy);

            return OnCreateCopy(copy, retainId);
        }

        /// <summary>
        /// Evaluates the field formulas and updates its values.
        /// </summary>
        /// <param name="context">Current job context.</param>
        /// <returns>Returns true if all fields were successfully evaluated.</returns>
        protected virtual bool EvaluateInputFieldValues(JobContext context)
        {
            RockLog.WriteLine(this, LogTier.Info, "Beginning to evaluate input field values...");
            var inputFields = StepMetadata.InputFields;

            // evaluate formula and assign values where needed
            foreach (var inputField in inputFields)
            {
                FormulaCollection formulaCollection;
                if (!Formulas.TryGetValue(inputField.InternalName, out formulaCollection))
                    continue;

                if (formulaCollection.TryEvaluate(this, inputField, context))
                {
                    RockLog.WriteLine(this, LogTier.Info, string.Format("Successfully set value for input field \"{0}\". Value is \"{1}\"", inputField.DisplayName, inputField.GetValue(this)));
                }
                else
                {
                    RockLog.WriteLine(this, LogTier.Error, string.Format("Failed to update input field \"{0}\".", inputField.DisplayName));
                    return false;
                }
            }

            RockLog.WriteLine(this, LogTier.Info, "Finished evaluating input field values.");
            return true;
        }

        /// <summary>
        /// Sets the variables from output fields.
        /// </summary>
        /// <param name="context">The context that will be accessed.</param>
        /// <returns>Returns true if setting variables was a success.</returns>
        protected virtual bool UpdateVariables(JobContext context)
        {
            RockLog.WriteLine(this, LogTier.Info, "Beginning to update variables...");
            var outputFields = StepMetadata.OutputFields;

            foreach (var outputField in outputFields)
            {
                OutputFieldData outputFieldData;
                if (!OutputFieldData.TryGetValue(outputField.InternalName, out outputFieldData))
                    continue;

                if (string.IsNullOrEmpty(outputFieldData.Content))
                    continue;

                var newValue = outputField.GetValue(this);
                var variableWasSet = outputFieldData.TrySetVariable(context, newValue);

                if (variableWasSet)
                {
                    RockLog.WriteLine(this, LogTier.Info, string.Format("Updated variable \"{0}\" successfully.", outputFieldData.Content));
                }
                else
                {
                    RockLog.WriteLine(this, LogTier.Error, string.Format("Failed to set variable of name \"{0}\".", outputFieldData.Content));
                }
            }

            RockLog.WriteLine(this, LogTier.Info, "Finished updating variables from output fields.");
            return true;
        }

        /// <summary>
        /// Checks if all fields and formulas have a valid value.
        /// </summary>
        /// <returns>Returns true if all fields are valid. Returns false if one or more fields are invalid.</returns>
        private bool ValidateData()
        {
            RockLog.WriteLine(this, LogTier.Info, "Beginning to validate fields...");

            // check that all formulas has formula to use
            foreach (var formulaCollection in Formulas.Values)
            {
                if (!formulaCollection.IsCollectionValid())
                    return false;
            }

            var isValid = true;

            // check that all required fields are neither null nor empty
            foreach (var inputField in StepMetadata.InputFields)
            {
                if (inputField.IsRequired)
                {
                    var value = inputField.GetValue(this);
                    if (value.IsNullOrEmpty())
                    {
                        RockLog.WriteLine(this, LogTier.Error, string.Format("Field \"{0}\" is empty/null. This is a required field.", inputField.DisplayName));
                        isValid = false;
                    }
                }
            }

            isValid &= OnValidate();

            if (!isValid)
            {
                RockLog.WriteLine(this, LogTier.Error, "One or more fields are invalid.");
                return false;
            }

            RockLog.WriteLine(this, LogTier.Info, "Finished validating fields.");
            return true;
        }

        /// <summary>
        /// Recursively goes through all child steps and assigns them a new Guid.
        /// </summary>
        /// <param name="step">Step which Id will be reset.</param>
        private static void RefreshId(Step step)
        {
            step.Id = Guid.NewGuid();

            step.Status = StepStatus.None;

            foreach (var child in step.Children)
            {
                RefreshId(child);
            }
        }

        /// <summary>
        /// Called when step finished executing.
        /// </summary>
        /// <param name="status">Status of the step when it finished.</param>
        /// <param name="request">The request a finished status may have.</param>
        protected virtual IEnumerator OnFinished(StepStatus status, StepRequest request = StepRequest.None)
        {
            Status = status;

            switch (Status)
            {
                case StepStatus.Success:
                    RockLog.WriteLine(this, LogTier.Info, "Step has successfully finished execution.");
                    break;

                case StepStatus.Failed:
                    RockLog.WriteLine(this, LogTier.Error, "Step has failed the execution.");
                    break;

                case StepStatus.Skipped:
                    RockLog.WriteLine(this, LogTier.Info, "Step has been skipped.");
                    break;

                case StepStatus.None:
                case StepStatus.Running:
                case StepStatus.Unknown:
                case StepStatus.Preparing:
                    RockLog.WriteLine(this, LogTier.Info, string.Format("Finished with status of \"{0}\"", Status));
                    break;

                case StepStatus.Cancelled:
                    RockLog.WriteLine(this, LogTier.Info, "Step execution has been cancelled.");
                    break;

                default:
                    throw new InvalidOperationException(string.Format("Step is not supposed to end with status of \"{0}\" after it finishes execution.", Status));
            }

            if (Finished == null)
                yield break;

            yield return EditorCoroutines.StartCoroutine(Finished.Invoke(status, request), this);
        }

        protected virtual IEnumerator OnStarted()
        {
            if (Started == null)
                yield break;

            EditorCoroutines.StartCoroutine(Started.Invoke(Status), this);
        }

        /// <summary>
        /// Called when a copy of this Step is required to be made.
        /// You can override this method to make additional modifications to copied step before it's being returned.
        /// </summary>
        /// <param name="stepCopy">Copied step so far.</param>
        /// <param name="retainId">If true, the ID of this step will be copied over. If not, a new one will be assigned instead.</param>
        /// <returns>Copy of a step instance.</returns>
        protected virtual Step OnCreateCopy(Step stepCopy, bool retainId = false)
        {
            return stepCopy;
        }

        /// <summary>
        /// Called when this Step is being reset.
        /// </summary>
        protected virtual void OnReset()
        {
        }

        /// <summary>
        /// Called when this Step is being interrupted.
        /// </summary>
        protected virtual void OnInterrupt()
        {
        }

        /// <summary>
        /// Called if this Step failed before <see cref="OnPostExecute"/> is called.
        /// </summary>
        protected virtual void OnFail()
        {
        }

        /// <summary>
        /// Called after this Step has finished executing (before setting output fields), regardless of whether it succeeded or failed in doing so.
        /// </summary>
        protected virtual void OnPostExecute()
        {
        }

        /// <summary>
        /// Called when this Step is being validated.
        /// </summary>
        /// <returns></returns>
        protected virtual bool OnValidate()
        {
            return true;
        }

        /// <summary>
        /// Called when this Step gets executed.
        /// </summary>
        /// <param name="context">Current job context.</param>
        protected abstract IEnumerator OnExecute(JobContext context);

        /// <summary>
        /// Creates a temp directory for this step
        /// </summary>
        /// <returns>Directory temp path.</returns>
        protected string MakeTempDir()
        {
            return this.MakeTempDirectory();
        }

        /// <summary>
        /// Gets the description of this Step
        /// </summary>
        protected virtual string Description
        {
            get { return StepMetadata.Description; }
        }

        public override string ToString()
        {
            return Notes.IsNullOrWhiteSpace()
                ? Description.Trim()
                : Notes.Trim();
        }

        protected bool Equals(Step other)
        {
            return _id.Equals(other._id);
        }

        /// <inheritdoc />
        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj)) 
                return false;
            
            if (ReferenceEquals(this, obj)) 
                return true;
            
            if (obj.GetType() != this.GetType()) 
                return false;
            
            return Equals((Step) obj);
        }

        /// <inheritdoc />
        public override int GetHashCode()
        {
            return _id.GetHashCode();
        }

        public static bool operator ==(Step left, Step right)
        {
            return Equals(left, right);
        }

        public static bool operator !=(Step left, Step right)
        {
            return !Equals(left, right);
        }
    }
}