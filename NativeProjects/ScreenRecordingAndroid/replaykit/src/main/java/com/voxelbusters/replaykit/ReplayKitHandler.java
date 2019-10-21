package com.voxelbusters.replaykit;

import android.Manifest;
import android.Manifest.permission;
import android.app.Activity;
import android.app.FragmentTransaction;
import android.content.Context;
import android.content.Intent;
import android.media.CamcorderProfile;
import android.net.Uri;
import android.os.Build;
import android.os.Environment;
import android.provider.MediaStore;

import androidx.core.content.FileProvider;

import android.util.Log;
import android.widget.Toast;

import com.voxelbusters.replaykit.interfaces.IPermissionRequestCallback;
import com.voxelbusters.replaykit.interfaces.IRecordingListener;
import com.voxelbusters.replaykit.interfaces.IReplayKitListener;
import com.voxelbusters.replaykit.interfaces.IScreenRecorderPermissionRequestCallback;
import com.voxelbusters.replaykit.utils.Helper;

import java.io.File;
import java.util.ArrayList;

public class ReplayKitHandler implements IRecordingListener, IScreenRecorderPermissionRequestCallback
{
    // Create singleton instance
    private static ReplayKitHandler   INSTANCE;
    private static String             TAG = "ReplayKitHandler";
    private        Context            mContext;
    private        IReplayKitListener mListener;

    private String mRecordingPath;

    private ScreenRecorderPermissionFragment screenRecorderPermissionFragment;
    private Intent                           screenRecordingPermissionIntentData;

    private ScreenRecorderController screenRecorderController;

    private boolean mPrioritiseAppAudioWhenUsingMicrophone;
    private boolean mRequestMicrophonePermissionOnInit = false;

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
        //setListener(MainActivity.INSTANCE);

        screenRecorderController = new ScreenRecorderController(this);
    }

    public void initialise(boolean requestScreenRecordPermission, boolean requestMicrophonePermission, boolean prioritiseAppAudioWhenUsingMicrophone)
    {
        requestScreenRecordPermission = false;
        requestMicrophonePermission = false;
        mRequestMicrophonePermissionOnInit = requestMicrophonePermission;
        mPrioritiseAppAudioWhenUsingMicrophone = prioritiseAppAudioWhenUsingMicrophone;
        if (requestScreenRecordPermission && (screenRecordingPermissionIntentData == null))
        {
            requestScreenRecordingPermissionFragment(this);
        }
        else
        {
            onInitialiseSuccess();
        }
    }

    public boolean isRecordingApiAvailable()
    {
        return (android.os.Build.VERSION.SDK_INT >= Build.VERSION_CODES.LOLLIPOP);
    }

    public void startRecording(final boolean isMicEnabled, final int preferredQuality, final float bitRateFactor, final boolean useExternalStorage)
    {
        if (isRecording())
        {
            return;
        }

        if (isRecordingApiAvailable())
        {
            if (!useExternalStorage)
            {
                // Discarding previous recording
                discardRecording();
            }

            ArrayList<String> permissions = getRequiredPermissions(isMicEnabled, useExternalStorage);

            PermissionRequestFragment.requestPermissions(permissions, new IPermissionRequestCallback()
            {
                @Override
                public void onPermissionGrant()
                {
                    onPermissionGrantForRecording(isMicEnabled, preferredQuality, bitRateFactor, useExternalStorage);
                }

                @Override
                public void onPermissionDeny()
                {
                    String message = getPermissionDeniedForRecordingMessage(isMicEnabled, useExternalStorage);
                    if (mListener != null)
                    {
                        mListener.onRecordingFailed(message);
                    }
                }
            });

        }
        else
        {
            if (mListener != null)
            {
                mListener.onRecordingFailed("Recording API not available!");//mContext.getString(R.string.recording_api_unavailable));
            }
        }

    }

    public void stopRecording()
    {
        if (isRecordingApiAvailable())
        {
            if (screenRecorderController != null)
            {
                screenRecorderController.stopRecording();
            }
        }
        else
        {
            if (mListener != null)
            {
                mListener.onRecordingFailed("Recording API not available!");
            }
        }
    }

    public boolean isRecording()
    {

        if (screenRecorderController != null)
        {
            return screenRecorderController.isRecording();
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

    private void requestScreenRecordingPermissionFragment(IScreenRecorderPermissionRequestCallback listener)
    {
        screenRecordingPermissionIntentData = null;
        if (screenRecordingPermissionIntentData == null)
        {
            screenRecorderPermissionFragment = new ScreenRecorderPermissionFragment();

            FragmentTransaction fragmentTransaction =
                    ((Activity) Helper.getCurrentContext()).getFragmentManager().beginTransaction();
            fragmentTransaction.add(android.R.id.content, screenRecorderPermissionFragment);

            screenRecorderPermissionFragment.setListener(listener);
            fragmentTransaction.commit();
        }
        else
        {
            if (listener != null)
            {
                listener.onScreenRecordingPermissionGranted((Intent) screenRecordingPermissionIntentData.clone());
            }
        }
    }

    @Override
    public void onInitialiseSuccess()
    {
        if (mListener != null)
        {
            mListener.onInitialiseSuccess();
        }
    }

    @Override
    public void onInitialiseFailed(String message)
    {
        if (mListener != null)
        {
            mListener.onInitialiseFailed(message);
        }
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
    public void onRecordingStopped()
    {
        if (mListener != null)
        {
            mListener.onRecordingStopped();
        }
    }

    @Override
    public void onRecordingAvailable(String filePath)
    {
        mRecordingPath = filePath;
        Log.d("ReplayKitHandler", "onRecordingAvailable : " + filePath);

        if (mListener != null)
        {
            mListener.onRecordingAvailable(filePath);
        }
    }

    @Override
    public void onRecordingFailed(String error)
    {
        mRecordingPath = null;
        Log.d("ReplayKitHandler", "onRecordingFailed : " + error);
        if (mListener != null)
        {
            mListener.onRecordingFailed(error);
        }
    }

    @Override
    public void onPreviewSaveSuccess()
    {
        if (mListener != null)
        {
            mListener.onPreviewSaveSuccess();
        }
    }

    @Override
    public void onPreviewSaveFailed(String error)
    {
        if (mListener != null)
        {
            mListener.onPreviewSaveFailed(error);
        }
    }

    public void savePreviewRecordingToGallery(String fileName)
    {
        if (mRecordingPath != null && !mRecordingPath.equals(""))
        {
            if (fileName == null || fileName.equals(""))
            {
                fileName = "" + System.currentTimeMillis();
            }
            //Copy the file from existing path to new one. Check if file is already in the external directory.

            final String updatedFileName = fileName;
            Helper.requestPermission(permission.WRITE_EXTERNAL_STORAGE, "Need external storage access for saving video to gallery", new IPermissionRequestCallback()
            {
                @Override
                public void onPermissionGrant()
                {
                    String externalStoragePath = Helper.getRecordingsFolder(true);

                    File dir = new File(externalStoragePath);
                    dir.mkdirs();

                    File srcFile = new File(mRecordingPath);
                    File dstFile = new File(externalStoragePath + "/" + updatedFileName + ".mp4");
                    Helper.copyFile(srcFile, dstFile);
                    Helper.scanMedia(dstFile.getAbsolutePath());
                    onPreviewSaveSuccess();
                }

                @Override
                public void onPermissionDeny()
                {
                    showMessage("Need external storage permission for saving video to gallery!");
                    onPreviewSaveFailed("PERMISSION_UNAVAILABLE");
                }
            });
        }
        else
        {
            onPreviewSaveFailed("PREVIEW_UNAVAILABLE");
        }
    }

    public void sharePreviewRecording(String text, String subject)
    {
        if (mRecordingPath != null && !mRecordingPath.equals(""))
        {
            Helper.shareVideo(mRecordingPath, text, subject);
        }
    }

    public void showMessage(final String message)
    {
        Log.w(TAG, message);
        final Activity activity = (Activity) Helper.getCurrentContext();
        if (activity != null)
        {
            activity.runOnUiThread(new Runnable()
            {
                @Override
                public void run()
                {
                    Toast.makeText(activity, message, Toast.LENGTH_LONG);
                }
            });
        }
    }

    @Override
    public void onScreenRecordingPermissionGranted(Intent result)
    {
        screenRecordingPermissionIntentData = result;
        onInitialiseSuccess();

        PermissionRequestFragment.requestPermissions(this.getRequiredPermissions(mRequestMicrophonePermissionOnInit, false), new IPermissionRequestCallback()
        {

            @Override
            public void onPermissionGrant()
            {
                onInitialiseSuccess();
            }

            @Override
            public void onPermissionDeny()
            {
                String message = getPermissionDeniedForRecordingMessage(true, false);
                onInitialiseFailed(message);
            }
        });
    }

    @Override
    public void onScreenRecordingPermissionDenied(String message)
    {
        if (mListener != null)
        {
            mListener.onInitialiseFailed(message);
        }
    }

    private ArrayList<String> getRequiredPermissions(boolean isMicEnabled, boolean usesExternalStorage)
    {
        ArrayList<String> permissionsList = new ArrayList();

        if (isMicEnabled)
        {
            permissionsList.add(Manifest.permission.RECORD_AUDIO);
        }

        if (usesExternalStorage)
        {
            permissionsList.add(Manifest.permission.READ_EXTERNAL_STORAGE);
            permissionsList.add(Manifest.permission.WRITE_EXTERNAL_STORAGE);
        }

        return permissionsList;
    }

    private void onPermissionGrantForRecording(final boolean isMicEnabled, final int preferredQuality, final float bitRateFactor, final boolean useExternalStorage)
    {
        requestScreenRecordingPermissionFragment(new IScreenRecorderPermissionRequestCallback()
        {
            @Override
            public void onScreenRecordingPermissionGranted(Intent result)
            {
                screenRecordingPermissionIntentData = result;
                //CamcorderProfile.QUALITY_1080P - preferredQuality -> for converting from 0,1,2 levels to  QUALITY_1080P, QUALITY_720P, QUALITY_480P
                screenRecorderController.startRecording(isMicEnabled, CamcorderProfile.QUALITY_1080P - preferredQuality, bitRateFactor, useExternalStorage, (Intent) screenRecordingPermissionIntentData, mPrioritiseAppAudioWhenUsingMicrophone);
            }

            @Override
            public void onScreenRecordingPermissionDenied(String message)
            {
                if (mListener != null)
                {
                    mListener.onRecordingFailed(message);
                }
            }
        });
    }

    private String getPermissionDeniedForRecordingMessage(boolean isMicEnabled, boolean useExternalStorage)
    {
        String message;

        if (isMicEnabled && useExternalStorage)
        {
            message = "Please enable Microphone and Storage permissions from settings.";
        }
        else if (isMicEnabled)
        {
            message = "Please enable Microphone permission from settings.";
        }
        else
        {
            message = "Please enable Storage permission from settings.";
        }

        return message;
    }
}
