using System;
using UnityEngine;
using System.Collections.Generic;

namespace HardCodeLab.RockTomate.Core.Data
{
    /// <summary>
    /// Stores variables that can be reused across multiple jobs
    /// </summary>
    [Serializable]
    [CreateAssetMenu(fileName = DefaultName, menuName = "RockTomate/Variable Bank", order = 100)]
    public class VariableBank : SerializedData
    {
        public const string DefaultName = "VariableBank.rock.vars.asset";

        /// <summary>
        /// Stores variables
        /// </summary>
        [SerializeField]
        public List<BaseField> Variables = new List<BaseField>();

        public VariableBank CreateCopy()
        {
            var copy = CreateInstance<VariableBank>();
            copy.name = name;
            copy.Id = Id;

            copy.Variables.Clear();
            foreach (var originalVariable in Variables)
            {
                copy.Variables.Add(originalVariable.CreateCopy());
            }
            
            return copy;
        }
    }
}