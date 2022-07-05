package com.voxelbusters.replaykit.internal;

import android.app.Activity;
import android.content.ComponentName;
import android.content.Context;
import android.content.Intent;
import android.content.ServiceConnection;
import android.os.Build.VERSION;
import android.os.Build.VERSION_CODES;
import android.os.IBinder;
import android.util.Log;

import com.voxelbusters.replaykit.interfaces.IRecordingListener;
import com.voxelbusters.replaykit.interfaces.IServiceTaskStatusListener;
import com.voxelbusters.replaykit.internal.ScreenRecordingService.ScreenRecordingServiceBinder;
import com.voxelbusters.replaykit.utils.Helper;

public class ScreenRecorderController implements IServiceTaskStatusListener
{
    private final String                 TAG = "RecorderController";
    private       IRecordingListener     mListener;
    private       ScreenRecordingService mService;
    private       Context                mContext;

    private boolean mIsMicEnabled;
    private int     mPreferredQuality;
    private float   mBitRateFactor;
    private Intent  mCapturePermissionResult;
    private boolean mPrioritiseAppAudioWhenUsingMicrophone;
    private String  mRecordingPath;
    private String  mRecordingServiceMessage;

    private ServiceConnection connection = new ServiceConnection()
    {
        @Override
        public void onServiceConnected(ComponentName className, IBinder service)
        {
            Log.d(TAG, "On recording service connected!");
            ScreenRecordingServiceBinder binder = (ScreenRecordingServiceBinder) service;
            mService = binder.getService();

            // Create a recording path
            String filePath = Helper.getRecordingsFolder(mContext, false) + "/" + System.currentTimeMillis() + ".mp4";
            mService.setListeners(mListener, ScreenRecorderController.this);
            mService.startRecording(Activity.RESULT_OK, mCapturePermissionResult, filePath, mIsMicEnabled, mPreferredQuality, mBitRateFactor, mPrioritiseAppAudioWhenUsingMicrophone, mRecordingServiceMessage); //Wrap passing in a builder.
        }

        @Override
        public void onServiceDisconnected(ComponentName arg0)
        {
            // This method will be called only when service crashes or killed
            Log.d(TAG, "On recording service disconnected!");
            mService = null;
        }
    };

    public ScreenRecorderController(Context context, IRecordingListener listener)
    {
        mContext = context;
        mListener = listener;
    }

    public boolean isRecording()
    {
        return mService != null;
    }

    //startRecording -> startRecordingInternal(do all permissions request) -> startSession(starts media projection intent (dialog for capture permission)) -> startMediaRecorder
    public void startRecording(boolean isMicEnabled, int quality, float bitRateFactor, Intent permissionResultData, boolean prioritiseAppAudioWhenUsingMicrophone, String recordingServiceMessage)
    {
        if (VERSION.SDK_INT >= VERSION_CODES.Q)
        {
            Intent serviceIntent = new Intent(mContext, ScreenRecordingService.class);
            mContext.startForegroundService(serviceIntent);
        }

        // Create intent here with required data
        mIsMicEnabled = isMicEnabled;
        mPreferredQuality = quality;
        mBitRateFactor = bitRateFactor;
        mCapturePermissionResult = permissionResultData;
        mPrioritiseAppAudioWhenUsingMicrophone = prioritiseAppAudioWhenUsingMicrophone;
        mRecordingServiceMessage = recordingServiceMessage;

        // Start connecting to service
        bindService();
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
            if (mListener != null)
            {
                mListener.onRecordingFailed(message);
            }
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
            mRecordingPath = mService.getRecordedPath();
            Log.d(TAG, "Recording is available at path : " + mRecordingPath);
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