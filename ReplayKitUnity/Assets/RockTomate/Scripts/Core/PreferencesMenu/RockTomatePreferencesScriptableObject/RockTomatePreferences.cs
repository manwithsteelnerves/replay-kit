using System;
using HardCodeLab.RockTomate.Core.Data;
using UnityEngine;
using HardCodeLab.RockTomate.Libraries.OdinSerializer;

namespace HardCodeLab.RockTomate.Core.Preferences
{
    /// <summary>
    /// Stores all RockTomate preferences.
    /// </summary>
    [Serializable]
    public sealed class RockTomatePreferences : SerializedScriptableObject
    {
        [Header("General")]
        [Tooltip("Specifies when to play system sound when job finishes executing.")]
        public PlaySoundOnJobEndBehaviour PlaySoundOnJobEnd = PlaySoundOnJobEndBehaviour.OnlyUnfocused;

        [Tooltip("Specifies whether formulas are enabled by default for new Steps")]
        public bool FormulasEnabledByDefault = false;

        [Header("Editor")]
        [Tooltip("If true, comments will be auto-converted to upper-case.")]
        public bool CommentsAreUppercase = true;

        [Tooltip("Maximum number of recent jobs RockTomate will remember.")]
        [Range(5, 20)]
        public int MaxRecentJobHistorySize = 5;

        [Tooltip("Height of the \"Notes\" field in Step properties.")]
        [Range(20, 250)]
        public float NotesFieldHeight = 50;

        [Header("Job Session Console")]
        [Tooltip("If enabled, log entries from the previous Job Session will be deleted.")]
        public bool ClearOnJobStart = true;

#if UNITY_2019_1_OR_NEWER
        [Header("Shortcut Mapping")]
        public Job ShortcutJob1;
        public Job ShortcutJob2;
        public Job ShortcutJob3;
        public Job ShortcutJob4;
        public Job ShortcutJob5;
        public Job ShortcutJob6;
        public Job ShortcutJob7;
        public Job ShortcutJob8;
        public Job ShortcutJob9;
        public Job ShortcutJob10;
#endif
    }
}