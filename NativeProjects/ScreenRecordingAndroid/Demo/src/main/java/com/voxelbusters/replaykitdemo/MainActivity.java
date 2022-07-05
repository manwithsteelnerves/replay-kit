package com.voxelbusters.replaykitdemo;

import android.app.Activity;
import android.content.res.Configuration;
import android.os.Bundle;
import android.util.Log;
import android.view.View;
import android.widget.Button;
import android.widget.RadioGroup;

import com.voxelbusters.replaykit.ReplayKitHandler;
import com.voxelbusters.replaykit.interfaces.IReplayKitListener;
import com.voxelbusters.replaykit.internal.VideoQualityType;

public class MainActivity extends Activity implements IReplayKitListener
{
    public static MainActivity INSTANCE;

    private Button     isAvailable;
    private Button     initialise;
    private Button     startRecording;
    private Button     stopRecording;
    private Button     previewRecording;
    private Button     discardRecording;
    private Button     getRecordingPath;
    private Button     saveToGallery;
    private RadioGroup qualitySelection;
    private ReplayKitHandler replayKitHandler;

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
        initialise = (Button) findViewById(R.id.Initialise);
        startRecording = (Button) findViewById(R.id.Start);
        stopRecording = (Button) findViewById(R.id.Stop);
        previewRecording = (Button) findViewById(R.id.PreviewRecording);
        discardRecording = (Button) findViewById(R.id.DiscardRecording);
        getRecordingPath = (Button) findViewById(R.id.GetRecordingPath);
        saveToGallery = (Button) findViewById(R.id.SaveToGallery);

        qualitySelection = (RadioGroup) findViewById(R.id.qualitySelection);

        replayKitHandler = ReplayKitHandler.getInstance(this);

        replayKitHandler.setListener(this);
        replayKitHandler.setMicrophoneStatus(true);
        replayKitHandler.setIsAppAudioPriorityOverMicrophone(true);

        isAvailable.setOnClickListener(new View.OnClickListener()
        {
            public void onClick(View arg0)
            {
                boolean isAvailable = replayKitHandler.isRecordingApiAvailable();
                Log.d("MainActivity", "isAvailable :" + isAvailable);
            }
        });

        initialise.setOnClickListener(new View.OnClickListener()
        {
            public void onClick(View arg0)
            {
                replayKitHandler.initialise();
            }
        });

        startRecording.setOnClickListener(new View.OnClickListener()
        {
            public void onClick(View arg0)
            {

                int selectedQuality = VideoQualityType.QUALITY_480P.ordinal();

                replayKitHandler.startRecording(selectedQuality, 0.5f);
            }
        });

        stopRecording.setOnClickListener(new View.OnClickListener()
        {
            public void onClick(View arg0)
            {
                replayKitHandler.stopRecording();
            }
        });

        previewRecording.setOnClickListener(new View.OnClickListener()
        {
            public void onClick(View arg0)
            {
                boolean isSuccess = replayKitHandler.previewRecording();
                String path = replayKitHandler.getRecordingPath();
                Log.d("MainActivity", "Recording Path : " + path);
                Log.d("MainActivity", "previewRecording ? " + isSuccess);
            }
        });

        discardRecording.setOnClickListener(new View.OnClickListener()
        {
            public void onClick(View arg0)
            {
                replayKitHandler.discardRecording();
            }
        });

        getRecordingPath.setOnClickListener(new View.OnClickListener()
        {
            public void onClick(View arg0)
            {
                String path = replayKitHandler.getRecordingPath();
                Log.d("MainActivity", "Recording Path : " + path);
            }
        });

        saveToGallery.setOnClickListener(new View.OnClickListener()
        {
            public void onClick(View arg0)
            {
                String path = replayKitHandler.getRecordingPath();
                Log.d("MainActivity", "Recording Path : " + path);
                replayKitHandler.savePreviewRecordingToGallery("ReplayKitRecordedVideo");
                //ReplayKitHandler.getInstance().sharePreviewRecording("New recorded video!", "Replay kit Subject");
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

    @Override
    public void onPreviewOpened()
    {
        Log.d("MainActivity", "onPreviewOpened");
    }

    @Override
    public void onPreviewClosed()
    {
        Log.d("MainActivity", "onPreviewClosed");
    }

    @Override
    public void onPreviewShared(boolean success)
    {
        Log.d("MainActivity", "onPreviewShared");
    }

    @Override
    public void onInitialiseSuccess()
    {
        Log.d("MainActivity", "onInitialiseSuccess");

    }

    @Override
    public void onInitialiseFailed(String message)
    {
        Log.d("MainActivity", "onInitialiseFailed" + " Message : " + message);
    }

    @Override
    public void onPrepareRecordingSuccess() {
        Log.d("MainActivity", "onPrepareRecordingSuccess");
    }

    @Override
    public void onPrepareRecordingFailed(String error) {
        Log.d("MainActivity", "onPrepareRecordingFailed : " + error);
    }

    @Override
    public void onRecordingStarted()
    {
        Log.d("MainActivity", "onRecordingStarted");
    }

    @Override
    public void onRecordingStopped()
    {
        Log.d("MainActivity", "onRecordingStopped");
    }

    @Override
    public void onRecordingAvailable(String filePath)
    {
        Log.d("MainActivity", "onRecordingAvailable" + " Message : " + filePath);
    }

    @Override
    public void onRecordingFailed(String error)
    {
        Log.d("MainActivity", "onRecordingFailed : " + error);
    }

    @Override
    public void onPreviewSaveSuccess()
    {
        Log.d("MainActivity", "onPreviewSaveSuccess");
    }

    @Override
    public void onPreviewSaveFailed(String error)
    {
        Log.d("MainActivity", "onPreviewSaveFailed : " + error);
    }
}