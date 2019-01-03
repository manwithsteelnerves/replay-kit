package com.voxelbusters.replaykit;

import com.unity3d.player.UnityPlayer;
import com.voxelbusters.replaykit.interfaces.IReplayKitListener;

public class UnityReplayKitListener implements IReplayKitListener
{
    final static String NativeGameObjectName = "ReplayKitInternal";


    @Override
    public void onPreviewOpened()
    {
        SendMessage("OnReplayKitPreviewOpened", "");
    }

    @Override
    public void onPreviewClosed() {
        SendMessage("OnReplayKitPreviewClosed", "");
    }

    @Override
    public void onPreviewShared(boolean success) {
        SendMessage("OnReplayKitPreviewShared", success ? "true":"false");
    }

    @Override
    public void onRecordingStarted() {
        SendMessage("OnReplayKitRecordingStarted", "");
    }

    @Override
    public void onRecordingStopped(String filePath) {
        SendMessage("OnReplayKitRecordingStopped", (filePath != null) ? filePath : "");
    }

    @Override
    public void onRecordingFailed(String error)
    {
        SendMessage("OnReplayKitRecordingFailed", error);
    }

    private void SendMessage(String method, String message)
    {
        UnityPlayer.UnitySendMessage(NativeGameObjectName, method, message);
    }
}
