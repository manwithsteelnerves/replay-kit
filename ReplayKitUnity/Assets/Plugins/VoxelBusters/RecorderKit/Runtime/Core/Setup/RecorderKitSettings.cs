using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VoxelBusters.CoreLibrary;
using VoxelBusters.CoreLibrary.NativePlugins;

namespace VoxelBusters.RecorderKit
{
    public class RecorderKitSettings : SettingsObject
    {
        #region Static fields

        private     static      RecorderKitSettings     s_sharedInstance;

        private     static      UnityPackageDefinition  s_package;

        #endregion

        #region Fields

        [SerializeField]
        private     ReplayKitSettings           m_replayKitSettings             = new ReplayKitSettings();

        [SerializeField]
        private     GifRecorderSettings         m_gifRecorderSettings           = new GifRecorderSettings();

        #endregion

        #region Events

        public event System.Action OnSettingsUpdated;

        #endregion

        #region Static properties

        internal static UnityPackageDefinition Package
        {
            get
            {
                if (s_package == null)
                {
                    s_package   = new UnityPackageDefinition(
                        name: "com.voxelbusters.recorderKit",
                        displayName: "Recorder Kit",
                        version: "1.0.0",
                        defaultInstallPath: $"Assets/Plugins/VoxelBusters/RecorderKit");
                }
                return s_package;
            }
        }

        public static string PackageName => Package.Name;

        public static string DisplayName => Package.DisplayName;

        public static string Version => Package.Version;

        public static string DefaultSettingsAssetName => "RecorderKitSettings";

        public static string DefaultSettingsAssetPath => $"{Package.GetMutableResourcesPath()}/{DefaultSettingsAssetName}.asset";

        public static string PersistentDataPath => Package.PersistentDataPath;

        public static RecorderKitSettings Instance
        {
            get { return GetSharedInstanceInternal(); }
        }

        #endregion

        #region Properties

        public ReplayKitSettings ReplayKitSettings
        {
            get => m_replayKitSettings;
            internal set => m_replayKitSettings     = value;
        }

        public GifRecorderSettings GifRecorderSettings
        {
            get => m_gifRecorderSettings;
            internal set => m_gifRecorderSettings   = value;
        }

        #endregion

        #region Static methods

        public static RecorderKitSettings Create(ReplayKitSettings replayKitSettings = null, GifRecorderSettings gifRecorderSettings = null)
        {
            var     newInstance             = CreateInstance<RecorderKitSettings>();
            newInstance.ReplayKitSettings   = replayKitSettings ?? new ReplayKitSettings();
            newInstance.GifRecorderSettings = gifRecorderSettings ?? new GifRecorderSettings();

            return newInstance;
        }

        private static RecorderKitSettings GetSharedInstanceInternal(bool throwError = true)
        {
            if (null == s_sharedInstance)
            {
                // check whether we are accessing in edit or play mode
                var     assetPath   = DefaultSettingsAssetName;
                var     settings    = Resources.Load<RecorderKitSettings>(assetPath);
                if (throwError && (null == settings))
                {
                    throw Diagnostics.PluginNotConfiguredException();
                }

                // store reference
                s_sharedInstance = settings;
            }

            return s_sharedInstance;
        }

        #endregion

        #region Private methods

        private void OnValidate()
        {
            if (OnSettingsUpdated != null)
            {
                OnSettingsUpdated();
            }
        }

        #endregion
    }
}