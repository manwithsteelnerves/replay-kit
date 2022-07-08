using System;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using HardCodeLab.RockTomate.Core.Data;
using HardCodeLab.RockTomate.Core.Extensions;

namespace HardCodeLab.RockTomate.Editor.Controls
{
    using EnumDisplayValues_T = Dictionary<Enum, EnumDrawerCache>;

    public class EnumDrawerCache
    {
        public Type EnumType;
        public GUIContent[] DisplayNames;
        public Enum[] Values;

        public static EnumDrawerCache Create(Type enumType)
        {
            if (!enumType.IsEnum)
                throw new Exception(string.Format("\"{0}\" is not an enum type.", enumType.FullName));

            var enumDrawerCache = new EnumDrawerCache();

            var enumValues = EnumExtensions.GetEnumValues(enumType, true);
            var enumDisplayNames = EnumExtensions.GetEnumDisplayValues(enumType, true)
                .Select(displayValue => new GUIContent(displayValue))
                .ToArray();

            enumDrawerCache.EnumType = enumType;
            enumDrawerCache.Values = enumValues;
            enumDrawerCache.DisplayNames = enumDisplayNames;

            return enumDrawerCache;
        }
    }

    public class EnumDrawer : FieldDrawer<Enum>
    {
        /// <summary>
        /// Stores all enum values and their display counter-parts.
        /// </summary>
        private static readonly EnumDisplayValues_T EnumDisplayValues = new EnumDisplayValues_T();

        private static EnumDrawerCache GetEnumValuesTuple(Enum enumClass)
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
            bool hasFlags = value.GetType().HasAttribute<FlagsAttribute>();

            if (hasFlags)
            {
                return EditorGUILayout.EnumFlagsField(content, value);
            }

            EditorGUI.BeginChangeCheck();

            var enumDrawerCache = GetEnumValuesTuple(value);
            var enumValues = enumDrawerCache.Values;
            var enumDisplayValues = enumDrawerCache.DisplayNames;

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
            bool hasFlags = value.GetType().HasAttribute<FlagsAttribute>();

            if (hasFlags)
            {
                return EditorGUI.EnumFlagsField(rect, content, value);
            }

            EditorGUI.BeginChangeCheck();

            var enumDrawerCache = GetEnumValuesTuple(value);
            var enumValues = enumDrawerCache.Values;
            var enumDisplayValues = enumDrawerCache.DisplayNames;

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