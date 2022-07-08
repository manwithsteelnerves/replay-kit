using UnityEditor;
using UnityEngine;

namespace HardCodeLab.RockTomate.Editor.Extensions
{
    /// <summary>
    /// Extensions for editor windows.
    /// </summary>
    public static class EditorWindowExtensions
    {
        /// <summary>
        /// Calculates the Rect of the window to be centered to monitor screen.
        /// </summary>
        /// <param name="window">Window which rect will be calculated.</param>
        /// <returns>Calculated rect.</returns>
        public static Rect CalculateCenterWindowRect(this EditorWindow window)
        {
            var windowRect = window.position;
            windowRect.center = new Rect(0f, 0f, Screen.currentResolution.width, Screen.currentResolution.height).center;
            return windowRect;
        }
    }
}