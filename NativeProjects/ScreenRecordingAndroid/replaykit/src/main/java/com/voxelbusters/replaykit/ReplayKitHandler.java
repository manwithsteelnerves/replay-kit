package com.voxelbusters.replaykit;

import android.Manifest;
import android.Manifest.permission;
import android.app.Activity;
import android.app.FragmentTransaction;
import android.content.ContentResolver;
import android.content.ContentValues;
import android.content.Context;
import android.content.Intent;
import android.media.CamcorderProfile;
import android.net.Uri;
import android.os.Build;
import android.os.Environment;
import android.os.ParcelFileDescriptor;
import android.provider.MediaStore;
import android.util.Log;
import android.widget.Toast;

import com.unity3d.player.UnityPlayer;
import com.voxelbusters.replaykit.interfaces.IPermissionRequestCallback;
import com.voxelbusters.replaykit.interfaces.IPrepareRecordingListener;
import com.voxelbusters.replaykit.interfaces.IRecordingListener;
import com.voxelbusters.replaykit.interfaces.IReplayKitListener;
import com.voxelbusters.replaykit.interfaces.IScreenRecorderPermissionRequestCallback;
import com.voxelbusters.replaykit.internal.Constants;
import com.voxelbusters.replaykit.internal.Constants.ErrorCodes;
import com.voxelbusters.replaykit.internal.PermissionRequestFragment;
import com.voxelbusters.replaykit.internal.ScreenRecorderController;
import com.voxelbusters.replaykit.internal.ScreenRecorderPermissionFragment;
import com.voxelbusters.replaykit.utils.Helper;
import com.voxelbusters.replaykitplugin.BuildConfig;

import java.io.File;
import java.io.FileInputStream;
import java.io.FileOutputStream;
import java.util.ArrayList;

import androidx.core.content.FileProvider;

public class ReplayKitHandler implements IRecordingListener
{
    // Create singleton instance
    private static ReplayKitHandler   INSTANCE;
    private static String             TAG = "ReplayKitHandler";
    private        Context            mContext;
    private        IReplayKitListener mListener;
    private        boolean            mMicrophoneEnabled;

    private String mRecordingPath;

    private ScreenRecorderPermissionFragment screenRecorderPermissionFragment;
    private Intent                           screenRecordingPermissionIntentData;

    private ScreenRecorderController screenRecorderController;

    private boolean mPrioritiseAppAudioWhenUsingMicrophone;
    private String  mRecordingServiceMessage;
    private ArrayList<IPrepareRecordingListener> prepareListeners = new ArrayList();
    private boolean startRecordingRequestProcessing;

    public static ReplayKitHandler getInstance(Context context)
    {
        if (INSTANCE == null)
        {
            INSTANCE = new ReplayKitHandler(context);
        }

        return INSTANCE;
    }

    //Optional - Remove this
    public static ReplayKitHandler getInstance()
    {
        if (INSTANCE == null)
        {
            INSTANCE = new ReplayKitHandler(UnityPlayer.currentActivity);
        }

        return INSTANCE;
    }

    public void setListener(IReplayKitListener listener)
    {
        mListener = listener;
    }

    // Make constructor private for making singleton interface
    private ReplayKitHandler(Context context)
    {
        mContext = context;
        setListener(new UnityReplayKitListener());//Setting unity listener by default
        screenRecorderController = new ScreenRecorderController(mContext, this);
    }

    public void initialise()
    {
        onInitialiseSuccess();
    }

    public void setIsAppAudioPriorityOverMicrophone(boolean value)
    {
        mPrioritiseAppAudioWhenUsingMicrophone = value;
    }

    public boolean isRecordingApiAvailable()
    {
        return (android.os.Build.VERSION.SDK_INT >= Build.VERSION_CODES.LOLLIPOP);
    }

    public void setMicrophoneStatus(boolean enable)
    {
        mMicrophoneEnabled = enable;
    }

    public void setRecordingUIVisibility(boolean visible)
    {
        Log.e(TAG, "Not yet implemented on Android");
    }

    public void prepareRecording()
    {
        prepareRecordingInternal(new IPrepareRecordingListener() {
            @Override
            public void onPrepareSuccess() {
                Log.d(TAG, "Prepare recording successful");
                onPrepareRecordingSuccess();
            }

            @Override
            public void onPrepareFailed(String error) {
                Log.e(TAG, "Prepare recording failed with error : " + error);
                onRecordingFailed(error);
            }
        });
    }

    private void prepareRecordingInternal(final IPrepareRecordingListener listener)
    {
        prepareListeners.add(listener);

        if(prepareListeners.size() == 1)
        {

            final boolean isMicEnabled = mMicrophoneEnabled;
            ArrayList<String> permissions = getRequiredPermissions(isMicEnabled);

            discardRecordingAsync();

            PermissionRequestFragment.requestPermissions(mContext, permissions, new IPermissionRequestCallback() {
                @Override
                public void onPermissionGrant() {
                    requestScreenRecordingPermissionFragment(new IScreenRecorderPermissionRequestCallback() {
                        @Override
                        public void onScreenRecordingPermissionGranted(Intent result) {
                            screenRecordingPermissionIntentData = result;
                            notifyPrepareRecordingListeners(null);
                        }

                        @Override
                        public void onScreenRecordingPermissionDenied(String message) {
                            notifyPrepareRecordingListeners(message);
                        }
                    });
                }

                @Override
                public void onPermissionDeny() {
                    String message = getPermissionDeniedForRecordingMessage(isMicEnabled);
                    notifyPrepareRecordingListeners(message);
                }
            });
        }
    }

    public void startRecording(final int preferredQuality, final float bitRateFactor)
    {
        startRecording(mMicrophoneEnabled, preferredQuality, bitRateFactor, "Recording is in progress");
    }

    // Deprecated
    public void startRecording(final boolean isMicEnabled, final int preferredQuality, final float bitRateFactor)
    {
        startRecording(isMicEnabled, preferredQuality, bitRateFactor, "Recording is in progress");
    }

    public void startRecording(final boolean isMicEnabled, final int preferredQuality, final float bitRateFactor, final String recordingServiceMessage)
    {
        if (isRecording() || startRecordingRequestProcessing)
        {
            Log.d(TAG, "Already recording in progress!");
            return;
        }

        if(!startRecordingRequestProcessing)
            startRecordingRequestProcessing = true;

        prepareRecordingInternal(new IPrepareRecordingListener() {
            @Override
            public void onPrepareSuccess() {
                Log.d(TAG, "[Start Recording] onPrepareSuccess");
                startRecordingRequestProcessing = false;
                startRecordingInternal(isMicEnabled, preferredQuality, bitRateFactor, recordingServiceMessage);
            }

            @Override
            public void onPrepareFailed(String error) {
                Log.e(TAG, "Failed while preparing for recording : " + error);
                startRecordingRequestProcessing = false;
                onRecordingFailed(error);
            }
        });
    }

    private void notifyPrepareRecordingListeners(String error)
    {
        Log.d(TAG, "Notifying prepare recording listeners..." + error);
        if(prepareListeners.size() > 0)
        {
            for (IPrepareRecordingListener each : prepareListeners)
            {
                if(error == null || error == "")
                {
                    each.onPrepareSuccess();
                }
                else
                {
                    each.onPrepareFailed(error);
                }
            }
        }
        prepareListeners.clear();
    }
    private void startRecordingInternal(final boolean isMicEnabled, final int preferredQuality, final float bitRateFactor, final String recordingServiceMessage)
    {
        Log.d(TAG, "Start Recording");
        if (isRecordingApiAvailable())
        {
            mRecordingServiceMessage = recordingServiceMessage;

            //CamcorderProfile.QUALITY_1080P - preferredQuality -> for converting from 0,1,2 levels to  QUALITY_1080P, QUALITY_720P, QUALITY_480P
            screenRecorderController.startRecording(isMicEnabled, preferredQuality, bitRateFactor, (Intent) screenRecordingPermissionIntentData, mPrioritiseAppAudioWhenUsingMicrophone, mRecordingServiceMessage);
        }
        else
        {
            onRecordingFailed(ErrorCodes.API_UNAVAILABLE);
        }

    }

    public void stopRecording()
    {
        Log.d(TAG, "Stop Recording");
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
                mListener.onRecordingFailed(ErrorCodes.API_UNAVAILABLE);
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
            final Context context   = mContext;
            final File    videoFile = new File(mRecordingPath);
            Uri           fileUri   = FileProvider.getUriForFile(mContext, Helper.getFileProviderAuthoityName(mContext), videoFile);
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
            Helper.deleteFileFromMediaStore(mContext, file);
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

    private void discardRecordingAsync()
    {
        new Thread(new Runnable()
        {
            @Override
            public void run()
            {
                // Discarding previous recording
                discardRecording();
            }
        }).start();
    }

    private void requestScreenRecordingPermissionFragment(IScreenRecorderPermissionRequestCallback listener)
    {
        if (screenRecordingPermissionIntentData == null)
        {
            screenRecorderPermissionFragment = new ScreenRecorderPermissionFragment();

            FragmentTransaction fragmentTransaction =
                    ((Activity) mContext).getFragmentManager().beginTransaction();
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
        Log.d("ReplayKitHandler", "On recording started.");
        if (mListener != null)
        {
            mListener.onRecordingStarted();
        }
    }

    @Override
    public void onRecordingStopped()
    {
        Log.d("ReplayKitHandler", "On recording stopped.");
        if (mListener != null)
        {
            mListener.onRecordingStopped();
        }
    }

    @Override
    public void onRecordingAvailable(String filePath)
    {
        Log.d("ReplayKitHandler", "onRecordingAvailable : " + filePath);

        mRecordingPath = filePath;

        if (mListener != null)
        {
            mListener.onRecordingAvailable(filePath);
        }
    }

    @Override
    public void onRecordingFailed(String error)
    {
        Log.d("ReplayKitHandler", "onRecordingFailed : " + error);

        mRecordingPath = null;
        if (mListener != null)
        {
            mListener.onRecordingFailed(error);
        }
    }

    @Override
    public void onPreviewSaveSuccess()
    {
        Log.d("ReplayKitHandler", "On preview save success");

        if (mListener != null)
        {
            mListener.onPreviewSaveSuccess();
        }
    }

    @Override
    public void onPreviewSaveFailed(String error)
    {
        Log.d("ReplayKitHandler", "On preview save failed : " + error);

        if (mListener != null)
        {
            mListener.onPreviewSaveFailed(error);
        }
    }

    @Override
    public void onPrepareRecordingSuccess() {
        Log.d("ReplayKitHandler", "On prepare recording success");

        if (mListener != null)
        {
            mListener.onPrepareRecordingSuccess();
        }
    }

    @Override
    public void onPrepareRecordingFailed(String error) {
        Log.d("ReplayKitHandler", "On prepare recording failed : " + error);

        if (mListener != null)
        {
            mListener.onPrepareRecordingFailed(error);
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

            final String  updatedFileName = fileName;
            final Context context         = mContext;
            if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.Q)
            {
                ContentValues values;
                values = new ContentValues();
                values.put(MediaStore.Video.Media.TITLE, updatedFileName);
                values.put(MediaStore.Video.Media.DISPLAY_NAME, updatedFileName);
                values.put(MediaStore.Video.Media.MIME_TYPE, "video/mp4");
                values.put(MediaStore.Video.Media.IS_PENDING, 1);
                values.put(MediaStore.Video.Media.RELATIVE_PATH, "Movies/" + Helper.getApplicationName(mContext));

                ContentResolver resolver       = mContext.getContentResolver();
                Uri             galleryUri     = MediaStore.Video.Media.getContentUri(MediaStore.VOLUME_EXTERNAL_PRIMARY);
                Uri             targetVideoUri = resolver.insert(galleryUri, values);

                try
                {

                    File            existingVideoFile = new File(mRecordingPath);
                    FileInputStream inputStream       = new FileInputStream(existingVideoFile);

                    ParcelFileDescriptor fd           = mContext.getContentResolver().openFileDescriptor(targetVideoUri, "w");
                    FileOutputStream     outputStream = new FileOutputStream(fd.getFileDescriptor());

                    byte[] buf = new byte[2048];
                    int    len;
                    while ((len = inputStream.read(buf)) > 0)
                    {
                        outputStream.write(buf, 0, len);
                    }

                    outputStream.close();
                    inputStream.close();
                    fd.close();

                    onPreviewSaveSuccess();
                }
                catch (Exception e)
                {
                    onPreviewSaveFailed(ErrorCodes.UNKNOWN);
                    e.printStackTrace();

                }
                finally
                {
                    values.clear();
                    //if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.Q)
                    values.put(MediaStore.Video.Media.IS_PENDING, 0);
                    mContext.getContentResolver().update(targetVideoUri, values, null, null);
                }
            }
            else
            {

                Helper.requestPermission(context, permission.WRITE_EXTERNAL_STORAGE, "Need external storage access for saving video to gallery", new IPermissionRequestCallback()
                {
                    @Override
                    public void onPermissionGrant()
                    {
                        String externalStoragePath = Helper.getRecordingsFolder(context, true);

                        File dir = new File(externalStoragePath);
                        dir.mkdirs();

                        File srcFile = new File(mRecordingPath);
                        File dstFile = new File(externalStoragePath + "/" + updatedFileName + ".mp4");
                        Helper.copyFile(srcFile, dstFile);
                        Helper.scanMedia(context, dstFile.getAbsolutePath());
                        onPreviewSaveSuccess();
                    }

                    @Override
                    public void onPermissionDeny()
                    {
                        showMessage("Need external storage permission for saving video to gallery : " + Constants.ErrorCodes.STORAGE_PERMISSION_DENIED);
                        onPreviewSaveFailed(Constants.ErrorCodes.STORAGE_PERMISSION_DENIED);
                    }
                });
            }
        }
        else
        {
            onPreviewSaveFailed(Constants.ErrorCodes.PREVIEW_UNAVAILABLE);
        }
    }

    public void sharePreviewRecording(String text, String subject)
    {
        if (mRecordingPath != null && !mRecordingPath.equals(""))
        {
            Helper.shareVideo(mContext, mRecordingPath, text, subject);
        }
    }

    public void showMessage(final String message)
    {
        Log.w(TAG, message);
        final Activity activity = (Activity) mContext;
        if (activity != null)
        {
            if(BuildConfig.DEBUG) {
                activity.runOnUiThread(new Runnable() {
                    @Override
                    public void run() {
                        Toast.makeText(activity, message, Toast.LENGTH_LONG);
                    }
                });
            }
        }
    }

    private ArrayList<String> getRequiredPermissions(boolean isMicEnabled)
    {
        ArrayList<String> permissionsList = new ArrayList();

        if (isMicEnabled)
        {
            permissionsList.add(Manifest.permission.RECORD_AUDIO);
        }

        return permissionsList;
    }

    private void onPermissionGrantForRecording(final boolean isMicEnabled, final int preferredQuality, final float bitRateFactor)
    {
        requestScreenRecordingPermissionFragment(new IScreenRecorderPermissionRequestCallback()
        {
            @Override
            public void onScreenRecordingPermissionGranted(Intent result)
            {
                screenRecordingPermissionIntentData = result;

            }

            @Override
            public void onScreenRecordingPermissionDenied(String message)
            {
                onRecordingFailed(message);
            }
        });
    }

    private String getPermissionDeniedForRecordingMessage(boolean isMicEnabled)
    {
        String message;

        if (isMicEnabled && !Helper.hasPermissions(mContext, permission.RECORD_AUDIO))
        {
            message = Constants.ErrorCodes.MICROPHONE_PERMISSION_DENIED;
        }
        else
        {
            message = Constants.ErrorCodes.UNKNOWN;
        }

        return message;
    }
}
