using System;
using System.ComponentModel;
using System.Globalization;
using UnityEngine;
using HardCodeLab.RockTomate.Core.Data;

namespace HardCodeLab.RockTomate.Core.Converters
{
    [TypeConverter(typeof(UnityGameObject))]
    public class UnityGameObjectConverter : TypeConverter
    {
        /// <inheritdoc />
        public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
        {
            if (sourceType == typeof(string))
                return true;

            if (sourceType == typeof(GameObject))
                return true;

            if (sourceType == typeof(UnityGameObject))
                return true;

            return base.CanConvertFrom(context, sourceType);
        }

        /// <inheritdoc />
        public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
        {
            if (destinationType == typeof(string))
                return true;

            if (destinationType == typeof(GameObject))
                return true;

            return base.CanConvertTo(context, destinationType);
        }

        /// <inheritdoc />
        public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
        {
            if (value is UnityGameObject)
                return value;

            if (!(value is string)) 
                return base.ConvertFrom(context, culture, value);

            string text = (string)value;
            var gameObject = GameObject.Find(text);
            if (gameObject != null)
                return UnityGameObject.Create(gameObject);

            gameObject = GameObject.FindWithTag(text);
            if (gameObject != null)
                return UnityGameObject.Create(gameObject);

            return base.ConvertFrom(context, culture, value);
        }

        /// <inheritdoc />
        public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
        {
            var unityGameObject = (UnityGameObject)value;

            if (destinationType == typeof(UnityGameObject))
                return unityGameObject;

            if (destinationType == typeof(string))
                return unityGameObject.Name;

            if (destinationType == typeof(GameObject))
                return unityGameObject.Value;

            return base.ConvertTo(context, culture, value, destinationType);
        }
    }
}