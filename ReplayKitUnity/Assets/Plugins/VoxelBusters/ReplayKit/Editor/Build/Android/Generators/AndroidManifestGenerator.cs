#if UNITY_ANDROID
using UnityEngine;
using System.Collections;
using System;
using System.Xml;
using VoxelBusters.CoreLibrary;
using VoxelBusters.CoreLibrary.Editor.NativePlugins.Build.Android;

namespace VoxelBusters.ReplayKit
{
	public class AndroidManifestGenerator
	{
        #region Create methods

        public static void GenerateManifest(ReplayKitSettings settings, bool addQueries = false, string savePath = null)
        {
        }

        #endregion

        /*
        #region Application Methods

        protected override void WriteApplicationProperties(XmlWriter xmlWriter)
		{
			WriteProviderInfo(xmlWriter);
            WriteServices(xmlWriter);
		}

		private void WriteProviderInfo(XmlWriter xmlWriter)
		{
			// Provider
			xmlWriter.WriteComment("Custom File Provider. Sharing from internal folders");
			xmlWriter.WriteStartElement("provider");
			{
                WriteAttributeString(xmlWriter, "android", "name", null, "com.voxelbusters.replaykit.extensions.FileProviderExtended");
				WriteAttributeString(xmlWriter, "android", "authorities", null, string.Format("{0}.replaykit.fileprovider", PlayerSettings.GetBundleIdentifier()));

				WriteAttributeString(xmlWriter, "android", "exported", null, "false");
				WriteAttributeString(xmlWriter, "android", "grantUriPermissions", null, "true");

				xmlWriter.WriteStartElement("meta-data");
				{
					WriteAttributeString(xmlWriter, "android", "name", null, "android.support.FILE_PROVIDER_PATHS");
                    WriteAttributeString(xmlWriter, "android", "resource", null, "@xml/replay_kit_file_paths");
				}
				xmlWriter.WriteEndElement();
			}
			xmlWriter.WriteEndElement();
		}

		#endregion

		#region Permission Methods

		protected override void WritePermissions(XmlWriter xmlWriter)
		{
            if (ReplayKitSettings.Instance.UsesMicrophone)
            {
                //Record Audio Permission
                WriteUsesPermission(_xmlWriter: xmlWriter,
                                _name: "android.permission.RECORD_AUDIO",
                                _comment: "Required for recording audio");
            }

            if (ReplayKitSettings.Instance.Android.UsesSavePreview)
            {
                WriteUsesPermission(_xmlWriter: xmlWriter,
                                    _name: "android.permission.READ_EXTERNAL_STORAGE",
									_toolsOption : "android:maxSdkVersion",
                                    _comment: "For reading files from external storage");

                WriteUsesPermission(_xmlWriter: xmlWriter,
                                    _name: "android.permission.WRITE_EXTERNAL_STORAGE",
									_toolsOption : "android:maxSdkVersion",
                                    _comment: "For storing files in external storage");
            }

            WriteUsesPermission(_xmlWriter: xmlWriter,
                                _name:      "android.permission.FOREGROUND_SERVICE",
                                _comment:   "Required starting from TargetAPI 29");
			

            //Camera Permission
            //WriteUsesPermission(_xmlWriter: _xmlWriter,
                                _name: "android.permission.CAMERA",
                                _comment: "Required for internet access");
        }

        #endregion

        #region Services

        protected void WriteServices(XmlWriter xmlWriter)
        {
            WriteService(xmlWriter,
                       "com.voxelbusters.replaykit.internal.ScreenRecordingService",
                       _enabled: true,
                       _foregroundServiceType: "mediaProjection") ;
        }

        #endregion
        */
    }
}
#endif