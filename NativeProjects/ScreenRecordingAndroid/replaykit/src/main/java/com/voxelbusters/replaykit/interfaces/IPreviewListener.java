package com.voxelbusters.replaykit.interfaces;

public interface IPreviewListener
{
    void onPreviewOpened();
    void onPreviewClosed();
    void onPreviewShared(boolean success);
}
