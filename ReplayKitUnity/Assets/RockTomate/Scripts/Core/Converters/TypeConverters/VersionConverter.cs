using System;
using System.ComponentModel;
using System.Globalization;
using Version = HardCodeLab.RockTomate.Core.Data.Version;

namespace HardCodeLab.RockTomate.Core.Converters
{
    [TypeConverter(typeof(Version))]
    public class VersionConverter : TypeConverter
    {
        /// <inheritdoc />
        public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
        {
            if (sourceType == typeof(string))
                return true;

            return base.CanConvertFrom(context, sourceType);
        }

        /// <inheritdoc />
        public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
        {
            if (destinationType == typeof(string))
                return true;

            return base.CanConvertTo(context, destinationType);
        }

        /// <inheritdoc />
        public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
        {
            if (value is Version)
                return value;

            var str = value as string;
            if (str != null)
            {
                Version version;
                if (!Version.TryParse(str, out version))
                {
                    return base.ConvertFrom(context, culture, value);;
                }

                return version;
            }

            return base.ConvertFrom(context, culture, value);
        }

        /// <inheritdoc />
        public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
        {
            var version = (Version)value;

            if (destinationType == typeof(Version))
                return version;

            if (destinationType == typeof(string))
                return version.ToString();

            return base.ConvertTo(context, culture, value, destinationType);
        }
    }
}