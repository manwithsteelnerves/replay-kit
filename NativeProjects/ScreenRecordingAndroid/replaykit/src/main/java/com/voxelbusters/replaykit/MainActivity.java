package com.voxelbusters.replaykit;

import android.app.Activity;
import android.content.res.Configuration;
import android.os.Bundle;
import android.util.Log;
import android.view.View;
import android.widget.Button;
import android.widget.RadioGroup;

import com.voxelbusters.replaykit.interfaces.IReplayKitListener;
import com.voxelbusters.replaykitplugin.R;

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

    @Override
    public void onCreate(Bundle savedInstanceState)
    {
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

        ReplayKitHandler.getInstance().setListener(this);
        ReplayKitHandler.getInstance().setIsAppAudioPriorityOverMicrophone(true);

        isAvailable.setOnClickListener(new View.OnClickListener()
        {
            public void onClick(View arg0)
            {
                boolean isAvailable = ReplayKitHandler.getInstance().isRecordingApiAvailable();
                Log.d("MainActivity", "isAvailable :" + isAvailable);
            }
        });

        initialise.setOnClickListener(new View.OnClickListener()
        {
            public void onClick(View arg0)
            {
                ReplayKitHandler.getInstance().initialise();
            }
        });

        startRecording.setOnClickListener(new View.OnClickListener()
        {
            public void onClick(View arg0)
            {

                int selectedQuality = -1;
                switch (qualitySelection.getCheckedRadioButtonId())
                {
                    case R.id.quality1080p:
                        selectedQuality = 0;
                        break;
                    case R.id.quality720p:
                        selectedQuality = 1;
                        break;
                    case R.id.quality480p:
                        selectedQuality = 2;
                        break;
                }

                ReplayKitHandler.getInstance().startRecording(true, selectedQuality, -1.0f);
            }
        });

        stopRecording.setOnClickListener(new View.OnClickListener()
        {
            public void onClick(View arg0)
            {
                ReplayKitHandler.getInstance().stopRecording();
            }
        });

        previewRecording.setOnClickListener(new View.OnClickListener()
        {
            public void onClick(View arg0)
            {
                boolean isSuccess = ReplayKitHandler.getInstance().previewRecording();
                Log.d("MainActivity", "previewRecording ? " + isSuccess);
            }
        });

        discardRecording.setOnClickListener(new View.OnClickListener()
        {
            public void onClick(View arg0)
            {
                ReplayKitHandler.getInstance().discardRecording();
            }
        });

        getRecordingPath.setOnClickListener(new View.OnClickListener()
        {
            public void onClick(View arg0)
            {
                String path = ReplayKitHandler.getInstance().getRecordingPath();
                Log.d("MainActivity", "Recording Path : " + path);
            }
        });

        saveToGallery.setOnClickListener(new View.OnClickListener()
        {
            public void onClick(View arg0)
            {
                String path = ReplayKitHandler.getInstance().getRecordingPath();
                Log.d("MainActivity", "Recording Path : " + path);
                ReplayKitHandler.getInstance().savePreviewRecordingToGallery("ReplayKitRecordedVideo");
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