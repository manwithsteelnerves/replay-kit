package com.voxelbusters.screenrecorderkit.videorecorder;

import android.Manifest;
import android.Manifest.permission;
import android.app.Activity;
import android.content.ContentResolver;
import android.content.ContentValues;
import android.content.Context;
import android.content.Intent;
import android.net.Uri;
import android.os.Build;
import android.os.ParcelFileDescriptor;
import android.provider.MediaStore;
import android.util.Log;
import android.widget.Toast;

import com.voxelbusters.screenrecorderkit.videorecorder.datatypes.Error;
import com.voxelbusters.screenrecorderkit.videorecorder.datatypes.RecorderState;
import com.voxelbusters.screenrecorderkit.videorecorder.datatypes.VideoRecorderSettings;
import com.voxelbusters.screenrecorderkit.videorecorder.interfaces.IActionCompleteListener;
import com.voxelbusters.screenrecorderkit.videorecorder.interfaces.IPermissionRequestCallback;
import com.voxelbusters.screenrecorderkit.videorecorder.interfaces.IRecorderErrorListener;
import com.voxelbusters.screenrecorderkit.videorecorder.interfaces.IRecorderStateChangeListener;
import com.voxelbusters.screenrecorderkit.videorecorder.interfaces.IRecordingAvailabilityListener;
import com.voxelbusters.screenrecorderkit.videorecorder.interfaces.ISaveRecordingListener;
import com.voxelbusters.screenrecorderkit.videorecorder.interfaces.IScreenRecorder;
import com.voxelbusters.screenrecorderkit.videorecorder.interfaces.IScreenRecorderPermissionRequestCallback;
import com.voxelbusters.screenrecorderkit.videorecorder.interfaces.IVideoRecorderListener;
import com.voxelbusters.screenrecorderkit.videorecorder.internal.MediaProjectionUtility;
import com.voxelbusters.screenrecorderkit.videorecorder.internal.PermissionRequestFragment;
import com.voxelbusters.screenrecorderkit.videorecorder.internal.ScreenRecorderController;
import com.voxelbusters.screenrecorderkit.videorecorder.internal.ScreenRecorderPermissionFragment;
import com.voxelbusters.screenrecorderkit.videorecorder.utils.Helper;

import java.io.File;
import java.io.FileInputStream;
import java.io.FileOutputStream;
import java.util.ArrayList;

import androidx.core.content.FileProvider;

public class VideoRecorder implements IScreenRecorder, IVideoRecorderListener
{
    // Create singleton instance
    private static VideoRecorder        INSTANCE;
    private static String               TAG = "VideoRecorder";
    private        Context              mContext;

    private String mRecordingPath;
    private Intent                           screenRecordingPermissionIntentData;

    private ScreenRecorderController screenRecorderController;

    private ArrayList<IActionCompleteListener> prepareListeners = new ArrayList();

    private VideoRecorderSettings mSettings;
    private RecorderState mState = RecorderState.Invalid;
    private IRecorderStateChangeListener mStateChangeListener;

    private IActionCompleteListener mStartListener, mStopListener, mPauseListener, mResumeListener, mDiscardListener;
    private IRecordingAvailabilityListener mAvailabilityListener;
    private IRecorderErrorListener mErrorListener;

    public static VideoRecorder getInstance(Context context, VideoRecorderSettings settings)
    {
        if (INSTANCE == null)
        {
            INSTANCE = new VideoRecorder(context, settings);
        }

        return INSTANCE;
    }

    // Make constructor private for making singleton interface
    private VideoRecorder(Context context, VideoRecorderSettings settings)
    {
        mContext = context;
        mSettings = settings;
        screenRecorderController = new ScreenRecorderController(mContext, settings, this);
    }

    public boolean canRecord()
    {
        return (android.os.Build.VERSION.SDK_INT >= Build.VERSION_CODES.LOLLIPOP);
    }

    @Override
    public void prepareRecording(IActionCompleteListener listener)
    {
        if(!canRecord())
        {
            listener.OnFailure(Error.API_UNAVAILABLE, "Recording api not available");
            return;
        }

        if(isRecordingOrPaused())
        {
            listener.OnFailure(Error.RECORDING_IN_PROGRESS, "Already recording in process. Stop the current recording to prepare another.");
            return;
        }

        prepareRecordingInternal(listener);
    }

    private void prepareRecordingInternal(final IActionCompleteListener listener)
    {
        prepareListeners.add(listener);

        if(prepareListeners.size() == 1)
        {

            final boolean isMicEnabled = mSettings.enableMicrophone;
            ArrayList<String> permissions = getRequiredPermissions(isMicEnabled);

            flushAsync();

            PermissionRequestFragment.requestPermissions(mContext, permissions, new IPermissionRequestCallback() {
                @Override
                public void onPermissionGrant() {
                    requestScreenRecordingPermissionFragmentIfRequired(new IScreenRecorderPermissionRequestCallback() {
                        @Override
                        public void onScreenRecordingPermissionGranted(Intent result) {
                            screenRecordingPermissionIntentData = result;
                            mState = RecorderState.Prepare;
                            notifyPrepareRecordingListeners(null, null);
                        }

                        @Override
                        public void onScreenRecordingPermissionDenied(String errorCode, String errorDescripton) {
                            notifyPrepareRecordingListeners(Error.PERMISSION_UNAVAILABLE, errorDescripton);
                        }
                    });
                }

                @Override
                public void onPermissionDeny() {
                    String message = getPermissionDeniedForRecordingMessage(isMicEnabled);
                    notifyPrepareRecordingListeners(Error.PERMISSION_UNAVAILABLE, message);
                }
            });
        }
    }

    public void startRecording(IActionCompleteListener listener)
    {
        mStartListener = listener;

        if (isRecordingOrPaused())
        {
            Log.d(TAG, "Already recording in progress!");
            onStartRecordingFailed(Error.RECORDING_IN_PROGRESS, "Already recording in progress");
            return;
        }

        if(mState != RecorderState.Prepare)
        {
            prepareRecording(new IActionCompleteListener() {
                @Override
                public void OnSuccess() {
                    screenRecorderController.startRecording((Intent) screenRecordingPermissionIntentData);
                }

                @Override
                public void OnFailure(String code, String description) {
                    listener.OnFailure(code, description);
                }
            });
            return;
        }

        screenRecorderController.startRecording((Intent) screenRecordingPermissionIntentData);
    }

    private void notifyPrepareRecordingListeners(String errorCode, String errorDescription)
    {
        Log.d(TAG, "Notifying prepare recording listeners..." + errorCode);
        if(prepareListeners.size() > 0)
        {
            for (IActionCompleteListener each : prepareListeners)
            {
                if(errorCode == null || errorCode == "")
                {
                    each.OnSuccess();
                }
                else
                {
                    each.OnFailure(errorCode, errorDescription);
                }
            }
        }
        prepareListeners.clear();
    }

    public void stopRecording(IActionCompleteListener listener)
    {
        mStopListener = listener;

        if(!isRecording())
        {
            onStopRecordingFailed(Error.ACTIVE_RECORDING_UNAVAILABLE, "No recording in progress");
        }

        if (screenRecorderController != null)
        {
            screenRecorderController.stopRecording();
        }
    }

    public boolean isRecording()
    {
        return mState == RecorderState.Record;
    }

    public boolean isRecordingOrPaused()
    {
        return isRecording() || mState == RecorderState.Pause;
    }

    @Override
    public void pauseRecording(IActionCompleteListener listener) {
        mPauseListener = listener;

        if(mState == RecorderState.Pause) {
            onPauseRecordingSuccess();
            return;
        }
        
        if(mState != RecorderState.Record)
        {
            listener.OnFailure(Error.ACTIVE_RECORDING_UNAVAILABLE, "No recording in progress");
            return;
        }

        screenRecorderController.pauseRecording();
    }

    @Override
    public void resumeRecording(IActionCompleteListener listener) {
        mResumeListener = listener;

        if(!isRecordingOrPaused())
        {
            listener.OnFailure(Error.ACTIVE_RECORDING_UNAVAILABLE, "No recording in progress");
            return;
        } else if(isRecording()) {
            onResumeRecordingSuccess();
            return;
        }
        
        screenRecorderController.resumeRecording();
    }

    @Override
    public void discardRecording(IActionCompleteListener listener)
    {
        if(!isRecordingOrPaused())
        {
            listener.OnFailure(Error.ACTIVE_RECORDING_UNAVAILABLE, "No recording in progress");
        }

        if (screenRecorderController != null)
        {
            mDiscardListener = listener;
            screenRecorderController.discardRecording();
        }
    }

    @Override
    public void saveRecording(String fileName, ISaveRecordingListener listener) {
        saveRecordingToGallery(fileName, listener);
    }

    @Override
    public void setAvailabilityListener(IRecordingAvailabilityListener listener) {
        mAvailabilityListener = listener;
    }

    @Override
    public void setStateChangeListener(IRecorderStateChangeListener listener) {
        mStateChangeListener = listener;
    }

    @Override
    public void setOnErrorListener(IRecorderErrorListener listener) {
        mErrorListener = listener;
    }

    public boolean isRecordingAvailable()
    {
        return (mRecordingPath != null);
    }

    public void openRecording(IActionCompleteListener listener)
    {
        if(mRecordingPath == null) {
            listener.OnFailure(Error.ACTIVE_RECORDING_UNAVAILABLE, "No active recording available");
            return;
        }

        //Show preview activity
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
                listener.OnSuccess();
            }
        };

        ((Activity) context).runOnUiThread(runnable);
    }

    @Override
    public void flush() {
        screenRecorderController.flush();
        mRecordingPath = null;
        setState(RecorderState.Invalid);
    }

    private void flushAsync()
    {
        new Thread(new Runnable()
        {
            @Override
            public void run()
            {
                // Discarding previous recording
                flush();
            }
        }).start();
    }

    private void requestScreenRecordingPermissionFragmentIfRequired(IScreenRecorderPermissionRequestCallback listener)
    {
        if (screenRecordingPermissionIntentData == null || !MediaProjectionUtility.isTokenReusable(mContext, (Intent)screenRecordingPermissionIntentData.clone()))
        {
            Log.d("ReplayKitManager", "Requesting screen recording permission!");
            ScreenRecorderPermissionFragment.requestScreenRecordingPermissionFragment((Activity) mContext, listener);
        }
        else
        {
            Log.d("ReplayKitManager", "Permission token already exists!");

            if (listener != null)
            {
                listener.onScreenRecordingPermissionGranted((Intent) screenRecordingPermissionIntentData.clone());
            }
        }
    }

    private void saveRecordingToGallery(String fileName, ISaveRecordingListener listener)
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

                    listener.OnSaveSuccess(targetVideoUri.getPath());
                }
                catch (Exception e)
                {
                    listener.OnSaveFailed(Error.UNKNOWN, e.getLocalizedMessage());
                    e.printStackTrace();
                }
                finally
                {
                    values.clear();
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
                        listener.OnSaveSuccess(dstFile.getAbsolutePath());
                    }

                    @Override
                    public void onPermissionDeny()
                    {
                        listener.OnSaveFailed(Error.PERMISSION_UNAVAILABLE, "Need external storage permission for saving video to gallery");
                    }
                });
            }
        }
        else
        {
            listener.OnSaveFailed(Error.ACTIVE_RECORDING_UNAVAILABLE, "No recording available to save");
        }
    }

    public void shareRecording(String text, String subject, IActionCompleteListener listener)
    {
        if (mRecordingPath != null && !mRecordingPath.equals(""))
        {
            Helper.shareVideo(mContext, mRecordingPath, text, subject);
            listener.OnSuccess();
        }
        else {
            listener.OnFailure(Error.ACTIVE_RECORDING_UNAVAILABLE, "No recording available");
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

    private String getPermissionDeniedForRecordingMessage(boolean isMicEnabled)
    {
        String message;

        if (isMicEnabled && !Helper.hasPermissions(mContext, permission.RECORD_AUDIO))
        {
            message = "Micorphone permission is not available.";
        }
        else
        {
            message = "Unknown";
        }

        return message;
    }

    @Override
    public void onStartRecordingSuccess() {

        setState(RecorderState.Record);
        if(mStartListener != null) {
            mStartListener.OnSuccess();
        }
    }

    @Override
    public void onStartRecordingFailed(String errorCode, String errorDescription) {
        if(mStartListener != null) {
            mStartListener.OnFailure(errorCode, errorDescription);
        }

        onRecordingFailed(errorCode, errorDescription);
    }

    @Override
    public void onPauseRecordingSuccess() {
        setState(RecorderState.Pause);
        if(mPauseListener != null) {
            mPauseListener.OnSuccess();
        }
    }

    @Override
    public void onPauseRecordingFailed(String errorCode, String errorDescription) {
        if(mPauseListener != null) {
            mPauseListener.OnFailure(errorCode, errorDescription);
        }

        onRecordingFailed(errorCode, errorDescription);
    }

    @Override
    public void onResumeRecordingSuccess() {
        setState(RecorderState.Record);
        if(mResumeListener != null) {
            mResumeListener.OnSuccess();
        }
    }

    @Override
    public void onResumeRecordingFailed(String errorCode, String errorDescription) {
        if(mResumeListener != null) {
            mResumeListener.OnFailure(errorCode, errorDescription);
        }

        onRecordingFailed(errorCode, errorDescription);
    }

    @Override
    public void onStopRecordingSuccess() {
        setState(RecorderState.Stop);
        if(mStopListener != null) {
            mStopListener.OnSuccess();
        }
    }

    @Override
    public void onStopRecordingFailed(String errorCode, String errorDescription) {
        setState(RecorderState.Stop);
        if(mStopListener != null) {
            mStopListener.OnFailure(errorCode, errorDescription);
        }

        onRecordingFailed(errorCode, errorDescription);
    }

    @Override
    public void onDiscardRecordingSuccess() {
        setState(RecorderState.Invalid);
        if(mDiscardListener != null) {
            mDiscardListener.OnSuccess();
        }
    }

    @Override
    public void onDiscardRecordingFailed(String errorCode, String errorDescription) {
        setState(RecorderState.Invalid);
        if(mDiscardListener != null) {
            mDiscardListener.OnFailure(errorCode, errorDescription);
        }

        onRecordingFailed(errorCode, errorDescription);
    }

    @Override
    public void onRecordingAvailable(String filePath) {
        mRecordingPath = filePath;
        if(mAvailabilityListener != null) {
            mAvailabilityListener.OnAvailable(filePath);
        }
    }

    @Override
    public void onRecordingFailed(String errorCode, String errorDescription) {
        if(mErrorListener != null) {
            mErrorListener.OnError(errorCode, errorDescription);
        }
    }

    private void setState(RecorderState state) {
        RecorderState oldState = mState;
        mState = state;

        if(state != oldState && mStateChangeListener != null) {
            switch (state) {
                case Prepare:
                    mStateChangeListener.OnPrepare();
                    break;
                case Record:
                    mStateChangeListener.OnRecord();
                    break;
                case Stop:
                    mStateChangeListener.OnStop();
                    break;
                case Pause:
                    mStateChangeListener.OnPause();
                    break;
                case Invalid:
                    mStateChangeListener.OnInvalid();
                    break;
                default:
                    throw new IllegalStateException("Unexpected state!");
            }
        }
    }

}
