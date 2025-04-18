package com.voxelbusters.screenrecorderkit.videorecorder.datatypes;

import android.content.Context;
import android.graphics.Point;
import android.media.CamcorderProfile;
import android.media.MediaCodec;
import android.media.MediaCodecInfo;
import android.media.MediaCodecInfo.VideoCapabilities;
import android.media.MediaFormat;
import android.util.Log;
import android.util.Range;

import com.voxelbusters.screenrecorderkit.videorecorder.internal.VideoQualityType;
import com.voxelbusters.screenrecorderkit.videorecorder.utils.Helper;

import java.io.IOException;
import java.util.Arrays;
import java.util.HashMap;
import java.util.Map;

public class RecorderProfile
{
    private final static Map bitRateMapping = new HashMap();

    public int profileQuality;
    public int width;
    public int height;
    public int videoFrameRate;
    public int videoBitRate;

    /*static
    {
        bitRateMapping.put(CamcorderProfile.QUALITY_HIGH, new Range<Integer>(4 * 1000 * 1000, 8 * 1000 * 1000));
        bitRateMapping.put(CamcorderProfile.QUALITY_1080P, new Range<Integer>(4 * 1000 * 1000, 8 * 1000 * 1000));
        bitRateMapping.put(CamcorderProfile.QUALITY_720P, new Range<Integer>(1500 * 1000, 4 * 1000 * 1000));
        bitRateMapping.put(CamcorderProfile.QUALITY_480P, new Range<Integer>(1200 * 1000, 1500 * 1000));
        bitRateMapping.put(CamcorderProfile.QUALITY_LOW, new Range<Integer>(400 * 1000, 1000 * 1000));
    }*/

    static
    {
        bitRateMapping.put(CamcorderProfile.QUALITY_HIGH, new Range<Integer>(4000 * 1000, 8000 * 1000));
        bitRateMapping.put(CamcorderProfile.QUALITY_1080P, new Range<Integer>(4000 * 1000, 8000 * 1000));
        bitRateMapping.put(CamcorderProfile.QUALITY_720P, new Range<Integer>(1000 * 1000, 4000 * 1000));
        bitRateMapping.put(CamcorderProfile.QUALITY_480P, new Range<Integer>(400 * 1000, 1200 * 1000));
        bitRateMapping.put(CamcorderProfile.QUALITY_LOW, new Range<Integer>(100 * 1000, 400 * 1000));
    }

    public static RecorderProfile getRecorderProfile(Context context, VideoQualityType preferredQuality, float bitRateFactor)
    {
        try
        {
            MediaCodec mediaCodec = MediaCodec.createEncoderByType(MediaFormat.MIMETYPE_VIDEO_MPEG4);
            String []                        supportedTypes    = mediaCodec.getCodecInfo().getSupportedTypes();
            System.out.println("Supported media types : " + Arrays.toString(supportedTypes));

            MediaCodecInfo.CodecCapabilities codecCapabilities;
            try
            {
                codecCapabilities = mediaCodec.getCodecInfo().getCapabilitiesForType(MediaFormat.MIMETYPE_VIDEO_MPEG4);
            } catch (Exception e) {
                Log.w("Recording profile", "Failed fetching mp4 capability! Using Mpeg2");
                codecCapabilities = mediaCodec.getCodecInfo().getCapabilitiesForType(MediaFormat.MIMETYPE_VIDEO_MPEG2);
            }

            VideoCapabilities videoCapabilities = codecCapabilities.getVideoCapabilities();
            Range<Integer> widths = videoCapabilities.getSupportedWidths();
            Range<Integer> heights = videoCapabilities.getSupportedHeights();

            Log.d("Recording profile", "Width ["+widths.getLower() + " , " + widths.getUpper() + "]");
            Log.d("Recording profile", "Height ["+heights.getLower() + " , " + heights.getUpper() + "]");

        }
        catch (IOException e)
        {
            e.printStackTrace();
        }


        CamcorderProfile camcorderProfile = getCamCorderProfile(preferredQuality);
        Log.d("Recorder Profile", "Preferred Type : " + preferredQuality);

        RecorderProfile recorderProfile = new RecorderProfile();
        Point           size            = Helper.getRawScreenSize(context);
        boolean         isLandscape     = Helper.isLandscape(context);

        if (camcorderProfile != null)
        {
            Log.d("Recorder Profile", "Camcorder profile : " + camcorderProfile.quality);
            if (preferredQuality == VideoQualityType.QUALITY_MATCH_SCREEN_SIZE)
            {
                recorderProfile.width = size.x;
                recorderProfile.height = size.y;
            }
            else {
                Log.d("RecorderProfile", "Bit rate : " + camcorderProfile.audioBitRate + " Sample Rate : " + camcorderProfile.audioSampleRate + " Channels : " + camcorderProfile.audioChannels);
                // Camcorder profile's dimensions are always in landscape orientation (as they are defined based on height 1080p or 720p)
                // These values consider orientation
                int camcorderProfileWidth = (int) ((isLandscape ? camcorderProfile.videoFrameWidth : camcorderProfile.videoFrameHeight));
                int camcorderProfileHeight = (int) ((isLandscape ? camcorderProfile.videoFrameHeight : camcorderProfile.videoFrameWidth));

                /*float aspectRatio = size.y / (size.x * 1.0f);
                if (camcorderProfileWidth >= size.x && camcorderProfileHeight >= size.y) {
                    recorderProfile.width = size.x;
                    recorderProfile.height = size.y;
                    Log.d("RecorderProfile", "Setting the screen size : " + size.x + "   " + size.y);
                } else {*/
                    recorderProfile.width = camcorderProfileWidth;
                    recorderProfile.height = camcorderProfileHeight;
                //}
            }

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

    private static CamcorderProfile getCamCorderProfile(VideoQualityType qualityType)
    {
        CamcorderProfile profile = null;
        try {
                switch (qualityType) //Should fallback to lower resolutions if camcorder doesn't return a profile
                {
                    case QUALITY_MATCH_SCREEN_SIZE:
                    case QUALITY_1080P:
                        profile = CamcorderProfile.get(CamcorderProfile.QUALITY_1080P);
                        profile.videoFrameWidth = 1920;
                        profile.videoFrameHeight = 1080;
                        if (profile != null)
                            return profile;
                    case QUALITY_720P:
                        profile = CamcorderProfile.get(CamcorderProfile.QUALITY_720P);
                        profile.videoFrameWidth = 1280;
                        profile.videoFrameHeight = 720;
                        if (profile != null)
                            return profile;
                    case QUALITY_480P:
                        profile = CamcorderProfile.get(CamcorderProfile.QUALITY_480P);
                        profile.videoFrameWidth = 640;
                        profile.videoFrameHeight = 480;
                        if (profile != null)
                            return profile;
                    default:
                        profile = CamcorderProfile.get(CamcorderProfile.QUALITY_LOW);
                        profile.videoFrameWidth = 640;
                        profile.videoFrameHeight = 480;
                        return profile;
                }
        } catch (Exception e)
        {
            Log.e("Recorder Profile", e.getMessage());
            return CamcorderProfile.get(CamcorderProfile.QUALITY_LOW);
        }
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

            return requiredBitRate;//Math.min(requiredBitRate, defaultBitRate);
        }
    }

    @Override
    public String toString()
    {
        return "Width : " + width + " " + "Height : " + height + " " + "Bitrate : " + videoBitRate + " " + "FrameRate : " + videoFrameRate;
    }
}
