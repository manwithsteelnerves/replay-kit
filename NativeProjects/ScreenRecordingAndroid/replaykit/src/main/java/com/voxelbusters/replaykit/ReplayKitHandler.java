package com.voxelbusters.replaykit;

import android.app.Activity;
import android.app.FragmentTransaction;
import android.content.Context;
import android.content.Intent;
import android.media.CamcorderProfile;
import android.net.Uri;
import android.os.Build;
import android.os.Environment;
import android.provider.MediaStore;
import android.support.v4.content.FileProvider;
import android.util.Log;

import com.voxelbusters.replaykit.interfaces.IRecordingListener;
import com.voxelbusters.replaykit.interfaces.IReplayKitListener;
import com.voxelbusters.replaykit.utils.Helper;
import com.voxelbusters.replaykitplugin.R;

import java.io.File;

public class ReplayKitHandler implements IRecordingListener
{
    // Create singleton instance
    private static ReplayKitHandler   INSTANCE;
    private static String             TAG = "ReplayKitHandler";
    private        Context            mContext;
    private        IReplayKitListener mListener;

    private String mRecordingPath;

    private ScreenRecorderFragment screenRecorderFragment;

    public static ReplayKitHandler getInstance()
    {
        if (INSTANCE == null)
        {
            INSTANCE = new ReplayKitHandler();
        }

        return INSTANCE;
    }

    public void setListener(IReplayKitListener listener)
    {
        mListener = listener;
    }

    // Make constructor private for making singleton interface
    private ReplayKitHandler()
    {
        mContext = Helper.getCurrentContext();
        setListener(new UnityReplayKitListener());//Setting unity listener by default
    }

    public boolean isRecordingApiAvailable()
    {
        return (android.os.Build.VERSION.SDK_INT >= Build.VERSION_CODES.LOLLIPOP);
    }

    public void startRecording(boolean isMicEnabled, int preferredQuality, float bitRateFactor, boolean useExternalStorage)
    {
        if (isRecordingApiAvailable())
        {
            if (screenRecorderFragment == null)
            {
                LaunchScreenRecordingFragment();
            }

            if (!useExternalStorage)
            {
                // Discarding previous recording
                discardRecording();
            }

            //CamcorderProfile.QUALITY_1080P - preferredQuality -> for converting from 0,1,2 levels to  QUALITY_1080P, QUALITY_720P, QUALITY_480P
            screenRecorderFragment.startRecording(isMicEnabled, CamcorderProfile.QUALITY_1080P - preferredQuality, bitRateFactor, useExternalStorage);
        }
        else
        {
            if (mListener != null)
            {
                mListener.onRecordingFailed(mContext.getResources().getString(R.string.recording_api_unavailable));
            }
        }

    }

    public void stopRecording()
    {
        if (isRecordingApiAvailable())
        {
            if (screenRecorderFragment != null)
            {
                screenRecorderFragment.stopRecording();
                screenRecorderFragment = null;
            }
            else if (mListener != null)
            {
                mListener.onRecordingStopped(null);
            }
        }
        else
        {
            if (mListener != null)
            {
                mListener.onRecordingFailed(mContext.getResources().getString(R.string.recording_api_unavailable));
            }
        }
    }

    public boolean isRecording()
    {

        if (screenRecorderFragment != null)
        {
            return screenRecorderFragment.isRecording();
        }

        return false;
    }

    public boolean isPreviewAvailable()
    {
        return (mRecordingPath != null);
    }

    public boolean showCameraPreviewAt(int posX, int posY)
    {
        return false;
    }

    public void hideCameraPreview()
    {

    }

    public boolean previewRecording()
    {

        if (!isRecordingApiAvailable())
        {
            return false;
        }

        //Show preview activity
        if (mRecordingPath != null)
        {
            final Context context   = Helper.getCurrentContext();
            final File    videoFile = new File(mRecordingPath);
            Uri           fileUri   = FileProvider.getUriForFile(mContext, Helper.getFileProviderAuthoityName(), videoFile);
            final Intent  intent    = new Intent(Intent.ACTION_VIEW);
            intent.setDataAndType(fileUri, "video/mp4");
            intent.setFlags(Intent.FLAG_GRANT_READ_URI_PERMISSION);
            intent.putExtra(MediaStore.EXTRA_FINISH_ON_COMPLETION, false);

            Runnable runnable = new Runnable()
            {
                @Override
                public void run()
                {
                    context.startActivity(intent);
                }
            };

            ((Activity) context).runOnUiThread(runnable);

            return true;
        }
        else
        {
            Log.e(TAG, "No recording found!");
            return false;
        }
    }

    public boolean discardRecording()
    {
        if (!isRecordingApiAvailable() || mRecordingPath == null)
        {
            return false;
        }

        //discard recorded capture. Delete the file.
        File file = new File(mRecordingPath);

        if (mRecordingPath.contains(Environment.getExternalStorageDirectory().getAbsolutePath()))
        {
            Helper.deleteFileFromMediaStore(file);
        }
        else
        {
            if (file.exists())
            {
                file.delete();
            }
        }

        mRecordingPath = null;

        return true;
    }

    public String getRecordingPath()
    {
        return mRecordingPath;
    }

    private void LaunchScreenRecordingFragment()
    {
        screenRecorderFragment = new ScreenRecorderFragment();

        FragmentTransaction fragmentTransaction =
                ((Activity) Helper.getCurrentContext()).getFragmentManager().beginTransaction();
        fragmentTransaction.add(android.R.id.content, screenRecorderFragment);

        screenRecorderFragment.setListener(this);
        fragmentTransaction.commit();
    }

    // IRecordingListener
    @Override
    public void onRecordingStarted()
    {
        if (mListener != null)
        {
            mListener.onRecordingStarted();
        }
    }

    @Override
    public void onRecordingStopped(String filePath)
    {
        mRecordingPath = filePath;

        if (mListener != null)
        {
            mListener.onRecordingStopped(filePath);
        }
        screenRecorderFragment = null;
    }

    @Override
    public void onRecordingFailed(String error)
    {
        if (mListener != null)
        {
            mListener.onRecordingFailed(error);
        }
        screenRecorderFragment = null;
    }
}
