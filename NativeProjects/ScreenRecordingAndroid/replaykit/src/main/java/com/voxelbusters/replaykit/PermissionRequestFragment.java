package com.voxelbusters.replaykit;

import android.Manifest;
import android.app.Activity;
import android.app.Fragment;
import android.app.FragmentTransaction;
import android.content.Context;
import android.content.Intent;
import android.content.pm.PackageManager;
import android.media.MediaRecorder;
import android.media.projection.MediaProjectionManager;
import android.os.Build;
import android.os.Build.VERSION_CODES;
import android.os.Bundle;
import android.support.annotation.NonNull;
import android.support.annotation.RequiresApi;
import android.widget.Toast;

import com.voxelbusters.replaykit.datatypes.RecorderProfile;
import com.voxelbusters.replaykit.interfaces.IPermissionRequestCallback;
import com.voxelbusters.replaykit.utils.Helper;

import java.util.ArrayList;

import static android.app.Activity.RESULT_OK;

public class PermissionRequestFragment extends Fragment
{
    private IPermissionRequestCallback mListener;

    private static final int    PERMISSIONS_REQUEST_CODE = 1112;
    private static final String PERMISSION_LIST          = "PERMISSION_LIST";

    @Override
    public void onCreate(Bundle savedInstanceState)
    {
        super.onCreate(savedInstanceState);
        String[] permissionList = getArguments().getStringArray("PERMISSION_LIST");

        if (!Helper.hasPermissions(permissionList))
        {
            if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.M)
            {
                requestPermissions(permissionList, PERMISSIONS_REQUEST_CODE);
            }
        }
        else
        {
            if (mListener != null)
            {
                mListener.onPermissionGrant();
            }

            finish();
        }
    }

    public void setListener(IPermissionRequestCallback listener)
    {
        mListener = listener;
    }

    public void finish()
    {
        mListener = null;
        FragmentTransaction fragmentTransaction = getActivity().getFragmentManager().beginTransaction();
        fragmentTransaction.remove(this).commit();
    }

    private boolean verifyPermissions(int[] grantResults)
    {
        // At least one result must be checked.
        if (grantResults.length < 1)
        {
            return false;
        }

        // Verify that each required permission has been granted, otherwise return false.
        for (int result : grantResults)
        {
            if (result != PackageManager.PERMISSION_GRANTED)
            {
                return false;
            }
        }
        return true;
    }

    @Override
    public void onRequestPermissionsResult(int requestCode, @NonNull String permissions[], @NonNull int[] grantResults)
    {
        switch (requestCode)
        {
            case PERMISSIONS_REQUEST_CODE:
            {
                if (verifyPermissions(grantResults))
                {
                    if (mListener != null)
                    {
                        mListener.onPermissionGrant();
                    }
                }
                else
                {
                    if (mListener != null)
                    {
                        mListener.onPermissionDeny();
                    }
                }
                finish();
            }
            break;
        }
    }

    public static void requestPermissions(ArrayList<String> permissions, IPermissionRequestCallback callback)
    {
        if (Build.VERSION.SDK_INT < Build.VERSION_CODES.M || permissions.size() == 0)
        {
            if (callback != null)
            {
                callback.onPermissionGrant();
            }
            return;
        }

        final PermissionRequestFragment permissionRequest = new PermissionRequestFragment();
        permissionRequest.setListener(callback);

        Activity activity = (Activity) Helper.getCurrentContext();
        Bundle   bundle   = new Bundle();

        bundle.putStringArray(PermissionRequestFragment.PERMISSION_LIST, permissions.toArray(new String[permissions.size()]));
        permissionRequest.setArguments(bundle);

        FragmentTransaction fragmentTransaction = activity.getFragmentManager().beginTransaction();
        fragmentTransaction.add(0, permissionRequest);
        fragmentTransaction.commit();
    }
}