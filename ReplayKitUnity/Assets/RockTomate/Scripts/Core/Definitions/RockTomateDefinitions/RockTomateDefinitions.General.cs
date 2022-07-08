#if UNITY_2018_2_OR_NEWER
using UnityEngine;
#else
using System;
using HardCodeLab.RockTomate.Core.Extensions;
#endif

namespace HardCodeLab.RockTomate.Core.Definitions
{
    /// <summary>
    /// Stores common definitions.
    /// </summary>
    public static partial class RockTomateDefinitions
    {
        public static class General
        {
            public const string AssetName = "RockTomate";

            /// <summary>
            /// Returns true if Unity is running in batch mode.
            /// </summary>
            public static readonly bool IsBatchMode
#if UNITY_2018_2_OR_NEWER
                = Application.isBatchMode;
#else
                = Environment.CommandLine.Contains("-batchmode", StringComparison.InvariantCultureIgnoreCase);
#endif
        }
    }
}