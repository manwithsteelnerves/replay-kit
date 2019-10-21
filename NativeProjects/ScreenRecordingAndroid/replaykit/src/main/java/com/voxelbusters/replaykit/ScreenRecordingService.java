package com.voxelbusters.replaykit;

import android.app.Service;
import android.content.Intent;
import android.os.Binder;
import android.os.IBinder;

public class ScreenRecordingService extends Service
{

    private ScreenRecordingServiceBinder mBinder = new ScreenRecordingServiceBinder();

    public ScreenRecordingService()
    {

    }

    public class ScreenRecordingServiceBinder extends Binder
    {
        public ScreenRecordingService getScreenService()
        {
            return ScreenRecordingService.this;
        }
    }

    @Override
    public IBinder onBind(Intent intent)
    {
        return mBinder;
    }

    @Override
    public void onCreate()
    {
        super.onCreate();
    }

    @Override
    public int onStartCommand(Intent intent, int flags, int startId)
    {
        return START_NOT_STICKY;
    }

    @Override
    public void onDestroy()
    {
        super.onDestroy();
    }

}
