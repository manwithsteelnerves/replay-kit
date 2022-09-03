package com.voxelbusters.replaykit;

import android.util.Log;

import com.unity3d.player.UnityPlayer;
import com.voxelbusters.replaykit.interfaces.IReplayKitListener;

public class UnityReplayKitListener implements IReplayKitListener
{
    private final String TAG                  = "UnityReplayKitListener";
    final static  String NativeGameObjectName = "ReplayKit";

    @Override
    public void onPreviewOpened()
    {
        SendMessage("OnReplayKitPreviewOpened", "");
    }

    @Override
    public void onPreviewClosed()
    {
        SendMessage("OnReplayKitPreviewClosed", "");
    }

    @Override
    public void onPreviewShared(boolean success)
    {
        SendMessage("OnReplayKitPreviewShared", success ? "true" : "false");
    }

    @Override
    public void onInitialiseSuccess()
    {
        SendMessage("OnReplayKitInitialiseSuccess", "");

    }

    @Override
    public void onInitialiseFailed(String message)
    {
        SendMessage("OnReplayKitInitialiseFailed", message != null ? message : "");
    }

    @Override
    public void onRecordingStarted()
    {
        SendMessage("OnReplayKitRecordingStarted", "");
    }

    @Override
    public void onRecordingAvailable(String filePath)
    {
        SendMessage("OnReplayKitRecordingAvailable", filePath == null ? "" : filePath);
    }

    @Override
    public void onRecordingStopped()
    {
        SendMessage("OnReplayKitRecordingStopped", "");
    }

    @Override
    public void onRecordingFailed(String error)
    {
        SendMessage("OnReplayKitRecordingFailed", error == null ? "Unknown Error" : error);
    }

    @Override
    public void onPreviewSaveSuccess()
    {
        SendMessage("OnReplayKitPreviewSaveSuccess", "");
    }

    @Override
    public void onPreviewSaveFailed(String error)
    {
        SendMessage("OnReplayKitPreviewSaveFailed", error);
    }

    @Override
    public void onPrepareRecordingSuccess() {
        SendMessage("OnReplayKitPrepareRecordingFinished", "");
    }

    @Override
    public void onPrepareRecordingFailed(String error) {
        SendMessage("OnReplayKitPrepareRecordingFailed", error);
    }

    private void SendMessage(String method, String message)
    {
        Log.d(TAG, "[Method : " + method + "]" + " [Message : " + message + "]");
        UnityPlayer.UnitySendMessage(NativeGameObjectName, method, message);
    }
}
