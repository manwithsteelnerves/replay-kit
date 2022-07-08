namespace HardCodeLab.RockTomate.Core.Delegates
{
    public class FieldDelegates
    {
        /// <summary>
        /// Delegate used to set the value of the field.
        /// </summary>
        /// <param name="target">The new value.</param>
        /// <param name="value">The new value.</param>
        public delegate void SetFieldValueDelegate(object target, object value);

        /// <summary>
        /// Delegare used to get the value of the field.
        /// </summary>
        /// <param name="target"></param>
        /// <returns>Returns value of the field.</returns>
        public delegate object GetFieldValueDelegate(object target);
    }
}