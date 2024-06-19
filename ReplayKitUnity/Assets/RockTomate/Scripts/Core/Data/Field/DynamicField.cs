using System;
using HardCodeLab.RockTomate.Core.Logging;

namespace HardCodeLab.RockTomate.Core.Data
{
    /// <summary>
    /// Used to store a delegate with a return type of object (doesn't accept any parameters)
    /// </summary>
    public class DynamicField<T> : BaseField
    {
        /// <summary>
        /// Stores the func delegate
        /// </summary>
        private readonly Func<T> _predicate;

        /// <summary>
        /// Creates a new instance of a <see cref="DynamicField{TValue}"/>.
        /// </summary>
        /// <param name="name">Name of this dynamic field.</param>
        /// <param name="predicate">Func delegate which will be executed when requested.</param>
        /// <returns>Returns an instance of <see cref="DynamicField{TValue}"/>.</returns>
        public static DynamicField<T> Create(string name, Func<T> predicate)
        {
            return new DynamicField<T>(name, predicate);
        }

        protected DynamicField(string name, Func<T> predicate)
        {
            Name = name.Trim('%');
            IsReadOnly = true;
            ReturnType = typeof(T);
            _predicate = predicate;
        }

        public override object GetValue(JobContext context = null)
        {
            return _predicate();
        }

        public override void SetValue(object newValue)
        {
            RockLog.WriteLine(LogTier.Error, "You can't change value of dynamic fields.");
        }
    }
}