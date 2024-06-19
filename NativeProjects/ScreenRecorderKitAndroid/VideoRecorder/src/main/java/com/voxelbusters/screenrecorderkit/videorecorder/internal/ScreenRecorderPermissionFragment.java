package com.voxelbusters.screenrecorderkit.videorecorder.internal;

import android.app.Activity;
import android.app.Fragment;
import android.app.FragmentTransaction;
import android.content.Context;
import android.content.Intent;
import android.media.projection.MediaProjectionConfig;
import android.media.projection.MediaProjectionManager;
import android.os.Build;
import android.widget.Toast;

import com.voxelbusters.screenrecorderkit.videorecorder.BuildConfig;
import com.voxelbusters.screenrecorderkit.videorecorder.datatypes.Error;
import com.voxelbusters.screenrecorderkit.videorecorder.interfaces.IScreenRecorderPermissionRequestCallback;

import static android.app.Activity.RESULT_OK;

public class ScreenRecorderPermissionFragment extends Fragment
{
    private              MediaProjectionManager                   mProjectionManager;
    private              IScreenRecorderPermissionRequestCallback mListener;
    private static final int                                      REQUEST_RECORD_PERMISSION_CODE = 1111;

    @Override
    public void onAttach(Activity activity) //For backward compatibility
    {
        super.onAttach(activity);
        onContextAttached(activity);
    }

    private void onContextAttached(Context context)
    {
        requestRecordingPermission();
    }

    public void setListener(IScreenRecorderPermissionRequestCallback listener)
    {
        mListener = listener;
    }

    public void requestRecordingPermission()
    {
        mProjectionManager = (MediaProjectionManager) getActivity().getSystemService(Context.MEDIA_PROJECTION_SERVICE);
        Intent intent;
        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.UPSIDE_DOWN_CAKE) {
            intent = mProjectionManager.createScreenCaptureIntent(MediaProjectionConfig.createConfigForDefaultDisplay());
        } else {
            intent = mProjectionManager.createScreenCaptureIntent();
        }

        startActivityForResult(intent, REQUEST_RECORD_PERMISSION_CODE, null);
    }

    public void finish()
    {
        mProjectionManager = null;

        FragmentTransaction fragmentTransaction = getActivity().getFragmentManager().beginTransaction();
        fragmentTransaction.remove(this).commit();
    }

    @Override
    public void onActivityResult(int requestCode, int resultCode, Intent data)
    {
        if (requestCode == REQUEST_RECORD_PERMISSION_CODE)
        {
            if (resultCode == RESULT_OK)
            {
                if (mListener != null)
                {
                    mListener.onScreenRecordingPermissionGranted(data);
                }
            }
            else
            {
                if (mListener != null)
                {
                    String message = "Screen recording permission denied by the user";
                    if(BuildConfig.DEBUG)
                        Toast.makeText(this.getActivity(), message, Toast.LENGTH_LONG).show();

                    mListener.onScreenRecordingPermissionDenied(Error.PERMISSION_UNAVAILABLE, message);
                }
            }
            finish();
        }
    }

    public static void requestScreenRecordingPermissionFragment(Activity context, IScreenRecorderPermissionRequestCallback listener)
    {
        ScreenRecorderPermissionFragment screenRecorderPermissionFragment = new ScreenRecorderPermissionFragment();

        FragmentTransaction fragmentTransaction =
                ((Activity) context).getFragmentManager().beginTransaction();
        fragmentTransaction.add(android.R.id.content, screenRecorderPermissionFragment);

        screenRecorderPermissionFragment.setListener(listener);
        fragmentTransaction.commitAllowingStateLoss();
    }
}