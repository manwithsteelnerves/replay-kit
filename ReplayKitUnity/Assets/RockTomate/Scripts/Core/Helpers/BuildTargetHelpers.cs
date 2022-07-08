using System;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using HardCodeLab.RockTomate.Core.Extensions;

namespace HardCodeLab.RockTomate.Core.Helpers
{
    public static class BuildTargetHelpers
    {
        /// <summary>
        /// Gets a list of all supported build targets.
        /// </summary>
        /// <returns>Returns a list of supported targets.</returns>
        public static List<BuildTarget> GetSupportedBuildTargets()
        {
            var buildTargets = new List<BuildTarget>();
            var enumType = typeof(BuildTarget);
            var buildTargetEnumValues = Enum.GetValues(typeof(BuildTarget));

            #if UNITY_2017_3_OR_NEWER
            // because 'StandaloneOSX' and its deprecated counterpart 'StandaloneOSXUniversal' have same index,
            // the method below would treat them both as deprecated
            // therefore, it needs to be added manually
            if (BuildTarget.StandaloneOSX.IsBuildTargetSupported())
                buildTargets.Add(BuildTarget.StandaloneOSX);
            #endif

            foreach (BuildTarget buildTargetEnumValue in buildTargetEnumValues)
            {
                // exclude build targets which are not supported
                if (!buildTargetEnumValue.IsBuildTargetSupported())
                    continue;

                var enumName = buildTargetEnumValue.ToString();
                if (string.IsNullOrEmpty(enumName))
                    continue;

                if (buildTargetEnumValue == BuildTarget.NoTarget)
                    continue;

                var memInfo = enumType.GetMember(enumName).FirstOrDefault();
                if (memInfo == null || memInfo.HasAttribute<ObsoleteAttribute>())
                    continue;

                buildTargets.Add(buildTargetEnumValue);
            }

            return buildTargets;
        }
    }
}