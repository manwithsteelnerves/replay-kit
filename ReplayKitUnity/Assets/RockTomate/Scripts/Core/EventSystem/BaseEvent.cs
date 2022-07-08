using System;
using HardCodeLab.RockTomate.Core.Macros;
using HardCodeLab.RockTomate.Core.Logging;
using HardCodeLab.RockTomate.Core.Extensions;

namespace HardCodeLab.RockTomate.Core.Events
{
    public delegate void GenericEventDelegate(Type eventType, object[] args);

    /// <summary>
    /// Used to define an event system
    /// </summary>
    public abstract class BaseEvent
    {
        /// <summary>
        /// Cached parameters.
        /// </summary>
        private Parameter[] _parameters;

        /// <summary>
        /// Gets parameter specifications of this Event.
        /// </summary>
        public Parameter[] Parameters
        {
            get { return _parameters ?? (_parameters = GetParameters() ?? new Parameter[0]); }
        }

        /// <summary>
        /// Means to subscribe to an event.
        /// </summary>
        public event GenericEventDelegate Event;

        protected BaseEvent()
        {
            Subscribe();
        }

        /// <summary>
        /// Subscribe to Unity's API event.
        /// Note, you can't un-subscribe from Unity's API event after subscription.
        /// That's because subscription does not survive re-compilation, making it unnecessary to unsubscribe from events.
        /// </summary>
        private void Subscribe()
        {
            OnSubscribe();
        }

        /// <summary>
        /// Called when event gets invoked.
        /// </summary>
        protected void OnEventInvoke()
        {
            OnEventInvoke(new object[0]);
        }
        
        /// <summary>
        /// Called when event gets invoked.
        /// </summary>
        /// <param name="args">Passed arguments.</param>
        protected void OnEventInvoke(object[] args)
        {
            if (Event == null)
                return;
            
            // make sure parameters are valid
            if (!ValidateParameters(args, Parameters))
            {
                RockLog.WriteLine(LogTier.Error, string.Format("Parameter mismatch for event of type \"{0}\". Expected: [{1}]. Actual [{2}]",
                    GetType().FullName, Parameters.ToStringContents(), args.ToStringContents()));
                return;
            }

            Event.Invoke(GetType(), args);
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

            // check that parameter argument types match
            for (int i = 0; i < arguments.Length; i++)
            {
                if (arguments[i].GetType() != parameters[i].Type)
                    return false;
            }
            
            return true;
        }

        /// <summary>
        /// Returns event parameters of this event.
        /// </summary>
        /// <returns>An array of instances of <see cref="Parameter"/></returns>
        protected abstract Parameter[] GetParameters();
        
        /// <summary>
        /// Called when this function needs to be connected to Unity's API event.
        /// </summary>
        protected abstract void OnSubscribe();
    }
}