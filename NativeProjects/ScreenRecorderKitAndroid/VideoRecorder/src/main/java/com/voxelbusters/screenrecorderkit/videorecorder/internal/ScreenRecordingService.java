package com.voxelbusters.screenrecorderkit.videorecorder.internal;

import android.app.Notification;
import android.app.NotificationChannel;
import android.app.NotificationManager;
import android.app.Service;
import android.content.Context;
import android.content.Intent;
import android.content.pm.ServiceInfo;
import android.hardware.display.DisplayManager;
import android.hardware.display.VirtualDisplay;
import android.media.MediaRecorder;
import android.media.MediaRecorder.AudioEncoder;
import android.media.MediaRecorder.AudioSource;
import android.media.MediaRecorder.OnErrorListener;
import android.media.MediaRecorder.OnInfoListener;
import android.media.MediaRecorder.OutputFormat;
import android.media.MediaRecorder.VideoEncoder;
import android.media.MediaRecorder.VideoSource;
import android.media.projection.MediaProjection;
import android.media.projection.MediaProjectionManager;
import android.os.Build.VERSION;
import android.os.Build.VERSION_CODES;
import android.os.Environment;
import android.os.Handler;
import android.os.IBinder;
import android.os.Looper;
import android.util.Log;

import com.voxelbusters.screenrecorderkit.videorecorder.datatypes.Error;
import com.voxelbusters.screenrecorderkit.videorecorder.datatypes.RecorderProfile;
import com.voxelbusters.screenrecorderkit.videorecorder.datatypes.VideoRecorderSettings;
import com.voxelbusters.screenrecorderkit.videorecorder.interfaces.IServiceTaskStatusListener;
import com.voxelbusters.screenrecorderkit.videorecorder.interfaces.IVideoRecorderListener;
import com.voxelbusters.screenrecorderkit.videorecorder.utils.Helper;

import androidx.annotation.RequiresApi;

import java.io.File;
import java.io.IOException;
import java.util.logging.Logger;

public class ScreenRecordingService extends Service
{
    private final String         TAG                       = "ScreenRecordingService";
    private final String         NOTIFICATION_CHANNEL_ID   = "Screen Recording Service Channel Id";
    private final String         NOTIFICATION_CHANNEL_NAME = "Screen Recording Service Channel";
    private final int            FOREGROUND_SERVICE_ID     = 1;
    private       VirtualDisplay mVirtualDisplay;

    private MediaRecorder   mMediaRecorder;
    private MediaProjection mMediaProjection;
    private String          mRecordingPath;

    private IVideoRecorderListener mRecordingListener;
    private IServiceTaskStatusListener mServiceTaskStatusListener;

    private String mRecordingNotificationMessage;

    private MediaProjectionCallback mMediaProjectionCallback;

    private ScreenRecordingServiceBinder mBinder;
    boolean recordingStarted = false;

    @Override
    public void onCreate()
    {
        super.onCreate();
        
        mBinder = new ScreenRecordingServiceBinder(this);

        if (VERSION.SDK_INT >= VERSION_CODES.Q)
        {
            Notification notification = createNotification();
            startForeground(FOREGROUND_SERVICE_ID, notification, ServiceInfo.FOREGROUND_SERVICE_TYPE_MEDIA_PROJECTION);
        }
    }

    @Override
    public IBinder onBind(Intent intent)
    {
        Log.d("ScreenRecordingService", "Binding service now...");
        return mBinder;
    }

    @Override
    public void onDestroy()
    {
        super.onDestroy();
        Log.d(TAG, "Destroying service");
    }

    public void setListeners(IVideoRecorderListener recordingListener, IServiceTaskStatusListener serviceTaskStatusListener)
    {
        mRecordingListener = recordingListener;
        mServiceTaskStatusListener = serviceTaskStatusListener;
    }

    public void startRecording(final int resultCode, VideoRecorderSettings settings, final Intent captureIntent, final String filePath)
    {
        final Context context = this;
        recordingStarted = false;
        Runnable runnable = new Runnable()
        {
            @Override
            public void run() {
                try
                {
                    RecorderProfile recorderProfile = RecorderProfile.getRecorderProfile(context, VideoQualityType.values()[settings.videoQuality], settings.customBitrateFactor);
                    setupMediaProjection(resultCode, captureIntent);
                    setupMediaRecorder(recorderProfile, filePath, settings.enableMicrophone, settings.prioritiseAppAudio);
                    setupVirtualDisplay(recorderProfile.width, recorderProfile.height, Helper.getDensityDpi(context));

                    startRecording();

                    if (mServiceTaskStatusListener != null) {
                        mServiceTaskStatusListener.onServiceTaskStarted();
                    }
                }
                catch (Exception e)
                {
                    Log.e(TAG, "Exception : " + e);
                    if(mRecordingListener != null) {
                        mRecordingListener.onStartRecordingFailed(Error.UNKNOWN, e.getMessage());
                    }
                }
            }
        };
        new Thread(runnable).start();
    }

    private void setupMediaProjection(int resultCode, Intent data)
    {
        mMediaProjectionCallback = new ScreenRecordingService.MediaProjectionCallback();
        MediaProjectionManager projectionManager = (MediaProjectionManager) this.getSystemService(Context.MEDIA_PROJECTION_SERVICE);
        mMediaProjection = projectionManager.getMediaProjection(resultCode, data);
        mMediaProjection.registerCallback(mMediaProjectionCallback, new Handler(Looper.getMainLooper()));
    }

    private void setupMediaRecorder(RecorderProfile profile, String filePath, boolean isMicEnabled, boolean prioritiseAppAudio) throws IOException {
        Log.d(TAG, "Setup media recorder");
        mMediaRecorder = new MediaRecorder();

        mMediaRecorder.setOnInfoListener(new OnInfoListener()
        {
            @Override
            public void onInfo(MediaRecorder mr, int what, int extra)
            {
                Log.e("ScreenRecorderFragment", "onInfo - what : " + what + " extra : " + extra);

                if (what == MediaRecorder.MEDIA_RECORDER_INFO_MAX_DURATION_REACHED)
                {
                    stopRecording();
                }
            }
        });

        mMediaRecorder.setOnErrorListener(new OnErrorListener()
        {
            @Override
            public void onError(MediaRecorder mr, int what, int extra)
            {

                Log.e("ScreenRecorderFragment", "onError - what : " + what + " extra : " + extra);
                onRecordingFailed(Error.UNKNOWN, "Error while recording!");
            }
        });

        // This creates required directories
        Helper.makePathValid(filePath);
        mRecordingPath = filePath;

        mMediaRecorder.setOutputFile(filePath);
        if (isMicEnabled)
        {
            mMediaRecorder.setAudioSource(prioritiseAppAudio ? AudioSource.CAMCORDER : AudioSource.VOICE_RECOGNITION); //CAMCORDER Good if you want to capture with out mic as priority
        }

        mMediaRecorder.setVideoSource(VideoSource.SURFACE);
        mMediaRecorder.setOutputFormat(OutputFormat.MPEG_4);
        try
        {
            mMediaRecorder.setVideoFrameRate(30);
        }
        catch (Exception e)
        {
            e.printStackTrace();
            System.out.println("Exception while setting framerate : " + e);
        }

        mMediaRecorder.setVideoSize(profile.width, profile.height);
        mMediaRecorder.setVideoEncoder(VideoEncoder.H264);

        if (isMicEnabled)
        {
            mMediaRecorder.setAudioChannels(2);
            mMediaRecorder.setAudioEncodingBitRate(128000);
            mMediaRecorder.setAudioSamplingRate(96000);
            mMediaRecorder.setAudioEncoder(AudioEncoder.AAC);
        }

        mMediaRecorder.setVideoEncodingBitRate(profile.videoBitRate);
        mMediaRecorder.setVideoFrameRate(profile.videoFrameRate);

        mMediaRecorder.prepare();
    }

    private void setupVirtualDisplay(int width, int height, int dpi)
    {
        Log.d(TAG, "Setup virtual display");
        mVirtualDisplay = mMediaProjection.createVirtualDisplay("Screen Recording", width, height, dpi,
                DisplayManager.VIRTUAL_DISPLAY_FLAG_AUTO_MIRROR | DisplayManager.VIRTUAL_DISPLAY_FLAG_PRESENTATION, mMediaRecorder.getSurface(), null, null);

        /*DisplayManager dm = (DisplayManager) this.getSystemService(DISPLAY_SERVICE);
        mVirtualDisplay = dm.createVirtualDisplay("TEST_DISPLAY", width, height, dpi, mMediaRecorder.getSurface(), DisplayManager.VIRTUAL_DISPLAY_FLAG_OWN_CONTENT_ONLY | DisplayManager.VIRTUAL_DISPLAY_FLAG_PRESENTATION, null, null);*/
    }

    private void startRecording()
    {
        Log.d(TAG, "Start recording");
        mMediaRecorder.start();
        recordingStarted = true;

        if (mRecordingListener != null)
        {
            mRecordingListener.onStartRecordingSuccess();
        }
    }

    public void pauseRecording()
    {
        if (VERSION.SDK_INT >= VERSION_CODES.N) {
            mMediaRecorder.pause();
            if(mRecordingListener != null) {
                mRecordingListener.onPauseRecordingSuccess();
            }
        } else {
            if(mRecordingListener != null) {
                mRecordingListener.onPauseRecordingFailed(Error.FEATURE_UNAVAILABLE, "Pause recording not allowed");
            }
        }
    }

    public void resumeRecording()
    {
        if (VERSION.SDK_INT >= VERSION_CODES.N) {
            mMediaRecorder.resume();
            if(mRecordingListener != null) {
                mRecordingListener.onResumeRecordingSuccess();
            }
        } else {
            if(mRecordingListener != null) {
                mRecordingListener.onResumeRecordingFailed(Error.FEATURE_UNAVAILABLE, "Resume recording not allowed");
            }
        }
    }

    public void stopRecording()
    {
        Log.d(TAG, "Stop recording");
        Runnable runnable = new Runnable()
        {
            @Override
            public void run()
            {
                stopRecordingInternal();

                if (mRecordingListener != null)
                {
                    mRecordingListener.onStopRecordingSuccess();
                    mRecordingListener.onRecordingAvailable(mRecordingPath);
                }

                cleanup();
            }
        };

        new Thread(runnable).start();
    }

    public void discardRecording()
    {
        stopRecordingInternal();
        if(mRecordingListener != null) {
            flush();
            mRecordingListener.onDiscardRecordingSuccess();
        }
    }

    public  void flush()
    {
        if (mRecordingPath == null)
        {
            return;
        }

        //discard recorded capture. Delete the file.
        File file = new File(mRecordingPath);

        if (mRecordingPath.contains(Environment.getExternalStorageDirectory().getAbsolutePath()))
        {
            Helper.deleteFileFromMediaStore(this, file);
        }
        else
        {
            if (file.exists())
            {
                file.delete();
            }
        }
    }

    private void stopRecordingInternal()
    {
        if (mMediaRecorder != null)
        {
            try
            {
                mMediaRecorder.stop();
            }
            catch (Exception exception)
            {
                exception.printStackTrace();
            }
        }
    }


    private void onRecordingFailed(String errorCode, String errorDescription)
    {
        //Stop recording
        if(recordingStarted)
            stopRecordingInternal();

        //Report
        if (mRecordingListener != null)
        {
            mRecordingListener.onRecordingFailed(errorCode, errorDescription);
        }

        cleanup();
    }

    private void cleanup()
    {
        Log.d(TAG, "Screen recording cleanup");

        if (mMediaRecorder != null)
        {
            mMediaRecorder.reset();
            mMediaRecorder.release();
            mMediaRecorder = null;

            if (mVirtualDisplay != null)
            {
                mVirtualDisplay.release();
                mVirtualDisplay = null;
            }

            if (mMediaProjection != null)
            {
                mMediaProjection.unregisterCallback(mMediaProjectionCallback);
                mMediaProjection.stop();
                mMediaProjection = null;
            }

        }

        if (mServiceTaskStatusListener != null)
        {
            mServiceTaskStatusListener.onServiceTaskEnded();
        }

        stopForeground(true);
        stopSelf();
    }

    // Inner Class for capturing MediaProjection Callback
    private class MediaProjectionCallback extends MediaProjection.Callback
    {
        @Override
        public void onStop()
        {
            Log.d(TAG, "Media recorder stopped");
            cleanup();
        }
    }

    @RequiresApi(api = VERSION_CODES.O)
    private Notification createNotification()
    {
        NotificationChannel channel = new NotificationChannel(NOTIFICATION_CHANNEL_ID, NOTIFICATION_CHANNEL_NAME, NotificationManager.IMPORTANCE_MIN);
        channel.setLockscreenVisibility(Notification.VISIBILITY_PRIVATE);
        NotificationManager manager = (NotificationManager) getSystemService(Context.NOTIFICATION_SERVICE);
        if (manager != null)
        {
            manager.createNotificationChannel(channel);
            int iconId = this.getResources().getIdentifier("replaykit_service_icon", "raw", this.getPackageName());
            Log.d("Icon id : ", "" + iconId);

            Notification notification = new Notification.
                    Builder(this, NOTIFICATION_CHANNEL_ID)
                    //.setOngoing(true)
                    .setCategory(Notification.CATEGORY_SERVICE)
                    .setSmallIcon(iconId)
                    .setContentTitle(mRecordingNotificationMessage)
                    .build();

            return notification;
        }

        return null;
    }
}