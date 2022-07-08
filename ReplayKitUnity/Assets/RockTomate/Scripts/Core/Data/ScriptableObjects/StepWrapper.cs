using System;
using UnityEngine;
using HardCodeLab.RockTomate.Core.Steps;

namespace HardCodeLab.RockTomate.Core.Data
{
    /// <summary>
    /// Used to store reference to a currently selected step.
    /// This wrapper is used to be able to render step properties inside of Inspector Window.
    /// </summary>
    public class StepWrapper : ScriptableObject
    {
        /// <summary>
        /// Selected step.
        /// </summary>
        [NonSerialized]
        public Step Step;
    }
}