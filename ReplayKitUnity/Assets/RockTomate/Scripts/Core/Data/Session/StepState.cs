using System;
using System.Collections.Generic;
using UnityEngine;
using HardCodeLab.RockTomate.Core.Enums;
using HardCodeLab.RockTomate.Core.Steps;

namespace HardCodeLab.RockTomate.Core.Data
{
    /// <summary>
    /// Stores a current state of a Step
    /// </summary>
    [Serializable]
    public class StepState
    {
        /// <summary>
        /// Last status of the step.
        /// </summary>
        public StepStatus Status = StepStatus.None;

        /// <summary>
        /// Fields which values have been resolved by formula for this Step.
        /// </summary>
        [SerializeField]
        private Dictionary<string, object> _runtimeData = new Dictionary<string, object>();

        /// <summary>
        /// Gets the data value
        /// </summary>
        /// <typeparam name="T">Data type</typeparam>
        /// <param name="key">Data key</param>
        /// <param name="defaultValue">Default value which will be returned if key not found.</param>
        /// <returns>Returns data value</returns>
        public T Get<T>(string key, T defaultValue = default(T))
        {
            object value;
            if (!_runtimeData.TryGetValue(key, out value))
            {
                _runtimeData.Add(key, defaultValue);
                return defaultValue;
            }

            return (T)value;
        }

        /// <summary>
        /// Sets the runtime data to a new value.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key">Data key</param>
        /// <param name="value">New value</param>
        public void Set<T>(string key, T value)
        {
            if (!_runtimeData.ContainsKey(key))
            {
                _runtimeData.Add(key, value);
                return;
            }

            _runtimeData[key] = value;
        }

        /// <summary>
        /// Creates a new instance of a state from step
        /// </summary>
        /// <param name="step"></param>
        /// <returns></returns>
        public static StepState Create(Step step)
        {
            return new StepState();
        }
    }
}