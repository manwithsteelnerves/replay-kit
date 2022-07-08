using UnityEngine;
using UnityEditor;
using UnityEditor.Callbacks;
using HardCodeLab.RockTomate.Core.Data;
using HardCodeLab.RockTomate.Core.Managers;
using HardCodeLab.RockTomate.Editor.Managers;
using HardCodeLab.RockTomate.Editor.Windows;

namespace HardCodeLab.RockTomate.Editor.Inspectors
{
    /// <summary>
    /// Renders custom inspector GUI for Job ScriptableObject inspector view.
    /// </summary>
    [CustomEditor(typeof(Job))]
    public class JobAssetCustomInspector : UnityEditor.Editor
    {
        private Job TargetJob
        {
            get { return target as Job; }
        }

        /// <inheritdoc />
        public override void OnInspectorGUI()
        {
            if (TargetJob == null)
                return;

            EditorGUILayout.LabelField(string.Format("Id: {0}", TargetJob.Id));
            
            if (GUILayout.Button("Open in Job Editor", GUILayout.Height(30)))
            {
                OpenJob(TargetJob);
            }

            GUI.enabled = !JobSessionController.IsSessionRunning;
            
            if (GUILayout.Button("Run this Job", GUILayout.Height(30)))
            {
                RunJob(TargetJob);
            }

            GUI.enabled = false;
        }

        private static void OpenJob(Job job)
        {
            JobEditorWindow.OpenJob(job);
        }

        private static void RunJob(Job job)
        {
            JobSessionController.StartSession(job);
        }
        
        [OnOpenAsset]
        private static bool OpenJobAsset(int instanceId, int line)
        {
            var job = EditorUtility.InstanceIDToObject(instanceId) as Job;
            if (job == null)
                return false;

            OpenJob(job);
            return true;
        }

        /// <inheritdoc />
        public override bool HasPreviewGUI()
        {
            return false;
        }
    }
}