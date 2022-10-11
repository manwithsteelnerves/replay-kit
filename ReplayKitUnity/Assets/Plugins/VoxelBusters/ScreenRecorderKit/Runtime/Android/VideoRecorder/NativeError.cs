#if UNITY_ANDROID
namespace VoxelBusters.ScreenRecorderKit.VideoRecorderCore.Android
{
    public class NativeError
    {
        public const string UNKNOWN                         = "UNKNOWN";
        public const string API_UNAVAILABLE                 = "API_UNAVAILABLE";
        public const string RECORDING_IN_PROGRESS           = "RECORDING_IN_PROGRESS";
        public const string PERMISSION_UNAVAILABLE          = "PERMISSION_UNAVAILABLE";
        public const string RECORDING_UNAVAILABLE           = "RECORDING_UNAVAILABLE";
        public const string FEATURE_UNAVAILABLE             = "FEATURE_UNAVAILABLE";
        public const string PREPARE_NOT_CALLED              = "PREPARE_NOT_CALLED";
    }
}
#endif
