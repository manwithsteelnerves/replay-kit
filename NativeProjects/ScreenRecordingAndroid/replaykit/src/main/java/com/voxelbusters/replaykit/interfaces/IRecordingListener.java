package com.voxelbusters.replaykit.interfaces;

public interface IRecordingListener
{
    void onRecordingStarted();
    void onRecordingStopped(String filePath);
    void onRecordingFailed(String error);
}
