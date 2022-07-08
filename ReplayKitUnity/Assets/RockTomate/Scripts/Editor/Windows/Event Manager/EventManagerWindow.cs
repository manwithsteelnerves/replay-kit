using System;
using UnityEditor;
using UnityEngine;
using HardCodeLab.RockTomate.Core.Data;
using HardCodeLab.RockTomate.Editor.Styles;
using HardCodeLab.RockTomate.Core.Managers;
using HardCodeLab.RockTomate.Core.Metadata;
using HardCodeLab.RockTomate.Editor.Helpers;

namespace HardCodeLab.RockTomate.Editor.Windows
{
    /// <summary>
    /// Used to render Editor Manager Window
    /// </summary>
    public class EventManagerWindow : EditorWindow
    {
        private static bool _isInitialized = false;
        private static EventManagerWindow _instance;
        
        private const string WindowTitle = "Event Manager";
        private const float Spacing = 5;
        private const float EventListItemHeight = 16;
        private const float EventListColumnWidth = 240;

        private Type _selectedEventType;
        private EventData _selectedEventData;
        private EventMetadata _selectedEventMetadata;

        private Vector2 _eventsListScrollView = Vector2.zero;

        private Type SelectedEventType
        {
            get { return _selectedEventType; }
            set
            {
                if (_selectedEventType == value)
                    return;

                _selectedEventType = value;
                EventDataEditor.SetSelectedJobEvent(null);
                _selectedEventMetadata = _selectedEventType != null 
                    ? EventManager.GetMetadata(_selectedEventType) 
                    : null;
                _selectedEventData = _selectedEventType != null
                    ? EventManagerData.GetData(_selectedEventType)
                    : null;

                Repaint();
            }
        }

        public static void ShowWindow()
        {
            var window = GetWindow<EventManagerWindow>(WindowTitle);
            window.minSize = new Vector2(680, 300);
            window.Show();
        }

        /// <summary>
        /// Initializes data (happens only once).
        /// </summary>
        private void Init()
        {
            EventDataEditor.EventDataChanged += eventData => OnDataChanged();
            EventDataEditor.JobEventDataChanged += jobEvent => OnDataChanged();
            
            JobLocator.JobAdded += OnJobAdded;
            JobLocator.JobRemoved += OnJobRemoved;
            EventManager.EventManagerDataDeleted += OnEventManagerDataReset;
        }

        private void OnEventManagerDataReset()
        {
            SelectedEventType = null;
        }

        private void OnJobRemoved(Job job)
        {
            Repaint();
        }

        private void OnJobAdded(Job job)
        {
            Repaint();
        }

        /// <summary>
        /// Renders the window
        /// </summary>
        public void OnGUI()
        {
            if (!_isInitialized)
            {
                Init();
                _isInitialized = true;
            }

            RenderEventList();
            RenderEventEditor();
        }

        /// <summary>
        /// Renders properties of a selected event
        /// </summary>
        private void RenderEventEditor()
        {
            var rect = new Rect(EventListColumnWidth + Spacing, Spacing, position.width - EventListColumnWidth - Spacing, position.height - Spacing * 2);

            if (SelectedEventType == null)
            {
                CustomGUI.RenderLargeCenteredLabel(rect, new GUIContent("No Event has been selected.\nSelect an event from the list on the left to reveal its properties."));
                return;
            }

            EventDataEditor.Render(this, rect, _selectedEventData, _selectedEventMetadata);
        }

        /// <summary>
        /// Renders the first column
        /// </summary>
        private void RenderEventList()
        {
            // toolbar
            GUILayout.BeginArea(new Rect(Spacing, Spacing, EventListColumnWidth, position.height - Spacing * 2));

            EditorGUILayout.BeginVertical();
            EditorGUILayout.LabelField("Events", EditorStyles.largeLabel);
            EditorGUILayout.LabelField(string.Format("Discovered {0:N0} events", EventManager.Events.Values.Count), EditorStyles.miniLabel);
            EditorGUILayout.EndVertical();

            // list of events section
            EditorGUILayout.BeginVertical(GUI.skin.box);
            _eventsListScrollView = EditorGUILayout.BeginScrollView(_eventsListScrollView);

            foreach (var eventMetadata in EventManager.Events.Values)
            {
                var eventData = EventManagerData.GetData(eventMetadata.EventType);
                if (eventData == null)
                    continue;

                RenderEventItem(eventData, eventMetadata);
            }

            EditorGUILayout.EndScrollView();
            EditorGUILayout.EndVertical();
            GUILayout.EndArea();
        }

        private void RenderEventItem(EventData eventData, EventMetadata eventMetadata)
        {
            var isSelected = SelectedEventType == eventMetadata.EventType;
            var guiContent = new GUIContent(eventMetadata.Name, eventMetadata.Description);

            var rect = EditorGUILayout.BeginHorizontal(CustomStyles.GetBackgroundListItemStyle(isSelected));

            EditorGUILayout.LabelField(guiContent, CustomStyles.GetButtonListItemStyle(isSelected), GUILayout.Height(EventListItemHeight));
            GUILayout.FlexibleSpace();

            GUI.changed = false;
            eventData.IsSubscribed = EditorGUILayout.Toggle(eventData.IsSubscribed, GUILayout.Height(EventListItemHeight), GUILayout.ExpandWidth(false), GUILayout.MaxWidth(16));
            if (GUI.changed)
                OnDataChanged();

            EditorGUILayout.EndHorizontal();

            EventItem_ProcessMouseEvents(rect, eventMetadata.EventType);
        }

        private void EventItem_ProcessMouseEvents(Rect rect, Type eventType)
        {
            var currentEvent = Event.current;
            if (!rect.Contains(currentEvent.mousePosition))
                return;

            switch (currentEvent.type)
            {
                case EventType.MouseDown:

                    SelectedEventType = eventType;
                    currentEvent.Use();
                    Repaint();
                    break;
            }
        }

        private static void OnDataChanged()
        {
            EditorUtility.SetDirty(EventManagerData.Data);
            AssetDatabase.SaveAssets();
        }
    }
}