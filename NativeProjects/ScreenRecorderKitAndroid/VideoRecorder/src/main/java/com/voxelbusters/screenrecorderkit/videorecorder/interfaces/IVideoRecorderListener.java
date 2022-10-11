package com.voxelbusters.screenrecorderkit.videorecorder.interfaces;

public interface IVideoRecorderListener
{
    void onStartRecordingSuccess();
    void onStartRecordingFailed(String errorCode, String errorDescription);

    void onPauseRecordingSuccess();
    void onPauseRecordingFailed(String errorCode, String errorDescription);

    void onResumeRecordingSuccess();
    void onResumeRecordingFailed(String errorCode, String errorDescription);

    void onStopRecordingSuccess();
    void onStopRecordingFailed(String errorCode, String errorDescription);

    void onDiscardRecordingSuccess();
    void onDiscardRecordingFailed(String errorCode, String errorDescription);

    void onRecordingAvailable(String filePath);
    void onRecordingFailed(String errorCode, String errorDescription);
}
