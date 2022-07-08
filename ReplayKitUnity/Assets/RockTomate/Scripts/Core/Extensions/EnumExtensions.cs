using System;
using System.Linq;
using System.ComponentModel;
using System.Collections.Generic;
using UnityEditor;

namespace HardCodeLab.RockTomate.Core.Extensions
{
    public static class EnumExtensions
    {
        /// <summary>
        /// Gets the index of the value from a target enum.
        /// </summary>
        /// <param name="targetEnum">Enum from which number will be taken from.</param>
        /// <returns>Integer representing an index of the enum value.</returns>
        public static int GetValueIndex(this Enum targetEnum)
        {
            return (int)(object)targetEnum;
        }

        public static Enum[] GetEnumValues(Type enumType, bool excludeObsolete)
        {
            if (!enumType.IsEnum)
                throw new Exception(string.Format("\"{0}\" is not an enum type.", enumType.FullName));

            return Enum.GetValues(enumType)
                .Cast<Enum>()
                .Where(x => !excludeObsolete || !enumType.GetField(x.ToString()).HasAttribute<ObsoleteAttribute>())
                .ToArray();
        }

        public static bool TryParse<TEnum>(this string value, out TEnum result)
            where TEnum : struct, IConvertible
        {
            var retValue = value != null && Enum.IsDefined(typeof(TEnum), value);
            result = retValue ?
                (TEnum)Enum.Parse(typeof(TEnum), value) :
                default(TEnum);
            return retValue;
        }

        public static string[] GetEnumDisplayValues(Type enumType, bool excludeObsolete)
        {
            if (!enumType.IsEnum)
                throw new Exception(string.Format("\"{0}\" is not an enum type.", enumType.FullName));

            var enumDisplayValues = new List<string>();
            var enumValues = Enum.GetValues(enumType);

            foreach (var enumValue in enumValues)
            {
                var enumFieldInfo = enumType.GetField(enumValue.ToString());
                if (excludeObsolete && enumFieldInfo.HasAttribute<ObsoleteAttribute>())
                    continue;

                DescriptionAttribute enumDescriptionAttr;
                if (enumFieldInfo.TryGetAttribute(out enumDescriptionAttr))
                {
                    // if enum value has a description attribute
                    enumDisplayValues.Add(enumDescriptionAttr.Description);
                }
                else
                {
                    // if enum value has no description attribute
                    enumDisplayValues.Add(ObjectNames.NicifyVariableName(enumValue.ToString()));
                }
            }

            return enumDisplayValues.ToArray();
        }
    }
}