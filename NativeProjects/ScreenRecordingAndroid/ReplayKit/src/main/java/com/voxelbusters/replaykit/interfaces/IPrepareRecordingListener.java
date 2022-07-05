package com.voxelbusters.replaykit.interfaces;

public interface IPrepareRecordingListener
{
    void onPrepareSuccess();
    void onPrepareFailed(String error);
}
