using UnityEngine;
using System.Collections;
using VoxelBusters.ReplayKit.Common.Utility;
using VoxelBusters.ReplayKit.Common.UASUtils;
using System;

#if UNITY_EDITOR
using UnityEditor;

#endif

namespace VoxelBusters.ReplayKit.Internal
{
	public partial class ReplayKitSettings : SharedScriptableObject<ReplayKitSettings>, IAssetStoreProduct
	{
		/// <summary>
		/// Application Settings specific to Android platform.
		/// </summary>
		[System.Serializable]
		public class AndroidSettings : BasePlatformSettings
		{
            [SerializeField]
            [Tooltip("Set the max resolution at which you want to record. Setting higher resolution will have larger final video sizes.")]
            private VideoQuality m_videoMaxQuality = VideoQuality.QUALITY_720P;

            [SerializeField]
            [Tooltip("Enabling custom bitrates lets you set recommended bitrates compared to default values which give very big file sizes")]
            private CustomBitRateSetting m_customVideoBitrate;

            [SerializeField]
            [NotifySettingsOnValueChange]
            [Tooltip("Use external storage for recording videos. This option allows to save the recorded videos automatically to gallery.")]
            private bool m_useExternalStorage;

            public VideoQuality VideoMaxQuality
			{
				get 
				{
					return m_videoMaxQuality;
				}
			}

            public CustomBitRateSetting CustomBitrateSetting
            {
                get
                {
                    return m_customVideoBitrate;
                }
            }

            public bool UseExternalStorageForRecording
            {
                get
                {
                    return m_useExternalStorage;
                }
            }
        }
	}
}