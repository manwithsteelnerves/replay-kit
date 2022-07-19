using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEditor;
using VoxelBusters.CoreLibrary;
using VoxelBusters.CoreLibrary.Editor;

namespace VoxelBusters.RecorderKit.Editor
{
	[CustomEditor(typeof(RecorderKitSettings))]
	public class RecorderKitSettingsInspector : SettingsObjectInspector
	{
        #region Base class methods

        protected override UnityPackageDefinition GetOwner()
        {
            return RecorderKitSettings.Package;
        }

		protected override InspectorDrawStyle GetDrawStyle()
        {
            return InspectorDrawStyle.Group;
        }

        protected override ButtonInfo[] GetTopBarButtons()
        {
            return new ButtonInfo[]
            {
                new ButtonInfo(label: "Tutorials",      onClick: RecorderKitEditorUtility.OpenTutorialsPage),
                new ButtonInfo(label: "Discord",        onClick: RecorderKitEditorUtility.OpenSupportPage),
                new ButtonInfo(label: "Write Review",	onClick: RecorderKitEditorUtility.OpenProductPage),
                new ButtonInfo(label: "Subscribe",		onClick: RecorderKitEditorUtility.OpenSubscribePage),
            };
        }

        protected override PropertyGroupInfo[] GetPropertyGroups()
        {
            return new PropertyGroupInfo[]
                {
                    new PropertyGroupInfo(reference: serializedObject.FindProperty("m_replayKitSettings"), displayName: "Replay Kit Settings"),
                    new PropertyGroupInfo(reference: serializedObject.FindProperty("m_gifRecorderSettings"), displayName: "GIF Recorder Settings"),
                };
        }

        protected override void DrawFooter()
        {
            base.DrawFooter();

            GUILayout.Space(5f);
            EditorLayoutUtility.Helpbox(
                title: "UPM Support",
                description: "You can install the package on UPM.",
                actionLabel: "Migrate To UPM",
                onClick: RecorderKitEditorUtility.MigratePackagesToUPM,
                style: CustomEditorStyles.GroupBackground);
        }

        #endregion
	}
}