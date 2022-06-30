package com.voxelbusters.replaykit.interfaces;

public interface IRecordingListener
{
    void onInitialiseSuccess();

    void onInitialiseFailed(String message);

    void onPrepareRecordingSuccess();
    void onPrepareRecordingFailed(String error);

    void onRecordingStarted();

    void onRecordingStopped();

    void onRecordingAvailable(String filePath);

    void onRecordingFailed(String error);

    void onPreviewSaveSuccess();

    void onPreviewSaveFailed(String error);
}
