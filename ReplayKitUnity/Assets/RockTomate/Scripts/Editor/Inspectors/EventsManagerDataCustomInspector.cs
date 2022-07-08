using UnityEditor;
using UnityEngine;
using UnityEditor.Callbacks;
using HardCodeLab.RockTomate.Core.Data;
using HardCodeLab.RockTomate.Editor.Windows;

namespace HardCodeLab.RockTomate.Editor.Inspectors
{
    [CustomEditor(typeof(EventManagerData))]
    public class EventsManagerDataCustomInspector : UnityEditor.Editor
    {
        /// <inheritdoc />
        public override void OnInspectorGUI()
        {
            if (GUILayout.Button("Open Event Manager", GUILayout.Height(30)))
            {
                OpenEventManagerWindow();
            }
        }

        [OnOpenAsset]
        private static bool OpenJobAsset(int instanceId, int line)
        {
            var eventManagerData = EditorUtility.InstanceIDToObject(instanceId) as EventManagerData;
            if (eventManagerData == null)
                return false;

            OpenEventManagerWindow();
            return true;
        }

        private static void OpenEventManagerWindow()
        {
            EventManagerWindow.ShowWindow();
        }
    }
}