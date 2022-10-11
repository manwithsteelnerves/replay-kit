package com.voxelbusters.screenrecorderkit.videorecorder.interfaces;

import android.content.Intent;
public interface IScreenRecorderPermissionRequestCallback
{
    void onScreenRecordingPermissionGranted(Intent result);

    void onScreenRecordingPermissionDenied(String errorCode, String errorDescription);
}
