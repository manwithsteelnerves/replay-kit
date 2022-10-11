package com.voxelbusters.screenrecorderkit.videorecorder.interfaces;

public interface IRecorderStateChangeListener {
    void OnPrepare();
    void OnRecord();
    void OnPause();
    void OnStop();
    void OnInvalid();
}
