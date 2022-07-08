using System;
using System.Globalization;
using System.ComponentModel;
using UnityEditor;
using UnityEngine.SceneManagement;
using HardCodeLab.RockTomate.Core.Data;

namespace HardCodeLab.RockTomate.Core.Converters
{
    [TypeConverter(typeof(UnityScene))]
    public class UnitySceneConverter : TypeConverter
    {
        /// <inheritdoc />
        public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
        {
            if (sourceType == typeof(string))
                return true;

            if (sourceType == typeof(Scene))
                return true;    

            if (sourceType == typeof(SceneAsset))
                return true;

            return base.CanConvertFrom(context, sourceType);
        }

        /// <inheritdoc />
        public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
        {
            if (destinationType == typeof(string))
                return true;

            if (destinationType == typeof(Scene))
                return true;

            if (destinationType == typeof(SceneAsset))
                return true;

            return base.CanConvertTo(context, destinationType);
        }

        /// <inheritdoc />
        public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
        {
            if (value is UnityScene)
                return value;

            if (value is string)
                return new UnityScene((string)value);

            if (value is Scene)
                return new UnityScene((Scene)value);

            if (value is SceneAsset)
                return new UnityScene((SceneAsset)value);

            return base.ConvertFrom(context, culture, value);
        }

        /// <inheritdoc />
        public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
        {
            var unityScene = (UnityScene)value;

            if (destinationType == typeof(UnityScene))
                return unityScene;

            if (destinationType == typeof(string))
                return unityScene.ScenePath;

            if (destinationType == typeof(SceneAsset))
                return unityScene.Asset;

            if (destinationType == typeof(Scene))
                return unityScene.Value;

            return base.ConvertTo(context, culture, value, destinationType);
        }
    }
}