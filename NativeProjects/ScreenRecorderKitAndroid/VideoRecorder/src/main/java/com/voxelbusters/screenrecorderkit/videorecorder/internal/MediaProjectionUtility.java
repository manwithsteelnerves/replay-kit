package com.voxelbusters.screenrecorderkit.videorecorder.internal;

import android.app.Activity;
import android.content.Context;
import android.content.Intent;
import android.media.projection.MediaProjection;
import android.media.projection.MediaProjectionManager;
import android.util.Log;

public class MediaProjectionUtility {
    public static boolean isTokenReusable(Context context, Intent data) {
        try {
            MediaProjectionManager projectionManager = (MediaProjectionManager) context.getSystemService(Context.MEDIA_PROJECTION_SERVICE);
            MediaProjection mMediaProjection = projectionManager.getMediaProjection(Activity.RESULT_OK, data);
            mMediaProjection.stop();
            Log.d("MediaProjectionUtility", "Token is reusable!");
            return true;
        } catch (Exception e) {
            Log.e("MediaProjectionUtility", "Token not reusable!");
            return false;
        }
    }
}
