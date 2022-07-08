using System;
using System.Linq;
using HardCodeLab.RockTomate.Core.Data;
using HardCodeLab.RockTomate.Core.Extensions;
using UnityEditor;
using UnityEngine;
using HardCodeLab.RockTomate.Core.Helpers;
using Object = UnityEngine.Object;

namespace HardCodeLab.RockTomate.Editor.Helpers
{
    public static class EditorUtils
    {
        /// <summary>
        /// Tries to find a first instance of a currently open window of given type.
        /// Unlike <see cref="EditorWindow.GetWindow"/> this doesn't create a new one if none are found
        /// </summary>
        /// <typeparam name="TEditorWindow">Type of EditorWindow that will be looked for.</typeparam>
        /// <returns>True if at least one window has been found. False if none were found.</returns>
        public static bool TryGetWindow<TEditorWindow>(out TEditorWindow window)
            where TEditorWindow : EditorWindow
        {
            var windows = Resources.FindObjectsOfTypeAll<TEditorWindow>();
            window = windows.FirstOrDefault();

            return windows.Length != 0;
        }
        
        /// <summary>
        /// Determines whether any instance of this window is open in Unity editor.
        /// </summary>
        /// <typeparam name="TEditorWindow">Editor window type to check.</typeparam>
        /// <returns>Returns true if at least window of this type is open.</returns>
        public static bool IsOpen<TEditorWindow>() 
            where TEditorWindow : EditorWindow
        {
            var windows = Resources.FindObjectsOfTypeAll<TEditorWindow>();
            return windows != null && windows.Length > 0;
        }

        public static void ShowEnumContextMenu<T>(T currentValue, Action<T> newValueCallback)
        {
            var enumValues = Enum.GetValues(typeof(T)).Cast<T>();
            var menu = new GenericMenu();

            foreach (var enumValue in enumValues)
            {
                var isSelected = Equals(enumValue, currentValue);
                var enumName = enumValue.ToString().SplitCamelCase();
                var value = enumValue;
                menu.AddItem(new GUIContent(enumName), isSelected, () =>
                {
                    newValueCallback.Invoke(value);
                    GUI.changed = true;
                });
            }

            menu.ShowAsContext();
        }

        /// <summary>
        /// Creates a texture of 1x1 with a specified color.
        /// </summary>
        /// <param name="color">Color of the texture</param>
        /// <returns>Returns a generated texture.</returns>
        public static Texture2D CreateColor(Color color)
        {
            return CreateColor(color, Vector2.one);
        }

        /// <summary>
        /// Creates a texture with a specified color
        /// </summary>
        /// <param name="color">Color of the texture</param>
        /// <param name="size">Size of the texture</param>
        /// <returns>Returns a generated texture.</returns>
        public static Texture2D CreateColor(Color color, Vector2 size)
        {
            var width = (int)size.x;
            var height = (int)size.y;
            var newTexture = new Texture2D(width, height);

            for (int i = 0; i < width; i++)
            {
                for (int j = 0; j < height; j++)
                {
                    newTexture.SetPixel(i, j, color);
                }
            }

            newTexture.Apply();
            return newTexture;
        }

        /// <summary>
        /// Shows an Open File dialog to select a Unity Asset file located WITHIN Unity's project directory.
        /// </summary>
        /// <param name="result">Resultant asset file. May be null.</param>
        /// <param name="title">Open File dialog title.</param>
        /// <param name="extension">File extension.</param>
        /// <typeparam name="TObject">Type of a Unity Asset Object.</typeparam>
        /// <returns>Returns true if file has been successfully specified and loaded.</returns>
        public static bool ShowOpenFileDialog<TObject>(out TObject result, string title = "Select an Asset...", string extension = "asset") 
            where TObject : Object
        {
            var filePath = EditorUtility.OpenFilePanel(title, Application.dataPath, extension);
            if (filePath.IsNullOrWhiteSpace())
            {
                result = null;
                return false;
            }

            filePath = PathHelpers.ConvertToAssetsPath(filePath);
            result = AssetDatabase.LoadAssetAtPath<TObject>(filePath);
            
            return result != null;
        }
    }
}