using System;
using UnityEngine;

namespace HardCodeLab.RockTomate.Core.Preferences
{
    [Serializable]
    public enum PlaySoundOnJobEndBehaviour
    {
        OnlyUnfocused,
        Always,
        Never,
    }
}