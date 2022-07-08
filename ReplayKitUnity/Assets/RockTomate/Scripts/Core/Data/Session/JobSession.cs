using System;
using System.Collections;
using System.Diagnostics;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEngine.Serialization;
using HardCodeLab.RockTomate.Core.Enums;
using HardCodeLab.RockTomate.Core.Steps;
using HardCodeLab.RockTomate.Core.Logging;
using HardCodeLab.RockTomate.Core.Managers;
using HardCodeLab.RockTomate.Core.Delegates;
using HardCodeLab.RockTomate.Core.Extensions;
using HardCodeLab.RockTomate.Core.Coroutines;

namespace HardCodeLab.RockTomate.Core.Data
{
    /// <summary>
    /// Responsible for managing a current job. It is also responsible for keeping track on the root job context data changes.
    /// Job Session is always unique because a new one is created when an automated job task is about to begin.
    /// </summary>
    [Serializable]
    public class JobSession
    {
        [NonSerialized]
        private Job _currentOriginalJob;

        [NonSerialized]
        private Job _currentJob;

        [NonSerialized]
        private Scope _rootScope;

        [SerializeField]
        private bool _inProgress;

        [SerializeField]
        private bool _isSuccess;

        [SerializeField]
        private DateTime _timeStarted;

        [SerializeField]
        private DateTime _timeEnded;

        [SerializeField]
        private JobSession _childSession;

        /// <summary>
        /// File path to the Job.
        /// </summary>
        [SerializeField]
        private string _currentJobFilePath;

        /// <summary>
        /// Specifies whether this job session should lock assemblies and unlock them when finished.
        /// </summary>
        [SerializeField]
        private bool _lockAssemblies;

        [SerializeField]
        private int _rootStepsFinished;

        /// <summary>
        /// Stores states of all steps of a job during a job session.
        /// Guid - Step Id
        /// StepState - corresponding state of the Step.
        /// </summary>
        [SerializeField]
        [FormerlySerializedAs("StepStates")]
        private readonly Dictionary<Guid, StepState> _stepStates = new Dictionary<Guid, StepState>();

        /// <summary>
        /// The Id of this Session
        /// </summary>
        public readonly Guid Id = Guid.NewGuid();

        /// <summary>
        /// Gets a list of all logged messages
        /// </summary>
        public List<LogEntry> LoggedMessages = new List<LogEntry>();

        /// <summary>
        /// Occurs when session starts.
        /// </summary>
        public event SessionEvent Started;

        /// <summary>
        /// Occurs after session ends.
        /// </summary>
        public event SessionEvent Finished;

        /// <summary>
        /// Time when Job Session has started
        /// </summary>
        public DateTime TimeStarted
        {
            get { return _timeStarted; }
            private set { _timeStarted = value; }
        }

        /// <summary>
        /// Time when Job Session has ended
        /// </summary>
        public DateTime TimeEnded
        {
            get { return _timeEnded; }
            private set { _timeEnded = value; }
        }

        /// <summary>
        /// Gets a current progress (between 0 and 1) of this session.
        /// </summary>
        public float SessionProgress
        {
            get { return (float)_rootStepsFinished / CurrentJob.Steps.Count; }
        }

        /// <summary>
        /// Child session of this Session instance.
        /// </summary>
        public JobSession ChildSession
        {
            [DebuggerStepThrough]
            get { return _childSession; }
            [DebuggerStepThrough]
            set { _childSession = value; }
        }

        /// <summary>
        /// The Job that will be undertaken
        /// </summary>
        public Job CurrentJob
        {
            get
            {
                if (_currentJob == null)
                    _currentJob = AssetDatabase.LoadAssetAtPath<Job>(_currentJobFilePath);

                return _currentJob;
            }
        }

        /// <summary>   
        /// Job context of the root scope of this job.
        /// </summary>
        public JobContext RootContext
        {
            get { return RootScope.ScopeContext; }
            set { RootScope.ScopeContext = value; }
        }

        /// <summary>
        /// The root scope of the Job.
        /// </summary>
        public Scope RootScope
        {
            get
            {
                if (_rootScope == null)
                    _rootScope = new Scope(CurrentJob.Steps);

                return _rootScope;
            }
            set { _rootScope = value; }
        }

        /// <summary>
        /// Checks whether this Job Session has successfully ended.
        /// </summary>
        public bool IsSuccess
        {
            get { return _isSuccess; }
        }

        /// <summary>
        /// Occurs when any step (including nested ones) starts running.
        /// </summary>
        public event StepEvent StepStarted
        {
            add
            {
                if (CurrentJob == null)
                    return;

                foreach (var step in CurrentJob.GetAllSteps())
                {
                    if (step == null)
                        continue;

                    step.Started += value;
                }
            }
            remove
            {
                if (CurrentJob == null)
                    return;

                foreach (var step in CurrentJob.GetAllSteps())
                {
                    if (step == null)
                        continue;

                    step.Started -= value;
                }
            }
        }

        /// <summary>
        /// Occurs when any root step starts running.
        /// </summary>
        public event StepEvent RootStepStarted
        {
            add
            {
                if (CurrentJob == null)
                    return;

                foreach (var step in CurrentJob.Steps)
                {
                    if (step == null)
                        continue;

                    step.Started += value;
                }
            }
            remove
            {
                if (CurrentJob == null)
                    return;

                foreach (var step in CurrentJob.Steps)
                {
                    if (step == null)
                        continue;

                    step.Started -= value;
                }
            }
        }

        /// <summary>
        /// Occurs when any root step stops executing.
        /// </summary>
        public event StepEvent RootStepFinished
        {
            add
            {
                if (CurrentJob == null)
                    return;

                foreach (var step in CurrentJob.Steps)
                {
                    if (step == null)
                        continue;

                    step.Finished += value;
                }
            }
            remove
            {
                if (CurrentJob == null)
                    return;

                foreach (var step in CurrentJob.Steps)
                {
                    if (step == null)
                        continue;

                    step.Finished -= value;
                }
            }
        }

        /// <summary>
        /// Occurs when any step (including nested ones) stops executing.
        /// </summary>
        public event StepEvent StepFinished
        {
            add
            {
                if (CurrentJob == null)
                    return;

                foreach (var step in CurrentJob.GetAllSteps())
                {
                    if (step == null)
                        continue;

                    step.Finished += value;
                }
            }
            remove
            {
                if (CurrentJob == null)
                    return;

                foreach (var step in CurrentJob.GetAllSteps())
                {
                    if (step == null)
                        continue;

                    step.Finished -= value;
                }
            }
        }

        /// <summary>
        /// Creates a <see cref="JobSession"/> object based on an existing job.
        /// </summary>
        /// <param name="originalJob">Job which a new <see cref="JobSession"/> will be based upon.</param>
        /// <param name="lockAssemblies">Whether or not to lock assemblies when session is in progress.</param>
        /// <param name="makeCopy">Whether to create a copy of the Job.</param>
        /// <returns>Returns an initialized <see cref="JobSession"/> object.</returns>
        public static JobSession Create(Job originalJob, bool lockAssemblies = true, bool makeCopy = true)
        {
            var jobPath = AssetDatabase.GetAssetPath(originalJob);
            var job = originalJob;

            if (makeCopy)
            {
                // create an temporary copy of a job
                var jobCopy = originalJob.CreateCopy();
                job = jobCopy;
            }

            var newSession = new JobSession(job, jobPath, lockAssemblies)
            {
                _currentOriginalJob = originalJob
            };

            return newSession;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="JobSession"/> class.
        /// </summary>
        /// <param name="job">The current job that will be executed (a separate copy of it will be created to prevent the original from being modified).</param>
        /// <param name="jobPath">Asset path to a Job.</param>
        /// <param name="lockAssemblies">Whether or not to lock assemblies when session is in progress.</param>
        private JobSession(Job job, string jobPath, bool lockAssemblies = true)
        {
            _currentJob = job;
            _currentJobFilePath = jobPath;
            _lockAssemblies = lockAssemblies;
            RootScope = new Scope(CurrentJob.Steps);
            RootContext = new JobContext(CurrentJob, this);

            CurrentJob.UpdateStepNumbers();
            StepMetadataManager.GenerateMetadata(CurrentJob);
        }

        /// <summary>
        /// Tries to get the Step state based on the Job Session.
        /// </summary>
        /// <param name="stepId">Id of the step that will be searched.</param>
        /// <param name="stepState">The resultant step state.</param>
        /// <returns>Return true if state has been found. False if it hasn't been found.</returns>
        public bool TryGetStepState(Guid stepId, out StepState stepState)
        {
            // check if this session has the step state
            if (_stepStates.TryGetValue(stepId, out stepState))
                return true;

            // check if child session (if there's one) has step state
            if (ChildSession == null || !ChildSession.Equals(this))
                return false;

            if (ChildSession.TryGetStepState(stepId, out stepState))
                return true;

            return false;
        }

        private void OnMessageLogged(LogEntry entry)
        {
            if (!InProgress)
                return;

            LoggedMessages.Add(entry);
        }

        private IEnumerator OnBreakpointHit(StepRequest request)
        {
            Pause();
            yield return null;
        }

        /// <summary>
        /// Determines whether this Job Session is in progress.
        /// </summary>
        public bool InProgress
        {
            get { return _inProgress; }
            private set { _inProgress = value; }
        }

        /// <summary>
        /// Pauses the job.
        /// </summary>
        public void Pause()
        {
            if (!InProgress)
                return;

            //todo: pause job session
        }

        /// <summary>
        /// Starts the job. Note that this method will terminate instantly.
        /// If you want to wait for Job Session to end, you must call <see cref="StartAndWait"/> instead.
        /// </summary>
        /// <param name="stepIndex">Index of the root step that will be executed first. Previous steps will be skipped.</param>
        public void Start(int stepIndex = 0)
        {
            EventsSubscribe();
            EditorCoroutines.StartCoroutine(StartInternal(stepIndex), this);
        }

        /// <summary>
        /// Starts the job. This method will terminate after the job has finished executing.
        /// </summary>
        /// <param name="stepIndex">Index of the root step that will be executed first. Previous steps will be skipped.</param>
        public void StartAndWait(int stepIndex = 0)
        {
            EventsSubscribe();
            StartInternal(stepIndex);
        }

        /// <summary>
        /// Starts the job. Can be yielded.
        /// </summary>
        /// <returns></returns>
        private IEnumerator StartInternal(int startAt = 0)
        {
            if (InProgress)
                yield break;

            InProgress = true;
            TimeStarted = DateTime.Now;
            GenerateStepStates();
            OnSessionStart();

            RootScope.ScopeContext = RootContext;

            yield return EditorCoroutines.StartCoroutine(RootScope.ExecuteNextStep(startAt), this);
        }

        /// <summary>
        /// Generates default states for all steps of the Job.
        /// </summary>
        private void GenerateStepStates()
        {
            _stepStates.Clear();
            var steps = CurrentJob.GetAllSteps();
            foreach (var step in steps)
            {
                var newState = StepState.Create(step);
                if (_stepStates.ContainsKey(step.Id))
                    continue;

                _stepStates.Add(step.Id, newState);
            }
        }

        /// <summary>
        /// Stops the job.
        /// </summary>
        public void Stop()
        {
            if (!InProgress)
                return;

            EditorCoroutines.StopCoroutine(StartInternal(), this);
            RootScope.StopAll();

            InProgress = false;
            TimeEnded = DateTime.Now;
            OnSessionEnd();
        }

        /// <summary>
        /// Called when job session has started.
        /// </summary>
        protected virtual void OnSessionStart()
        {
            if (_lockAssemblies)
                EditorApplication.LockReloadAssemblies();

            if (CurrentJob != null)
            {
                RockLog.WriteLine(LogTier.Info, string.Format("Starting a Job of name \"{0}\"", CurrentJob.name), true);
            }
            else
            {
                RockLog.WriteLine(LogTier.Info, "Starting a Job", true);
            }

            if (Started != null)
                Started.Invoke();
        }

        /// <summary>
        /// Called when job session has ended.
        /// </summary>
        protected virtual void OnSessionEnd()
        {
            UpdatePersistentVariables();

            if (CurrentJob != null)
            {
                RockLog.WriteLine(LogTier.Info, string.Format("Finished running a Job of name \"{0}\"", CurrentJob.name), true);
            }
            else
            {
                RockLog.WriteLine(LogTier.Info, "Finished running a Job", true);
            }

            RockLog.FlushLogs();

            if (_lockAssemblies)
                EditorApplication.UnlockReloadAssemblies();

            EventsUnsubscribe();

            if (Finished != null)
                Finished.Invoke();
        }

        /// <summary>
        /// Update persistent variable values in the original job.
        /// </summary>
        private void UpdatePersistentVariables()
        {
            RockLog.WriteLine(LogTier.Info, "Starting to update persistent variables");

            var isDirty = false;
            var variableCount = CurrentJob.Variables.Count;

            for (var i = 0; i < variableCount; i++)
            {
                var updatedField = CurrentJob.Variables[i];
                if (!updatedField.IsPersistent || updatedField.IsReadOnly || updatedField.UseFormula)
                    continue;

                var newValue = updatedField.GetValue(RootContext);
                _currentOriginalJob.Variables[i].SetValue(newValue);
                isDirty = true;
            }

            if (isDirty)
            {
                EditorUtility.SetDirty(_currentOriginalJob);
                AssetDatabase.SaveAssets();
            }

            RockLog.WriteLine(LogTier.Info, "Done updating persistent variables.");
        }

        /// <summary>
        /// Unsubscribes from all events.
        /// </summary>
        private void EventsUnsubscribe()
        {
            RootStepStarted -= OnRootStepStarted;
            RootScope.Exit -= OnRootScopeExit;
            RootScope.BreakpointHit -= OnBreakpointHit;
            RockLog.MessageLogged -= OnMessageLogged;
        }

        /// <summary>
        /// Subscribes to all events.
        /// </summary>
        private void EventsSubscribe()
        {
            RootStepStarted += OnRootStepStarted;
            RootScope.Exit += OnRootScopeExit;
            RootScope.BreakpointHit += OnBreakpointHit;
            RockLog.MessageLogged += OnMessageLogged;
        }

        private IEnumerator OnRootStepStarted(StepStatus status, StepRequest request)
        {
            _rootStepsFinished++;
            yield return null;
        }

        /// <summary>
        /// Called when root scope finished executing all steps.
        /// </summary>
        /// <param name="request">The request that will be fulfilled (parameter swallowed).</param>
        private IEnumerator OnRootScopeExit(StepRequest request)
        {
            _isSuccess = true;

            foreach (var stepState in _stepStates.Values)
            {
                if (stepState.Status == StepStatus.Failed)
                {
                    _isSuccess = false;
                    break;
                }
            }

            Stop();
            yield return null;
        }

        protected bool Equals(JobSession other)
        {
            return Equals(_currentJob, other._currentJob) && Id.Equals(other.Id);
        }

        /// <inheritdoc />
        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != this.GetType()) return false;
            return Equals((JobSession)obj);
        }

        /// <inheritdoc />
        public override int GetHashCode()
        {
            unchecked
            {
                return ((_currentJob != null ? _currentJob.GetHashCode() : 0) * 397) ^ Id.GetHashCode();
            }
        }

        public static bool operator ==(JobSession left, JobSession right)
        {
            return Equals(left, right);
        }

        public static bool operator !=(JobSession left, JobSession right)
        {
            return !Equals(left, right);
        }
    }
}