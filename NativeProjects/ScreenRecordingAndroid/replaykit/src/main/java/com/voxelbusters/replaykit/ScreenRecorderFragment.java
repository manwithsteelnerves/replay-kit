package com.voxelbusters.replaykit;

import android.Manifest;
import android.annotation.SuppressLint;
import android.app.Activity;
import android.app.Fragment;
import android.app.FragmentTransaction;
import android.content.Context;
import android.content.Intent;
import android.content.pm.PackageManager;
import android.hardware.display.DisplayManager;
import android.hardware.display.VirtualDisplay;
import android.media.MediaCodec;
import android.media.MediaRecorder;
import android.media.MediaRecorder.AudioEncoder;
import android.media.MediaRecorder.AudioSource;
import android.media.MediaRecorder.OutputFormat;
import android.media.MediaRecorder.VideoEncoder;
import android.media.MediaRecorder.VideoSource;
import android.media.projection.MediaProjection;
import android.media.projection.MediaProjectionManager;
import android.net.Uri;
import android.os.Build;
import android.os.Build.VERSION;
import android.os.Build.VERSION_CODES;
import android.provider.Settings;
import android.support.annotation.NonNull;
import android.support.design.widget.Snackbar;
import android.util.Log;
import android.view.Surface;
import android.view.View;
import android.widget.Toast;

import com.voxelbusters.replaykit.datatypes.RecorderProfile;
import com.voxelbusters.replaykit.interfaces.IRecordingListener;
import com.voxelbusters.replaykit.utils.Helper;
import com.voxelbusters.replaykitplugin.R;

import java.util.ArrayList;
import java.util.Arrays;

import static android.app.Activity.RESULT_OK;

public class ScreenRecorderFragment extends Fragment implements MediaRecorder.OnErrorListener, MediaRecorder.OnInfoListener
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

    private static final int REQUEST_RECORD_PERMISSION_CODE                = 1111;
    private static final int REQUEST_STORAGE_AUDIO_CAMERA_PERMISSIONS_CODE = 1112;

    private String mRecordingPath;

    private boolean mStartRecording;
    private boolean mUseExternalStorage;

    @Override
    public void onAttach(Activity activity) //For backward compatibility
    {
        super.onAttach(activity);
        onContextAttached(activity);
    }

    private void onContextAttached(Context context)
    {
        if (mStartRecording)
        {
            startRecordingInternal();
        }
    }

    public void setListener(IRecordingListener listener)
    {
        mListener = listener;
    }

    //startRecording -> startRecordingInternal(do all permissions request) -> startSession(starts media projection intent (dialog for capture permission)) -> startMediaRecorder
    public void startRecording(boolean isMicEnabled, int quality, float bitRateFactor, boolean useExternalStorage)
    {
        mStartRecording = true;
        mIsMicEnabled = isMicEnabled;
        mPreferredQuality = quality;
        mBitRateFactor = bitRateFactor;
        mUseExternalStorage = useExternalStorage;

        if (getActivity() != null) // Else, Wait until the fragment is attached
        {
            startRecordingInternal();
        }
    }

    public boolean isRecording()
    {
        return mIsRecording;
    }

    public void stopRecording()
    {
        finish();

        if (mListener != null)
        {
            mListener.onRecordingStopped(mRecordingPath);
        }
    }

    private void cleanup()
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

            mMediaRecorder.reset();
            mMediaRecorder.release();

            mMediaRecorder = null;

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

    private void startRecordingInternal()
    {
        ArrayList<String> permissionsList = new ArrayList();

        if (mIsMicEnabled)
        {
            permissionsList.add(Manifest.permission.RECORD_AUDIO);
        }

        if (mUseExternalStorage)
        {
            permissionsList.add(Manifest.permission.READ_EXTERNAL_STORAGE);
            permissionsList.add(Manifest.permission.WRITE_EXTERNAL_STORAGE);
        }

        mRecordingPath = null;
        mIsRecording = false;

        String[] permissions = permissionsList.toArray(new String[0]);

        if (!Helper.hasPermissions(permissions))
        {
            if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.M)
            {
                getActivity().requestPermissions(permissions, REQUEST_STORAGE_AUDIO_CAMERA_PERMISSIONS_CODE);
            }
        }
        else
        {
            startSession();
        }
    }

    private void startSession()
    {

        mRecorderProfile = RecorderProfile.getRecorderProfile(mPreferredQuality, mBitRateFactor);

        mMediaRecorder = new MediaRecorder();
        mMediaRecorder.setOnInfoListener(this);
        mMediaRecorder.setOnErrorListener(this);
        mProjectionManager = (MediaProjectionManager) getActivity().getSystemService(Context.MEDIA_PROJECTION_SERVICE);

        if (mMediaProjection != null)
        {
            startMediaRecorder();
        }
        else
        {
            Intent intent = mProjectionManager.createScreenCaptureIntent();
            startActivityForResult(intent, REQUEST_RECORD_PERMISSION_CODE, null);
        }
    }

    private void startMediaRecorder()
    {
        try
        {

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
                mMediaRecorder.setAudioEncoder(AudioEncoder.AMR_NB);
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

            finish();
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

    public void finish()
    {
        cleanup();

        FragmentTransaction fragmentTransaction = getActivity().getFragmentManager().beginTransaction();
        fragmentTransaction.remove(this).commit();
    }

    @Override
    public void onActivityResult(int requestCode, int resultCode, Intent data)
    {
        if (requestCode == REQUEST_RECORD_PERMISSION_CODE)
        {
            if (resultCode != RESULT_OK)
            {
                String message = "Permission denied for screen capture";

                Toast.makeText(this.getActivity(), message, Toast.LENGTH_LONG).show();

                if (mListener != null)
                {
                    mListener.onRecordingFailed(getResources().getString(R.string.screen_capture_permission_denied));
                }

                finish();
                return;
            }
        }

        mMediaProjectionCallback = new ScreenRecorderFragment.MediaProjectionCallback();
        mMediaProjection = mProjectionManager.getMediaProjection(resultCode, data);
        mMediaProjection.registerCallback(mMediaProjectionCallback, null);

        startMediaRecorder();
    }

    @Override
    public void onRequestPermissionsResult(int requestCode, @NonNull String permissions[], @NonNull int[] grantResults)
    {
        switch (requestCode)
        {
            case REQUEST_STORAGE_AUDIO_CAMERA_PERMISSIONS_CODE:
            {
                if ((grantResults.length > 0) && (grantResults[0] + grantResults[1]) == PackageManager.PERMISSION_GRANTED)
                {
                    startSession();
                }
                else
                {
                    mIsRecording = false;
                    String message = getResources().getString(R.string.request_required_permissions);

                    Snackbar.make(getActivity().findViewById(android.R.id.content), message,
                            Snackbar.LENGTH_INDEFINITE).setAction("ENABLE",
                            new View.OnClickListener()
                            {
                                @Override
                                public void onClick(View v)
                                {
                                    Intent intent = new Intent();
                                    intent.setAction(Settings.ACTION_APPLICATION_DETAILS_SETTINGS);
                                    intent.addCategory(Intent.CATEGORY_DEFAULT);
                                    intent.setData(Uri.parse("package:" + getActivity().getPackageName()));
                                    intent.addFlags(Intent.FLAG_ACTIVITY_NEW_TASK);
                                    intent.addFlags(Intent.FLAG_ACTIVITY_NO_HISTORY);
                                    intent.addFlags(Intent.FLAG_ACTIVITY_EXCLUDE_FROM_RECENTS);
                                    startActivity(intent);
                                }
                            }).show();

                    if (mListener != null)
                    {
                        mListener.onRecordingFailed(message);
                    }

                    finish();
                }
            }
        }
    }

    @Override
    public void onError(MediaRecorder mr, int what, int extra)
    {
        Log.e("ScreenRecorderFragment", "onError - what : " + what + " extra : " + extra);
        if (mListener != null)
        {
            mListener.onRecordingFailed(getResources().getString(R.string.failure_when_recording));
        }

        finish();
    }

    @Override
    public void onInfo(MediaRecorder mr, int what, int extra)
    {
        Log.e("ScreenRecorderFragment", "onInfo - what : " + what + " extra : " + extra);

        if (what == MediaRecorder.MEDIA_RECORDER_INFO_MAX_DURATION_REACHED)
        {
            stopRecording();
        }
    }

    // Inner Class for capturing MediaProjection Callback
    private class MediaProjectionCallback extends MediaProjection.Callback
    {
        @Override
        public void onStop()
        {
            stopRecording();
        }
    }
}