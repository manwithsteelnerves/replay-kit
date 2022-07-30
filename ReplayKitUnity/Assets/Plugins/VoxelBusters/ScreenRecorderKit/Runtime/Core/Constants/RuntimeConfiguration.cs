using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VoxelBusters.CoreLibrary.NativePlugins;

namespace VoxelBusters.ScreenRecorderKit
{
    internal static class RuntimeConfiguration
    {
        #region Constants

        private     const   string      kMainAssembly                   = "VoxelBusters.RecorderKit";

        private     const   string      kRootNamespaceReplayKit         = "VoxelBusters.RecorderKit.ReplayKitCore";

        #endregion

        #region Static properties

        public static NativeFeatureRuntimeConfiguration ReplayKit { get; private set; } = new NativeFeatureRuntimeConfiguration(
            packages: new NativeFeatureRuntimePackage[]
            {
                new NativeFeatureRuntimePackage(platform: RuntimePlatform.IPhonePlayer, assembly: $"{kMainAssembly}.iOSModule",     ns: $"{kRootNamespaceReplayKit}.iOS",        nativeInterfaceType: "ReplayKitInterface"),
                new NativeFeatureRuntimePackage(platform: RuntimePlatform.tvOS,         assembly: $"{kMainAssembly}.iOSModule",     ns: $"{kRootNamespaceReplayKit}.iOS",        nativeInterfaceType: "ReplayKitInterface"),
                new NativeFeatureRuntimePackage(platform: RuntimePlatform.Android,      assembly: $"{kMainAssembly}.AndroidModule", ns: $"{kRootNamespaceReplayKit}.Android",    nativeInterfaceType: "ReplayKitInterface"),
            },
            simulatorPackage: new NativeFeatureRuntimePackage(assembly: $"{kMainAssembly}.SimulatorModule", ns: $"{kRootNamespaceReplayKit}.Simulator", nativeInterfaceType: "ReplayKitInterface"),
            fallbackPackage: new NativeFeatureRuntimePackage(assembly: kMainAssembly, ns: kRootNamespaceReplayKit, nativeInterfaceType: "NullReplayKitInterface"));

        #endregion
    }
}