using UnityEditor;
using HardCodeLab.RockTomate.Core.Preferences;

namespace HardCodeLab.RockTomate.Editor.Preferences
{
    /// <summary>
    /// Used to register RockTomate's settings provider.
    /// </summary>
    public static class RockTomateSettingsMenu
    {
        [SettingsProvider]
        public static SettingsProvider CreateSettingsProvider()
        {
            var serializedObject = RTPreferences.GenerateSerializedObject();
            var provider = new RockTomateSettingsProvider(serializedObject);
            return provider;
        }
    }
}