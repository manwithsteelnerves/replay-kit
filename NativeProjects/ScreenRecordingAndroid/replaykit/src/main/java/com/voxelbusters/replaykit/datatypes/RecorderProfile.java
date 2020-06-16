package com.voxelbusters.replaykit.datatypes;

import android.content.Context;
import android.graphics.Point;
import android.media.CamcorderProfile;
import android.util.Log;
import android.util.Range;

import com.voxelbusters.replaykit.utils.Helper;

import java.util.HashMap;
import java.util.Map;

public class RecorderProfile
{
    public final static int[] allProfiles = new int[]
            {
                    CamcorderProfile.QUALITY_1080P,
                    CamcorderProfile.QUALITY_720P,
                    CamcorderProfile.QUALITY_480P
            };

    private final static Map bitRateMapping = new HashMap();

    public int profileQuality;
    public int width;
    public int height;
    public int videoFrameRate;
    public int videoBitRate;

    static
    {
        bitRateMapping.put(CamcorderProfile.QUALITY_1080P, new Range<Integer>(4 * 1000 * 1000, 8 * 1000 * 1000));
        bitRateMapping.put(CamcorderProfile.QUALITY_720P, new Range<Integer>(1500 * 1000, 4 * 1000 * 1000));
        bitRateMapping.put(CamcorderProfile.QUALITY_480P, new Range<Integer>(1200 * 1000, 1500 * 1000));
        bitRateMapping.put(CamcorderProfile.QUALITY_LOW, new Range<Integer>(400 * 1000, 1000 * 1000));
    }

    public static RecorderProfile getRecorderProfile(Context context, int preferredQuality, float bitRateFactor)
    {
        RecorderProfile profile = new RecorderProfile();

        CamcorderProfile camcorderProfile = null;

        try
        {
            for (int eachQualityProfile : allProfiles)
            {
                // Just fetch only profiles <= preferredQuality
                if (eachQualityProfile > preferredQuality)
                {
                    continue;
                }

                camcorderProfile = CamcorderProfile.get(eachQualityProfile);

                if (camcorderProfile != null)
                {
                    break;
                }

            }

            if (camcorderProfile == null)
            {
                camcorderProfile = CamcorderProfile.get(CamcorderProfile.QUALITY_LOW); //This profile is gaurenteed to exist.
            }
        }
        catch (Exception e)
        {
            Log.e("RecorderProfile", "Error fetching Camcorder profile : " + e.getMessage());
        }

        RecorderProfile recorderProfile = new RecorderProfile();
        Point           size            = Helper.getRawScreenSize(context);
        boolean         isLandscape     = Helper.isLandscape(context);

        if (camcorderProfile != null)
        {
            Log.d("RecorderProfile", "Bit rate : " + camcorderProfile.audioBitRate + " Sample Rate : " + camcorderProfile.audioSampleRate + " Channels : " + camcorderProfile.audioChannels);
            // Camcorder profile's dimensions are always in landscape orientation (as they are defined based on height 1080p or 720p)
            // These values consider orientation
            int camcorderProfileWidth  = (int) ((isLandscape ? camcorderProfile.videoFrameWidth : camcorderProfile.videoFrameHeight));
            int camcorderProfileHeight = (int) ((isLandscape ? camcorderProfile.videoFrameHeight : camcorderProfile.videoFrameWidth));

            float aspectRatio = size.y / (size.x * 1.0f);
            if (camcorderProfileWidth >= size.x && camcorderProfileHeight >= size.y)
            {
                recorderProfile.width = size.x;
                recorderProfile.height = size.y;
            }
            else
            {
                recorderProfile.width = camcorderProfileWidth;
                recorderProfile.height = camcorderProfileHeight;
            }
            /*else
            {
                if (isLandscape)
                {
                    recorderProfile.width = (int)((1/aspectRatio) * camcorderProfileHeight);
                    recorderProfile.height = camcorderProfileHeight;
                }
                else
                {
                    recorderProfile.width          = camcorderProfileWidth;
                    recorderProfile.height           = (int)(camcorderProfileWidth * aspectRatio);
                }
            }*/

            recorderProfile.videoBitRate = getPreferredBitRate(camcorderProfile.quality, camcorderProfile.videoBitRate, bitRateFactor);

            recorderProfile.videoFrameRate = camcorderProfile.videoFrameRate;
            recorderProfile.profileQuality = camcorderProfile.quality;

        }
        else
        {
            Log.e("RecorderProfile", "Didn't find any camcorder profiles. Setting default settings");

            recorderProfile.width = size.x;
            recorderProfile.height = size.y;
            recorderProfile.videoBitRate = 4000000;
            recorderProfile.videoFrameRate = 30;
            recorderProfile.profileQuality = -1; //Unknown
        }

        return recorderProfile;
    }

    private static int getPreferredBitRate(int quality, int defaultBitRate, float bitRateFactor)
    {
        if (bitRateFactor < 0f)
        {
            return defaultBitRate;
        }
        else
        {
            Range<Integer> range = (Range<Integer>) bitRateMapping.get(quality);

            if (range == null)
            {
                return defaultBitRate;
            }

            int requiredBitRate = (int) (range.getLower() + (range.getUpper() - range.getLower()) * bitRateFactor);

            return Math.min(requiredBitRate, defaultBitRate);
        }
    }

    @Override
    public String toString()
    {
        return "Width : " + width + " " + "Height : " + height + " " + "Bitrate : " + videoBitRate + " " + "FrameRate : " + videoFrameRate;
    }
}
