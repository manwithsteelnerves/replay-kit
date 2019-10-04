package com.voxelbusters.replaykit;

import android.app.Activity;
import android.content.Context;
import android.content.Intent;
import android.hardware.display.DisplayManager;
import android.hardware.display.VirtualDisplay;
import android.media.MediaRecorder;
import android.media.MediaRecorder.AudioEncoder;
import android.media.MediaRecorder.AudioSource;
import android.media.MediaRecorder.OutputFormat;
import android.media.MediaRecorder.VideoEncoder;
import android.media.MediaRecorder.VideoSource;
import android.media.projection.MediaProjection;
import android.media.projection.MediaProjectionManager;
import android.util.Log;

import com.voxelbusters.replaykit.datatypes.RecorderProfile;
import com.voxelbusters.replaykit.interfaces.IRecordingListener;
import com.voxelbusters.replaykit.utils.Helper;

public class ScreenRecorderController implements MediaRecorder.OnErrorListener, MediaRecorder.OnInfoListener
{

    private MediaRecorder           mMediaRecorder;
    private MediaProjection         mMediaProjection;
    private MediaProjectionManager  mProjectionManager;
    private boolean                 mIsRecording;
    private MediaProjectionCallback mMediaProjectionCallback;
    private VirtualDisplay          mVirtualDisplay;
    private boolean                 mIsMicEnabled;
    private int                     mPreferredQuality;
    private float                   mBitRateFactor;

    // For getting supported profile details
    private RecorderProfile mRecorderProfile;

    private IRecordingListener mListener;

    private String mRecordingPath;

    private boolean mRequestPermission;
    private boolean mUseExternalStorage;

    private Intent mPermissionIntentResultData;

    public ScreenRecorderController(IRecordingListener listener)
    {
        mListener = listener;
    }

    public boolean isRecording()
    {
        return mIsRecording;
    }

    //startRecording -> startRecordingInternal(do all permissions request) -> startSession(starts media projection intent (dialog for capture permission)) -> startMediaRecorder
    public void startRecording(boolean isMicEnabled, int quality, float bitRateFactor, boolean useExternalStorage, Intent permissionResultData)
    {
        mIsMicEnabled = isMicEnabled;
        mPreferredQuality = quality;
        mBitRateFactor = bitRateFactor;
        mUseExternalStorage = useExternalStorage;
        mPermissionIntentResultData = permissionResultData;

        startRecordingInternal();
    }

    private void startRecordingInternal()
    {
        mRecordingPath = null;
        mIsRecording = true;

        mRecorderProfile = RecorderProfile.getRecorderProfile(mPreferredQuality, mBitRateFactor);
        mMediaRecorder = new MediaRecorder();

        startSession();
    }

    public void stopRecording()
    {
        stopRecordingInternal();

        if (mListener != null)
        {
            mListener.onRecordingStopped(mRecordingPath);
        }

        cleanup();
    }

    private void stopRecordingInternal()
    {
        if (mMediaRecorder != null)
        {
            try
            {
                if (mIsRecording)
                {
                    mMediaRecorder.stop();
                    mIsRecording = false;
                }
            }
            catch (Exception exception)
            {
                exception.printStackTrace();
            }
        }
    }

    private void cleanup()
    {
        if (mMediaRecorder != null)
        {
            stopRecordingInternal();

            mMediaRecorder.reset();

            if (mVirtualDisplay != null)
            {
                mVirtualDisplay.release();
            }

            if (mMediaProjection != null)
            {
                mMediaProjection.unregisterCallback(mMediaProjectionCallback);
                mMediaProjection.stop();
                mMediaProjection = null;
            }

            mIsRecording = false;

            if (mRecordingPath != null)
            {
                Helper.scanMedia(mRecordingPath);
            }
        }
    }

    private void startSession()
    {
        mMediaProjectionCallback = new ScreenRecorderController.MediaProjectionCallback();
        mProjectionManager = (MediaProjectionManager) Helper.getCurrentContext().getSystemService(Context.MEDIA_PROJECTION_SERVICE);
        mMediaProjection = mProjectionManager.getMediaProjection(Activity.RESULT_OK, (Intent) (mPermissionIntentResultData));
        mMediaProjection.registerCallback(mMediaProjectionCallback, null);

        startMediaRecorder();
    }

    private void startMediaRecorder()
    {
        try
        {
            mMediaRecorder.reset();
            mMediaRecorder.setOnInfoListener(this);
            mMediaRecorder.setOnErrorListener(this);

            mRecordingPath = Helper.getRecordingsFolder(mUseExternalStorage) + "/" + System.currentTimeMillis() + ".mp4";

            // This creates required directories
            Helper.makePathValid(mRecordingPath);

            mMediaRecorder.setOutputFile(mRecordingPath);
            if (mIsMicEnabled)
            {
                mMediaRecorder.setAudioSource(AudioSource.MIC);
            }

            mMediaRecorder.setVideoSource(VideoSource.SURFACE);
            mMediaRecorder.setOutputFormat(OutputFormat.MPEG_4);
            mMediaRecorder.setVideoSize(mRecorderProfile.width, mRecorderProfile.height);
            mMediaRecorder.setVideoEncoder(VideoEncoder.H264);

            if (mIsMicEnabled)
            {
                mMediaRecorder.setAudioEncoder(AudioEncoder.AAC);
            }
            mMediaRecorder.setVideoEncodingBitRate(mRecorderProfile.videoBitRate);
            mMediaRecorder.setVideoFrameRate(mRecorderProfile.videoFrameRate);

            mMediaRecorder.prepare();

            Log.d("ScreenRecorderFragment", "RecorderProfile : " + mRecorderProfile);
        }
        catch (Exception e)
        {
            Log.e("ScreenRecorderFragment", "Exception : " + e);

            e.printStackTrace();

            if (mListener != null)
            {
                mListener.onRecordingFailed(e.getMessage());
            }

            cleanup();
            return;
        }

        mVirtualDisplay = mMediaProjection.createVirtualDisplay("Screen Recording", mRecorderProfile.width, mRecorderProfile.height, Helper.getDensityDpi(),
                DisplayManager.VIRTUAL_DISPLAY_FLAG_AUTO_MIRROR, mMediaRecorder.getSurface(), null, null);

        mMediaRecorder.start();
        mIsRecording = true;

        if (mListener != null)
        {
            mListener.onRecordingStarted();
        }
    }

    @Override
    public void onError(MediaRecorder mr, int what, int extra)
    {
        Log.e("ScreenRecorderFragment", "onError - what : " + what + " extra : " + extra);
        if (mListener != null)
        {
            mListener.onRecordingFailed("Failure while recording");//this.getActivity().getString(R.string.failure_when_recording)
        }

        cleanup();
    }

    @Override
    public void onInfo(MediaRecorder mr, int what, int extra)
    {
        Log.e("ScreenRecorderFragment", "onInfo - what : " + what + " extra : " + extra);

        if (what == MediaRecorder.MEDIA_RECORDER_INFO_MAX_DURATION_REACHED)
        {
            cleanup();
        }

    }

    // Inner Class for capturing MediaProjection Callback
    private class MediaProjectionCallback extends MediaProjection.Callback
    {
        @Override
        public void onStop()
        {
            cleanup();
        }
    }
}