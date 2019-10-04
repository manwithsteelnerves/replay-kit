package com.voxelbusters.replaykit.interfaces;

import android.content.Intent;
public interface IScreenRecorderPermissionRequestCallback
{
    void onScreenRecordingPermissionGranted(Intent result);

    void onScreenRecordingPermissionDenied(String message);
}
