package com.voxelbusters.screenrecorderkit.videorecorder.interfaces;

public interface IPermissionRequestCallback
{
    void onPermissionGrant();

    void onPermissionDeny();
}