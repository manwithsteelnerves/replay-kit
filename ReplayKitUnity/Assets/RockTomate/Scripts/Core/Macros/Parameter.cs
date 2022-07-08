using System;

namespace HardCodeLab.RockTomate.Core.Macros
{
    /// <summary>
    /// Used to store parameter info of a Macro.
    /// </summary>
    public class Parameter
    {
        /// <summary>
        /// Type of the argument.
        /// </summary>
        public readonly Type Type;

        /// <summary>
        /// Name of the parameter.
        /// </summary>
        public readonly string Name;

        /// <summary>
        /// Brief description of an argument.
        /// </summary>
        public readonly string Description;

        private Parameter(Type type, string name, string description)
        {
            Type = type;
            Name = name;
            Description = description;
        }

        /// <summary>
        /// Returns an instance of a <see cref="Parameter"/>.
        /// </summary>
        /// <param name="description">Brief description about this parameter.</param>
        /// <returns>An instance of <see cref="Parameter"/>.</returns>
        public static Parameter Create<T>(string description)
        {
            return new Parameter(typeof(T), typeof(T).Name, description);
        }

        /// <summary>
        /// Returns an instance of a <see cref="Parameter"/>.
        /// </summary>
        /// <param name="name">Name of the parameter.</param>
        /// <param name="description">Brief description about this parameter.</param>
        /// <returns>An instance of <see cref="Parameter"/>.</returns>
        public static Parameter Create<T>(string name, string description)
        {
            return new Parameter(typeof(T), name, description);
        }

        protected bool Equals(Parameter other)
        {
            return Type == other.Type;
        }

        /// <inheritdoc />
        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj))
                return false;

            if (ReferenceEquals(this, obj))
                return true;

            if (obj.GetType() != GetType())
                return false;

            return Equals((Parameter) obj);
        }

        /// <inheritdoc />
        public override int GetHashCode()
        {
            return (Type != null ? Type.GetHashCode() : 0);
        }
    }
}