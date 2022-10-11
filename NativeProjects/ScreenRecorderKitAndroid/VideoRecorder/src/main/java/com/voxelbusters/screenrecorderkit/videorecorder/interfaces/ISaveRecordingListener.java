package com.voxelbusters.screenrecorderkit.videorecorder.interfaces;

public interface ISaveRecordingListener {
    void OnSaveSuccess(String path);
    void OnSaveFailed(String code, String description);
}
