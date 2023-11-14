package com.voxelbusters.screenrecorderkit.videorecorder.internal;

import android.os.Binder;

public class ScreenRecordingServiceBinder extends Binder {
    private ScreenRecordingService mService;

    public ScreenRecordingServiceBinder(ScreenRecordingService screenRecordingService) {
        mService = screenRecordingService;
    }

    public ScreenRecordingService getService() {
        return mService;
    }
}
