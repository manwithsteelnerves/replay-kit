using System;

namespace HardCodeLab.RockTomate.Core.Helpers
{
    /// <summary>
    /// Used to store references to internal UnityEditor types.
    /// </summary>
    public static class InternalEditorTypes
    {
        /// <summary>
        /// UnityEditor.SceneHierarchyWindow
        /// </summary>
        public static readonly Type SceneHierarchyWindowType = Type.GetType("UnityEditor.SceneHierarchyWindow,UnityEditor.dll");
        
        /// <summary>
        /// UnityEditor.Modules.ModuleManager
        /// </summary>
        public static readonly Type ModuleManagerType = Type.GetType("UnityEditor.Modules.ModuleManager,UnityEditor.dll");
        
        /// <summary>
        /// UnityEditor.ConsoleWindow
        /// </summary>
        public static readonly Type ConsoleWindowType = Type.GetType("UnityEditor.ConsoleWindow,UnityEditor.dll");
    }
}