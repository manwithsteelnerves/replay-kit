package com.voxelbusters.screenrecorderkit.videorecorder.interfaces;

public interface IActionCompleteListener {
    void OnSuccess();
    void OnFailure(String code, String description);
}
