package com.voxelbusters.screenrecorderkitdemo;

import android.app.Activity;
import android.content.res.Configuration;
import android.os.Bundle;
import android.util.Log;
import android.view.View;
import android.widget.Button;

import com.voxelbusters.screenrecorderkit.videorecorder.VideoRecorder;
import com.voxelbusters.screenrecorderkit.videorecorder.datatypes.VideoRecorderSettings;
import com.voxelbusters.screenrecorderkit.videorecorder.interfaces.IActionCompleteListener;
import com.voxelbusters.screenrecorderkit.videorecorder.interfaces.IRecorderStateChangeListener;
import com.voxelbusters.screenrecorderkit.videorecorder.interfaces.IRecordingAvailabilityListener;
import com.voxelbusters.screenrecorderkit.videorecorder.interfaces.ISaveRecordingListener;

public class MainActivity extends Activity {
    public static MainActivity INSTANCE;

    private Button     isAvailable;
    private Button     startRecording;
    private Button     stopRecording;
    private Button     previewRecording;
    private Button     discardRecording;
    private Button     saveToGallery;
    private VideoRecorder videoRecorder;

    @Override
    public void onCreate(Bundle savedInstanceState)
    {
        //Get mUnityPlayer through reflection
        //Call displayChanged(0, new_surface);
        //new_surface needs to be persistence surface created through mediacodec (https://developer.android.com/reference/android/media/MediaCodec#createPersistentInputSurface())
        //setInputSurface of mediarecorder with new_surface
        //record
        //in stop, call displayChanged(0,null) to reset back
        //Release() new_surface

        //Other alternative => Not recommended as there can be many plugins implementing custom activities
        //Override the UnityPlayerActivity and make sure UnityPlayer uses a surface view which is persistence surface
        //This can be directly used by mediaRecorder

        super.onCreate(savedInstanceState);
        INSTANCE = this;
        setContentView(R.layout.activity_main);

        isAvailable = (Button) findViewById(R.id.IsAvailable);
        startRecording = (Button) findViewById(R.id.Start);
        stopRecording = (Button) findViewById(R.id.Stop);
        previewRecording = (Button) findViewById(R.id.PreviewRecording);
        discardRecording = (Button) findViewById(R.id.DiscardRecording);
        saveToGallery = (Button) findViewById(R.id.SaveToGallery);

        VideoRecorderSettings settings = new VideoRecorderSettings();
        settings.enableMicrophone = true;
        settings.prioritiseAppAudio = true;
        videoRecorder = VideoRecorder.getInstance(this, new VideoRecorderSettings());
        videoRecorder.setAvailabilityListener(new IRecordingAvailabilityListener() {
            @Override
            public void OnAvailable(String path) {
                Log.d("MainActivity", "Recording available at : " + path);
            }
        });

        videoRecorder.setStateChangeListener(new IRecorderStateChangeListener() {
            @Override
            public void OnPrepare() {
                Log.d("MainActivity", "On Prepare");
            }

            @Override
            public void OnRecord() {
                Log.d("MainActivity", "On Start");
            }

            @Override
            public void OnPause() {
                Log.d("MainActivity", "On Pause");
            }

            @Override
            public void OnStop() {
                Log.d("MainActivity", "On Stop");
            }

            @Override
            public void OnInvalid() {
                Log.d("MainActivity", "On Invalid");
            }
        });

        isAvailable.setOnClickListener(new View.OnClickListener()
        {
            public void onClick(View arg0)
            {
                boolean isAvailable = videoRecorder.canRecord();
                Log.d("MainActivity", "isAvailable :" + isAvailable);
            }
        });

        startRecording.setOnClickListener(new View.OnClickListener()
        {
            public void onClick(View arg0)
            {
                videoRecorder.startRecording(new IActionCompleteListener() {
                    @Override
                    public void OnSuccess() {
                        Log.d("Main Activity", "Started recording");
                    }

                    @Override
                    public void OnFailure(String code, String description) {
                        Log.d("Main Activity", "Failed : " + code  + " - " + description);
                    }
                });
            }
        });

        stopRecording.setOnClickListener(new View.OnClickListener()
        {
            public void onClick(View arg0)
            {
                videoRecorder.stopRecording(new IActionCompleteListener() {
                    @Override
                    public void OnSuccess() {
                        Log.d("Main Activity","Stop Successfull");
                    }

                    @Override
                    public void OnFailure(String code, String description) {
                        Log.d("Main Activity","Stop Failed : " + code + " " + description);
                    }
                });
            }
        });

        previewRecording.setOnClickListener(new View.OnClickListener()
        {
            public void onClick(View arg0)
            {
                videoRecorder.openRecording(new IActionCompleteListener() {
                    @Override
                    public void OnSuccess() {
                        Log.d("MainActivity", "previewRecording successful" );
                    }

                    @Override
                    public void OnFailure(String code, String description) {

                    }
                });
            }
        });

        discardRecording.setOnClickListener(new View.OnClickListener()
        {
            public void onClick(View arg0)
            {
                videoRecorder.discardRecording(new IActionCompleteListener() {
                    @Override
                    public void OnSuccess() {
                        Log.d("MainActivity", "discard recording successful" );
                    }

                    @Override
                    public void OnFailure(String code, String description) {
                        Log.d("MainActivity", "discard recording failed : " + code + " " + description);
                    }
                });
            }
        });

        saveToGallery.setOnClickListener(new View.OnClickListener()
        {
            public void onClick(View arg0)
            {
                videoRecorder.saveRecording("recording_preview", new ISaveRecordingListener() {
                    @Override
                    public void OnSaveSuccess(String path) {
                        Log.d("MainActivity", "Recording saved at path : " + path);
                    }

                    @Override
                    public void OnSaveFailed(String code, String description) {
                        Log.d("MainActivity", "Failed saving recording : " + code + " " + description);
                    }
                });
            }
        });

    }

    @Override
    public void onDestroy()
    {
        super.onDestroy();
        Log.d("***", "Activity destroying...");
    }

    @Override
    public void onConfigurationChanged(Configuration newConfig)
    {
        super.onConfigurationChanged(newConfig);
    }
}