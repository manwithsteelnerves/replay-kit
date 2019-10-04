package com.voxelbusters.replaykit.interfaces;

public interface IPermissionRequestCallback
{
    void onPermissionGrant();

    void onPermissionDeny();
}