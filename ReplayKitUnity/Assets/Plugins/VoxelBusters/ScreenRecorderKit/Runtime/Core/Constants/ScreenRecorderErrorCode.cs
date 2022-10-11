using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VoxelBusters.CoreLibrary;

namespace VoxelBusters.ScreenRecorderKit
{
    [IncludeInDocs]
    public static class ScreenRecorderErrorCode
    {
        /// <summary> Error code indicating that an unknown or unexpected error occurred. </summary>
        public  const   int     kUnknown                = 0;

        /// <summary> Error code indicating that system failed to initialize. </summary>
        public  const   int     kInitializationFailed   = 1;

        /// <summary> Error code indicating that system failed to prepare recorder. </summary>
        public  const   int     kPrepareFailed          = 2;
        
        /// <summary> Error code indicating that system failed instantiate downloaded resources. </summary>
        public  const   int     kRecordFailed           = 3;
        
        /// <summary> Error code indicating that system failed instantiate downloaded resources. </summary>
        public  const   int     kPauseFailed            = 4;
        
        /// <summary> Error code indicating that system failed instantiate downloaded resources. </summary>
        public  const   int     kStopFailed             = 5;

        /// <summary> Error code indicating that user cancelled the requested operation. </summary>
        public  const   int     kUserCancelled          = 6;

        /// <summary> Error code indicating that user cancelled the requested operation. </summary>
        public  const   int     kOpenFailed        = 7;

        /// <summary> Error code indicating that system doesn't have required permissions. </summary>
        public  const   int     kSaveFailed             = 8;

        /// <summary> Error code indicating that system doesn't have required permissions. </summary>
        public  const   int     kDiscardFailed          = 9;

        /// <summary> Error code indicating that system doesn't have required permissions. </summary>
        public  const   int     kShareFailed            = 10;

        /// <summary> Error code indicating that system doesn't have required permissions. </summary>
        public  const   int     kNotSupported           = 11;

        //Added for Android & iOS
        public const int kApiUnavailable                = kNotSupported + 1;
        public const int kRecordingInProgress           = kApiUnavailable + 1;
        public const int kPermissionUnavailable         = kRecordingInProgress + 1;
        public const int kActiveRecordingUnavailable    = kPermissionUnavailable + 1;
        public const int kFeatureUnsupported            = kActiveRecordingUnavailable + 1;
        public const int kShareServiceUnavailable       = kFeatureUnsupported + 1;
    }
}