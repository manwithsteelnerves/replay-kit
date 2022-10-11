using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VoxelBusters.ScreenRecorderKit.VideoRecorderCore.Internal;

namespace VoxelBusters.ScreenRecorderKit.VideoRecorderCore.Android
{
    public class NativeVideoRecorderSettings
    {
        #region Properties

        public AndroidJavaObject NativeObject
        {
            get;
            set;
        }

        public bool EnableMicrophone
        {
            get
            {
                return NativeObject.Get<bool>(Native.Fields.EnableMicrophone);
            }

            set
            {
                NativeObject.Set(Native.Fields.EnableMicrophone, value);
            }
        }

        public float CustomBitrateFactor
        {
            get
            {
                return NativeObject.Get<float>(Native.Fields.CustomBitrateFactor);
            }

            set
            {
                NativeObject.Set(Native.Fields.CustomBitrateFactor, value);
            }
        }

        public bool PrioritiseAppAudioWhenUsingMicrophone
        {
            get
            {
                return NativeObject.Get<bool>(Native.Fields.PrioritiseAppAudioWhenUsingMicrophone);
            }

            set
            {
                NativeObject.Set(Native.Fields.PrioritiseAppAudioWhenUsingMicrophone, value);
            }
        }

        public int VideoQuality
        {
            get
            {
                return NativeObject.Get<int>(Native.Fields.VideoQuality);
            }

            set
            {
                NativeObject.Set(Native.Fields.VideoQuality, value);
            }
        }

        #endregion

        public NativeVideoRecorderSettings()
        {
            NativeObject = new AndroidJavaObject(Native.Class.Name);
        }

        private class Native
        {
            public class Class
            {
                public const string Name = "com.voxelbusters.screenrecorderkit.videorecorder.datatypes.VideoRecorderSettings";
            }

            public class Fields
            {
                public const string EnableMicrophone                        = "enableMicrophone";
                public const string CustomBitrateFactor                     = "customBitrateFactor";
                public const string PrioritiseAppAudioWhenUsingMicrophone   = "prioritiseAppAudio";
                public const string VideoQuality                            = "videoQuality";
            }
        }
    }
}
