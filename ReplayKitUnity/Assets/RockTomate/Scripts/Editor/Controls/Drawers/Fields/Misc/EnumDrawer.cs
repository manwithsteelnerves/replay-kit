using System;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using HardCodeLab.RockTomate.Core.Data;
using HardCodeLab.RockTomate.Core.Extensions;

namespace HardCodeLab.RockTomate.Editor.Controls
{
    internal class EnumDrawerCache
    {
        public readonly GUIContent[] DisplayNames;
        public readonly Enum[] Values;
        public readonly bool HasFlags;

        private EnumDrawerCache(Type enumType)
        {
            HasFlags = enumType.HasAttribute<FlagsAttribute>();
            Values = EnumExtensions.GetEnumValues(enumType, true);
            DisplayNames = EnumExtensions.GetEnumDisplayValues(enumType, true)
                .Select(displayValue => new GUIContent(displayValue))
                .ToArray();
        }
        
        public static EnumDrawerCache Create(Type enumType)
        {
            if (!enumType.IsEnum)
                throw new Exception(string.Format("\"{0}\" is not an enum type.", enumType.FullName));

            var enumDrawerCache = new EnumDrawerCache(enumType);
            return enumDrawerCache;
        }
    }

    public class EnumDrawer : FieldDrawer<Enum>
    {
        /// <summary>
        /// Stores all enum values and their display counter-parts.
        /// </summary>
        private static readonly Dictionary<Enum, EnumDrawerCache> EnumDisplayValues 
            = new Dictionary<Enum, EnumDrawerCache>();

        private static EnumDrawerCache GetEnumCache(Enum enumClass)
        {
            EnumDrawerCache enumDrawerCache;
            if (!EnumDisplayValues.TryGetValue(enumClass, out enumDrawerCache))
            {
                enumDrawerCache = EnumDrawerCache.Create(enumClass.GetType());
                EnumDisplayValues.Add(enumClass, enumDrawerCache);
            }

            return enumDrawerCache;
        }

        /// <inheritdoc />
        protected override Enum OnRender(GUIContent content, Enum value, FormulaCollection formulaCollection)
        {
            var enumCache = GetEnumCache(value);
            if (enumCache.HasFlags)
                return EditorGUILayout.EnumFlagsField(content, value);

            EditorGUI.BeginChangeCheck();

            var enumValues = enumCache.Values;
            var enumDisplayValues = enumCache.DisplayNames;

            int selectedIndex = Array.IndexOf(enumValues, value);
            selectedIndex = EditorGUILayout.Popup(content, selectedIndex, enumDisplayValues);

            if (EditorGUI.EndChangeCheck())
            {
                return enumValues[selectedIndex];
            }

            return value;
        }

        /// <inheritdoc />
        protected override Enum OnRender(Rect rect, GUIContent content, Enum value)
        {
            var enumCache = GetEnumCache(value);
            if (enumCache.HasFlags)
                return EditorGUILayout.EnumFlagsField(content, value);

            EditorGUI.BeginChangeCheck();

            var enumValues = enumCache.Values;
            var enumDisplayValues = enumCache.DisplayNames;

            int selectedIndex = Array.IndexOf(enumValues, value);
            selectedIndex = EditorGUI.Popup(rect, content, selectedIndex, enumDisplayValues);

            if (EditorGUI.EndChangeCheck())
            {
                return enumValues[selectedIndex];
            }

            return value;
        }
    }
}