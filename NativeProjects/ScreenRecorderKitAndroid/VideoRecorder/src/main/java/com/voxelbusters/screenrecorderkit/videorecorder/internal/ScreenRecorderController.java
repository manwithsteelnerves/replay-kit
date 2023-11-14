package com.voxelbusters.screenrecorderkit.videorecorder.internal;

import android.app.Activity;
import android.app.Application;
import android.content.ComponentName;
import android.content.Context;
import android.content.Intent;
import android.content.ServiceConnection;
import android.os.Build.VERSION;
import android.os.Build.VERSION_CODES;
import android.os.IBinder;
import android.os.RemoteException;
import android.util.Log;

import com.voxelbusters.screenrecorderkit.videorecorder.datatypes.Error;
import com.voxelbusters.screenrecorderkit.videorecorder.datatypes.VideoRecorderSettings;
import com.voxelbusters.screenrecorderkit.videorecorder.interfaces.IVideoRecorderListener;
import com.voxelbusters.screenrecorderkit.videorecorder.interfaces.IServiceTaskStatusListener;
import com.voxelbusters.screenrecorderkit.videorecorder.utils.Helper;

public class ScreenRecorderController implements IServiceTaskStatusListener
{
    private final String                 TAG = "RecorderController";
    private       IVideoRecorderListener     mListener;
    private       ScreenRecordingService mService;
    private       Context                mContext;

    private       VideoRecorderSettings mSettings;
    private Intent  mCapturePermissionResult;
    private String  mRecordingPath;

    private ServiceConnection connection = new ServiceConnection()
    {
        @Override
        public void onServiceConnected(ComponentName className, IBinder serviceBinder)
        {
            if (VERSION.SDK_INT >= VERSION_CODES.P) {
                Log.d(TAG, "On recording service connected!" + Application.getProcessName()  + " " + className + " Binder : " + serviceBinder.getClass() + " Context : " + mContext.getClass());
            }

            try {
                String descriptor = serviceBinder.getInterfaceDescriptor();
                Log.e(TAG, "Interface descriptor : " + descriptor);
            } catch (RemoteException e) {
                e.printStackTrace();
            }

            ScreenRecordingServiceBinder binder = (ScreenRecordingServiceBinder) serviceBinder;
            mService = binder.getService();

            // Create a recording path
            String filePath = Helper.getRecordingsFolder(mContext, false) + "/" + System.currentTimeMillis() + ".mp4";
            mService.setListeners(mListener, ScreenRecorderController.this);
            mService.startRecording(Activity.RESULT_OK, mSettings, mCapturePermissionResult, filePath); //Wrap passing in a builder.
        }

        @Override
        public void onServiceDisconnected(ComponentName arg0)
        {
            // This method will be called only when service crashes or killed
            Log.d(TAG, "On recording service disconnected!");
            mService = null;
        }
    };

    public ScreenRecorderController(Context context, VideoRecorderSettings settings, IVideoRecorderListener listener)
    {
        mContext = context;
        mSettings = settings;
        mListener = listener;
    }

    //startRecording -> startRecordingInternal(do all permissions request) -> startSession(starts media projection intent (dialog for capture permission)) -> startMediaRecorder
    public void startRecording(Intent permissionResultData)
    {
        if (VERSION.SDK_INT >= VERSION_CODES.Q)
        {
            Intent serviceIntent = new Intent(mContext, ScreenRecordingService.class);
            mContext.startForegroundService(serviceIntent);
        }

        // Create intent here with required data
        mCapturePermissionResult = permissionResultData;

        // Start connecting to service
        bindService();
    }

    public void pauseRecording()
    {
        if(mService != null)
        {
            mService.pauseRecording();
        }
        else
        {
            if(mListener != null)
            {
                mListener.onRecordingFailed(Error.UNKNOWN, "Recording service unavailable");
            }
        }
    }

    public void resumeRecording()
    {
        if(mService != null)
        {
            mService.resumeRecording();
        }
        else
        {
            if(mListener != null)
            {
                mListener.onRecordingFailed(Error.UNKNOWN, "Recording service unavailable");
            }
        }
    }

    public void stopRecording()
    {
        if (mService != null)
        {
            mService.stopRecording();
        }
        else
        {
            String message = "Screen recording service is null. This means you don't have any active recording yet!";
            Log.d(TAG, message);
            if(mListener != null)
            {
                mListener.onRecordingFailed(Error.UNKNOWN, message);
            }
        }
    }

    public void discardRecording()
    {
        if (mService != null)
        {
            mService.discardRecording();
        }
        else
        {
            String message = "Screen recording service is null. This means you don't have any active recording yet!";
            Log.d(TAG, message);
            if(mListener != null)
            {
                mListener.onRecordingFailed(Error.UNKNOWN, message);
            }
        }
    }

    public void flush()
    {
        if(mService != null) {
            mService.flush();
        }
    }

    @Override
    public void onServiceTaskStarted()
    {
        Log.d(TAG, "Service Task Started!");
    }

    @Override
    public void onServiceTaskEnded()
    {
        Log.d(TAG, "Service Task ended!");

        //Once we have written everything to file, we get this event. Then we can unbind to close it.
        if (mService != null)
        {
            Log.d(TAG, "Recording service ended");
            unbindService();
        }
    }

    private void bindService()
    {
        Log.d(TAG, "Binding recording service...");
        Intent intent = new Intent(mContext, ScreenRecordingService.class);
        mContext.bindService(intent, connection, Context.BIND_AUTO_CREATE);
    }

    private void unbindService()
    {
        Log.d(TAG, "Unbinding recording service...");
        mContext.unbindService(connection);
        mService = null;
    }
}