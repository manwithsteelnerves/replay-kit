#if UNITY_2019_1_OR_NEWER
using HardCodeLab.RockTomate.Core.Data;
using HardCodeLab.RockTomate.Core.Definitions;
using HardCodeLab.RockTomate.Core.Preferences;
using UnityEditor.ShortcutManagement;
using UnityEngine;

namespace HardCodeLab.RockTomate.Core.Managers
{
    /// <summary>
    /// Used to run jobs based on shortcut keys
    /// </summary>
    public static class JobShortcutRegistry
    {
        private const string BaseShortcutName = RockTomateDefinitions.General.AssetName + "/Run RockTomate Job ";
        private const string BaseShortcutId = "HardCodeLab.RockTomate.RunJob";

        private static void RunJob(Job job)
        {
            if (job == null)
            {
                Debug.LogWarning("You haven't assigned a Job to this shortcut. Please assign a Job in `Preferences > RockTomate` and try again.");
                return;
            }

            JobSessionController.StartSession(job);
        }

        [Shortcut(BaseShortcutId + "1", displayName = BaseShortcutName + "1")]
        public static void RunJob1() { RunJob(RTPreferences.Data.ShortcutJob1); }

        [Shortcut(BaseShortcutId + "2", displayName = BaseShortcutName + "2")]
        public static void RunJob2() { RunJob(RTPreferences.Data.ShortcutJob2); }

        [Shortcut(BaseShortcutId + "3", displayName = BaseShortcutName + "3")]
        public static void RunJob3() { RunJob(RTPreferences.Data.ShortcutJob3); }

        [Shortcut(BaseShortcutId + "4", displayName = BaseShortcutName + "4")]
        public static void RunJob4() { RunJob(RTPreferences.Data.ShortcutJob4); }

        [Shortcut(BaseShortcutId + "5", displayName = BaseShortcutName + "5")]
        public static void RunJob5() { RunJob(RTPreferences.Data.ShortcutJob5); }

        [Shortcut(BaseShortcutId + "6", displayName = BaseShortcutName + "6")]
        public static void RunJob6() { RunJob(RTPreferences.Data.ShortcutJob6); }

        [Shortcut(BaseShortcutId + "7", displayName = BaseShortcutName + "7")]
        public static void RunJob7() { RunJob(RTPreferences.Data.ShortcutJob7); }

        [Shortcut(BaseShortcutId + "8", displayName = BaseShortcutName + "8")]
        public static void RunJob8() { RunJob(RTPreferences.Data.ShortcutJob8); }

        [Shortcut(BaseShortcutId + "9", displayName = BaseShortcutName + "9")]
        public static void RunJob9() { RunJob(RTPreferences.Data.ShortcutJob9); }

        [Shortcut(BaseShortcutId + "10", displayName = BaseShortcutName + "10")]
        public static void RunJob10() { RunJob(RTPreferences.Data.ShortcutJob10); }
    }
}
#endif