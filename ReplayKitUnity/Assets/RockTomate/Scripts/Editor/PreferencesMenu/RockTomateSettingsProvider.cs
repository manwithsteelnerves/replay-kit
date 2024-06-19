using UnityEditor;
using HardCodeLab.RockTomate.Core.Definitions;
using HardCodeLab.RockTomate.Core.Preferences;

namespace HardCodeLab.RockTomate.Editor.Preferences
{
    /// <summary>
    /// Settings Provider for RockTomate
    /// </summary>
    public class RockTomateSettingsProvider : SettingsProvider
    {
        /// <inheritdoc />
        public RockTomateSettingsProvider(SerializedObject serializedObject) 
            : base(string.Format("Preferences/{0}", RockTomateDefinitions.General.AssetName), SettingsScope.User, RockTomateSettingsDrawer.GetKeywords(serializedObject))
        {
            label = RockTomateDefinitions.General.AssetName;
            guiHandler = searchContext =>
            {
                if (serializedObject.targetObject == null)
                    serializedObject = RTPreferences.GenerateSerializedObject();

                RockTomateSettingsDrawer.Draw(serializedObject);
            };
        }
    }
}