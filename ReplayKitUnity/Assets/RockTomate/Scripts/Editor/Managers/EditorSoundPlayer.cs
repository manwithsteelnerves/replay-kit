using System;
using UnityEditor;
using UnityEditorInternal;
using HardCodeLab.RockTomate.Core.Managers;
using HardCodeLab.RockTomate.Core.Definitions;
using HardCodeLab.RockTomate.Core.Preferences;

namespace HardCodeLab.RockTomate.Editor.Managers
{
    /// <summary>
    /// Responsible for playing sounds when Job has ended running (unless specified otherwise).
    /// </summary>
    public static class EditorSoundPlayer
    {
        [InitializeOnLoadMethod]
        private static void Setup()
        {
            JobSessionController.SessionEnd += OnSessionEnd;
        }

        private static void OnSessionEnd()
        {
            // play a beeping sound when the job session finishes (unless specified otherwise)
            if (!RockTomateDefinitions.General.IsBatchMode)
            {
                switch (RTPreferences.Data.PlaySoundOnJobEnd)
                {
                    case PlaySoundOnJobEndBehaviour.Always:
                        EditorApplication.Beep();
                        break;

                    case PlaySoundOnJobEndBehaviour.OnlyUnfocused:
                        if (!InternalEditorUtility.isApplicationActive)
                            EditorApplication.Beep();
                        break;

                    case PlaySoundOnJobEndBehaviour.Never:
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }
        }
    }
}