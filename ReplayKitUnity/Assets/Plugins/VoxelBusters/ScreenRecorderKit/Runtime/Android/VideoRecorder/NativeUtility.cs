#if UNITY_ANDROID
namespace VoxelBusters.ScreenRecorderKit.VideoRecorderCore.Android
{
    public class NativeUtility
    {
        public static int GetErrorCode(string nativeErrorCode)
        {

            switch (nativeErrorCode)
            {
                case NativeError.UNKNOWN:
                    return ScreenRecorderErrorCode.kUnknown;
                case NativeError.API_UNAVAILABLE:
                    return ScreenRecorderErrorCode.kApiUnavailable;
                case NativeError.RECORDING_IN_PROGRESS:
                    return ScreenRecorderErrorCode.kRecordingInProgress;
                case NativeError.PERMISSION_UNAVAILABLE:
                    return ScreenRecorderErrorCode.kPermissionUnavailable;
                case NativeError.RECORDING_UNAVAILABLE:
                    return ScreenRecorderErrorCode.kActiveRecordingUnavailable;
                case NativeError.FEATURE_UNAVAILABLE:
                    return ScreenRecorderErrorCode.kFeatureUnsupported;
                default:
                    return ScreenRecorderErrorCode.kUnknown;
            }
        }
    }
}
#endif
