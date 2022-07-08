using HardCodeLab.RockTomate.Core.Data;
using HardCodeLab.RockTomate.Core.Helpers;

namespace HardCodeLab.RockTomate.Core.Macros
{
    public abstract class BaseMacro
    {
        /// <summary>
        /// Cached parameters.
        /// </summary>
        private Parameter[] _parameters;

        /// <summary>
        /// Gets parameter specifications of this macro.
        /// </summary>
        public Parameter[] Parameters
        {
            get { return _parameters ?? (_parameters = GetParameters()); }
        }

        /// <summary>
        /// Returns required parameters of this macro.
        /// </summary>
        /// <returns>An array of instance of <see cref="Parameter"/></returns>
        protected abstract Parameter[] GetParameters();

        /// <summary>
        /// Invokes the macro
        /// </summary>
        /// <param name="context">Job Context.</param>
        /// <param name="args">Array of arguments.</param>
        /// <returns>Returns a resultant object.</returns>
        public abstract object Invoke(JobContext context, params object[] args);

        /// <summary>
        /// Gets an argument from an array and tries to parse it.
        /// If conversion fails, a default value is returned.
        /// </summary>
        /// <typeparam name="T">Type to parse to.</typeparam>
        /// <param name="args">Arguments array.</param>
        /// <param name="index">Index of an argument to parse.</param>
        /// <returns>Parsed argument.</returns>
        protected static T GetArg<T>(object[] args, int index)
        {
            // check if the argument is out of range
            if (index >= args.Length)
                return default(T);

            var argObject = args[index];

            if (TypeHelpers.TryConvertObject(argObject, typeof(T), out argObject))
            {
                return (T)argObject;
            }

            return default(T);
        }

        /// <summary>
        /// Validates supplied parameters
        /// </summary>
        /// <param name="arguments">Passed arguments.</param>
        /// <param name="parameters">Parameters to check against.</param>
        /// <returns>Returns true if parameters are valid.</returns>
        public static bool ValidateParameters(object[] arguments, Parameter[] parameters)
        {
            // check if the length of arguments is valid
            if (arguments.Length != parameters.Length)
                return false;

            return true;
        }
    }

    /// <summary>
    /// Base class of a macro method.
    /// </summary>
    /// <typeparam name="TReturn">Return type of this macro.</typeparam>
    public abstract class BaseMacro<TReturn> : BaseMacro
    {
        public override object Invoke(JobContext context, params object[] args)
        {
            return OnInvoke(context, args);
        }

        protected abstract TReturn OnInvoke(JobContext context, params object[] args);
    }

    /// <summary>
    /// Base class for output field macro methods.
    /// </summary>
    public abstract class BaseOutputMacro : BaseMacro<bool>
    {
        /// <inheritdoc />
        protected override bool OnInvoke(JobContext context, params object[] args)
        {
            var variableName = GetArg<string>(args, 0);
            var newValue = GetArg<object>(args, 1);

            return OnVariableUpdate(context, variableName, newValue);
        }

        /// <summary>
        /// Tries to get an existing variable field. If it doesn't exist, a new one is created and appended to JobContext.
        /// </summary>
        /// <param name="context">Context where variable will be searched for</param>
        /// <param name="variableName">Name of the variable</param>
        /// <param name="field">Resultant field.</param>
        /// <returns>Returns true if field has been found.</returns>
        protected void GetOrCreateField<T>(JobContext context, string variableName, out BaseField field)
        {
            if (context.TryGetField(variableName, out field))
                return;

            // create a new field of type if it doesn't exist
            field = Field<T>.Create(variableName, default(T));
            context.Add(field);
        }

        /// <summary>
        /// Called when trying to update the variable value.
        /// </summary>
        /// <param name="context">Job context.</param>
        /// <param name="variableName">Name of the variable which value must be modified.</param>
        /// <param name="newValue">New value.</param>
        /// <returns>Returns true if update was a success.</returns>
        protected abstract bool OnVariableUpdate(JobContext context, string variableName, object newValue);
    }
}