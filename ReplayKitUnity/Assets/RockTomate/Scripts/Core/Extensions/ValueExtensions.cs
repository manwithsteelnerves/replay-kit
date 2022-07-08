namespace HardCodeLab.RockTomate.Core.Extensions
{
    public static class ValueExtensions
    {
        /// <summary>
        /// Checks whether a given value is null or empty.
        /// </summary>
        /// <param name="value">Value which will be checked.</param>
        /// <returns>Returns true if the value is null or empty.</returns>
        public static bool IsNullOrEmpty(this object value)
        {
            var stringValue = value as string;
            if (stringValue != null)
                return string.IsNullOrEmpty(stringValue);

            return value == null;
        }
    }
}