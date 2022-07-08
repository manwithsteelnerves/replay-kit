using System;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using HardCodeLab.RockTomate.Core.Data;
using HardCodeLab.RockTomate.Core.Metadata;
using HardCodeLab.RockTomate.Core.Managers;
using HardCodeLab.RockTomate.Editor.Styles;
using HardCodeLab.RockTomate.Editor.Helpers;
using HardCodeLab.RockTomate.Core.Extensions;

namespace HardCodeLab.RockTomate.Editor.Windows
{
    public delegate void JobDataEvent(IEnumerable<Job> jobs);
    public delegate void JobEventDataEvent(JobEvent jobEvent);
    public delegate void EventDataEvent(EventData eventData);
    
    /// <summary>
    /// Responsible for rendering GUI for <see cref="EventData"/> instance.
    /// </summary>
    public static class EventDataEditor
    {
        private static JobEvent _selectedJobEvent;
        private static Vector2 _jobListScrollView = Vector2.zero;

        /// <summary>
        /// Column width of the Jobs list.
        /// </summary>
        public static float JobsListColumnWidth = 250;

        /// <summary>
        /// Height of a Job list item.
        /// </summary>
        public static float JobListItemHeight = 18;

        /// <summary>
        /// Event properties toolbar height.
        /// </summary>
        public static float EventPropertiesToolbarHeight = 46;

        /// <summary>
        /// Spacing between certain controls.
        /// </summary>
        private const float Spacing = 5;

        /// <summary>
        /// Invoked when new Job has been added.
        /// </summary>
        public static event JobDataEvent JobsAdded;

        /// <summary>
        /// Invoked when Job has been removed.
        /// </summary>
        public static event JobDataEvent JobsRemoved;

        /// <summary>
        /// Invoked when Job event data has been changed (subset of event data).
        /// </summary>
        public static event JobEventDataEvent JobEventDataChanged;

        /// <summary>
        /// Invoked when event data has been changed.
        /// </summary>
        public static event EventDataEvent EventDataChanged;
        
        /// <summary>
        /// Updates a selected job event.
        /// It won't update if currently selected job event and the new job event are the same.
        /// </summary>
        /// <param name="newJobEvent">New Job Event.</param>
        /// <param name="parentWindow">Parent window. If it's not null, it will automatically call <see cref="EditorWindow.Repaint"/>.</param>
        public static void SetSelectedJobEvent(JobEvent newJobEvent, EditorWindow parentWindow = null)
        {
            if (Equals(_selectedJobEvent, newJobEvent))
                return;

            _selectedJobEvent = newJobEvent;

            if (parentWindow != null)
                parentWindow.Repaint();
        }

        /// <summary>
        /// Renders specified <see cref="EventData"/> settings.
        /// Note that it must be wrapped in BeginArea and EndArea functions to work properly.
        /// </summary>
        /// <param name="parentWindow">Parent window.</param>
        /// <param name="rect">Rect of an area where it will be rendered.</param>
        /// <param name="eventData">Event data.</param>
        /// <param name="eventMetadata">Event metadata.</param>
        public static void Render(EditorWindow parentWindow, Rect rect, EventData eventData, EventMetadata eventMetadata)
        {
            RenderToolbar(new Rect(rect.x + Spacing, rect.y, rect.width - Spacing * 2, EventPropertiesToolbarHeight), eventMetadata);
            RenderEventProperties(parentWindow,
                new Rect(rect.x + Spacing, rect.y + EventPropertiesToolbarHeight + Spacing, rect.width - Spacing, rect.height - EventPropertiesToolbarHeight - Spacing),
                eventMetadata,
                eventData);
        }

        /// <summary>
        /// Renders the toolbar.
        /// </summary>
        /// <param name="rect">Size and position of the render canvas.</param>
        /// <param name="eventMetadata">Event metadata.</param>
        private static void RenderToolbar(Rect rect, EventMetadata eventMetadata)
        {
            // render event properties toolbar
            GUILayout.BeginArea(rect);
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            // render event name
            EditorGUILayout.LabelField(eventMetadata.Name, EditorStyles.largeLabel, GUILayout.Height(20));

            // render event description
            if (!eventMetadata.Description.IsNullOrWhiteSpace())
                EditorGUILayout.LabelField(eventMetadata.Description, CustomStyles.WordWrapMiniLabelStyle);

            EditorGUILayout.EndVertical();
            GUILayout.EndArea();
        }

        /// <summary>
        /// Renders event properties.
        /// </summary>
        /// <param name="parentWindow">Parent window.</param>
        /// <param name="rect">Size and position of the render canvas.</param>
        /// <param name="eventMetadata">Event metadata.</param>
        /// <param name="eventData">Event data.</param>
        private static void RenderEventProperties(EditorWindow parentWindow, Rect rect, EventMetadata eventMetadata, EventData eventData)
        {
            RenderJobList(parentWindow, new Rect(rect.x, rect.y, JobsListColumnWidth, rect.height), eventData);
            RenderJobEventEditor(parentWindow, new Rect(rect.x + JobsListColumnWidth, rect.y, rect.width - JobsListColumnWidth - Spacing, rect.height),
                eventMetadata);
        }

        /// <summary>
        /// Renders Job Event data editor.
        /// </summary>
        /// <param name="parentWindow">Parent window.</param>
        /// <param name="rect">Size and position of the render canvas.</param>
        /// <param name="eventMetadata">Event metadata.</param>
        private static void RenderJobEventEditor(EditorWindow parentWindow, Rect rect, EventMetadata eventMetadata)
        {
            if (_selectedJobEvent == null)
            {
                CustomGUI.RenderLargeCenteredLabel(rect, new GUIContent("No Job has been selected.\nSelect a Job from the list on the left to reveal its properties."));
                return;
            }

            JobEventEditor.Render(rect, eventMetadata, _selectedJobEvent);
        }

        /// <summary>
        /// Renders a list of Jobs of the given event data.
        /// </summary>
        /// <param name="parentWindow">Parent window.</param>
        /// <param name="rect">Size and position of the render canvas.</param>
        /// <param name="eventData">Event data.</param>
        private static void RenderJobList(EditorWindow parentWindow, Rect rect, EventData eventData)
        {
            GUILayout.BeginArea(rect);
            EditorGUILayout.BeginHorizontal();

            EditorGUILayout.LabelField("Job Execution Order", EditorStyles.largeLabel);
            GUILayout.FlexibleSpace();

            if (GUILayout.Button(EditorGUIUtility.IconContent("Toolbar Plus"), EditorStyles.label))
            {
                AddNewJob(eventData);
            }

            EditorGUILayout.EndHorizontal();

            // list of jobs section
            EditorGUILayout.BeginVertical(GUI.skin.box);
            _jobListScrollView = EditorGUILayout.BeginScrollView(_jobListScrollView);

            for (int i = 0; i < eventData.JobEvents.Count; i++)
            {
                RenderJobItem(i, parentWindow, eventData, i);
            }

            EditorGUILayout.EndScrollView();
            EditorGUILayout.EndVertical();

            GUILayout.EndArea();

            JobEventList_ProcessMouseEvents(parentWindow, rect, eventData);
        }

        /// <summary>
        /// Renders the job item.
        /// </summary>
        /// <param name="index">List item index.</param>
        /// <param name="parentWindow">Parent window.</param>
        /// <param name="eventData">Event data.</param>
        /// <param name="jobEventIndex">Index of the job event data.</param>
        private static void RenderJobItem(int index, EditorWindow parentWindow, EventData eventData, int jobEventIndex)
        {
            var jobEvent = eventData.JobEvents[jobEventIndex];
            var isSelected = Equals(_selectedJobEvent, jobEvent);

            Job job;
            var jobName = "";
            var isJobValid = JobLocator.TryGetJob(jobEvent.JobId, out job);

            jobName = isJobValid
                ? job.name
                : "n/a";

            var rect = EditorGUILayout.BeginHorizontal(CustomStyles.GetBackgroundListItemStyle(isSelected));

            EditorGUILayout.LabelField(string.Format("[{0}] {1}", index, jobName), CustomStyles.GetButtonListItemStyle(isSelected), GUILayout.Height(JobListItemHeight));
            GUILayout.FlexibleSpace();

            GUI.changed = false;
            jobEvent.Enabled = EditorGUILayout.Toggle(jobEvent.Enabled, GUILayout.Height(JobListItemHeight), GUILayout.ExpandWidth(false), GUILayout.MaxWidth(16));
            if (GUI.changed)
                OnJobEventDataChanged(jobEvent);

            EditorGUILayout.EndHorizontal();

            JobEventItem_ProcessMouseEvents(parentWindow, rect, eventData, jobEventIndex);
        }

        private static void JobEventList_ProcessMouseEvents(EditorWindow parentWindow, Rect rect, EventData eventData)
        {
            var currentEvent = Event.current;
            if (!rect.Contains(currentEvent.mousePosition))
                return;

            switch (currentEvent.type)
            {
                case EventType.DragUpdated:

                    if (DragAndDrop.objectReferences.All(x => x.GetType() != typeof(Job)))
                        break;

                    DragAndDrop.visualMode = DragAndDropVisualMode.Generic;
                    break;

                case EventType.DragPerform:

                    // filter out dragged items to contain only Jobs
                    var jobsToAdd = DragAndDrop.objectReferences
                        .Where(x => x.GetType() == typeof(Job))
                        .Cast<Job>()
                        .ToArray();

                    AddJobs(eventData, jobsToAdd);
                    DragAndDrop.visualMode = DragAndDropVisualMode.None;

                    break;
            }
        }

        private static void JobEventItem_ProcessMouseEvents(EditorWindow parentWindow, Rect rect, EventData eventData, int jobEventIndex)
        {
            var jobEvent = eventData.JobEvents[jobEventIndex];

            var currentEvent = Event.current;
            if (!rect.Contains(currentEvent.mousePosition))
                return;

            switch (currentEvent.type)
            {
                case EventType.MouseDown:

                    SetSelectedJobEvent(jobEvent, parentWindow);

                    if (currentEvent.button == 1)
                    {
                        ShowJobEventDataContextMenu(eventData, jobEventIndex);
                    }

                    currentEvent.Use();
                    break;
            }
        }

        private static void ShowJobEventDataContextMenu(EventData eventData, int jobEventIndex)
        {
            var menu = new GenericMenu();

            menu.AddItem(new GUIContent("Open in Job Editor"), false, () => OpenJob(eventData, jobEventIndex));
            menu.AddSeparator(string.Empty);
            menu.AddItem(new GUIContent("Move Up"), false, () => MoveJobEventUp(eventData, jobEventIndex));
            menu.AddItem(new GUIContent("Move Down"), false, () => MoveJobEventDown(eventData, jobEventIndex));
            menu.AddSeparator(string.Empty);
            menu.AddItem(new GUIContent("Remove"), false, () => RemoveJobEvent(eventData, jobEventIndex));

            menu.ShowAsContext();
        }

        /// <summary>
        /// Opens Job in <see cref="JobEditorWindow"/> window.
        /// </summary>
        /// <param name="eventData">Event data in question.</param>
        /// <param name="jobEventIndex">Index of the job event data which will be affected.</param>
        private static void OpenJob(EventData eventData, int jobEventIndex)
        {
            var jobId = eventData.JobEvents[jobEventIndex].JobId;
            Job job;
            if (!JobLocator.TryGetJob(jobId, out job))
                return;

            JobEditorWindow.OpenJob(job);
        }

        /// <summary>
        /// Removes the job event data from the list.
        /// </summary>
        /// <param name="eventData">Event data in question.</param>
        /// <param name="jobEventIndex">Index of the job event data which will be affected.</param>
        private static void RemoveJobEvent(EventData eventData, int jobEventIndex)
        {
            var jobEventId = eventData.JobEvents[jobEventIndex].Id;
            eventData.JobEvents.RemoveAt(jobEventIndex);

            // deselect the job event if it has been already selected
            if (_selectedJobEvent.Id == jobEventId)
                SetSelectedJobEvent(null);

            OnJobRemoved(null);
            OnEventDataChanged(eventData);
        }

        /// <summary>
        /// Moves job event data down the list.
        /// </summary>
        /// <param name="eventData">Event data in question.</param>
        /// <param name="jobEventIndex">Index of the job event data which will be affected.</param>
        private static void MoveJobEventDown(EventData eventData, int jobEventIndex)
        {
            MoveJobEvent(eventData, jobEventIndex, 1);
        }

        /// <summary>
        /// Moves job event data up the list.
        /// </summary>
        /// <param name="eventData">Event data in question.</param>
        /// <param name="jobEventIndex">Index of the job event data which will be affected.</param>
        private static void MoveJobEventUp(EventData eventData, int jobEventIndex)
        {
            MoveJobEvent(eventData, jobEventIndex, -1);
        }

        /// <summary>
        /// Moves the job event within a list.
        /// </summary>
        /// <param name="eventData">Event data in question.</param>
        /// <param name="jobEventIndex">Index of the job event data which will be affected.</param>
        /// <param name="indexDelta">Direction in which it will be moved. 1 means down the list. -1 means up the list.</param>
        private static void MoveJobEvent(EventData eventData, int jobEventIndex, int indexDelta)
        {
            // check if direction is correct
            if (indexDelta != -1 && indexDelta != 1)
                throw new InvalidOperationException("Direction can only be -1 or 1. Nothing else.");

            var newIndex = jobEventIndex + indexDelta;
            if (!eventData.JobEvents.Move(jobEventIndex, newIndex))
                return;

            OnJobEventDataChanged(eventData.JobEvents[newIndex]);
        }

        /// <summary>
        /// Prompts user to add locate and add a new job.
        /// </summary>
        /// <param name="eventData">Event data in question.</param>
        private static void AddNewJob(EventData eventData)
        {
            Job job;
            if (!EditorUtils.ShowOpenFileDialog(out job, "Select a Job..."))
                return;

            eventData.JobEvents.Add(JobEvent.Create(job));
            
            OnJobsAdded(new[] {job});
            OnEventDataChanged(eventData);
        }

        /// <summary>
        /// Adds new jobs
        /// </summary>
        /// <param name="eventData">Event data in question.</param>
        /// <param name="newJobs">A collection of new jobs.</param>
        private static void AddJobs(EventData eventData, Job[] newJobs)
        {
            foreach (var newJob in newJobs)
            {
                eventData.JobEvents.Add(JobEvent.Create(newJob));
            }
            
            OnJobsAdded(newJobs);
            OnEventDataChanged(eventData);
        }

        private static void OnJobsAdded(IEnumerable<Job> jobs)
        {
            var handler = JobsAdded;
            if (handler != null)
                handler(jobs);
        }

        private static void OnJobRemoved(IEnumerable<Job> jobs)
        {
            var handler = JobsRemoved;
            if (handler != null)
                handler(jobs);
        }

        private static void OnJobEventDataChanged(JobEvent jobEvent)
        {
            var handler = JobEventDataChanged;
            if (handler != null)
                handler(jobEvent);
        }

        private static void OnEventDataChanged(EventData eventData)
        {
            var handler = EventDataChanged;
            if (handler != null) 
                handler(eventData);
        }
    }
}