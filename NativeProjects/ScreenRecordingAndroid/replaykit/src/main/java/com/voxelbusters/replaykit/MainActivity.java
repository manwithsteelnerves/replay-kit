package com.voxelbusters.replaykit;

import android.app.Activity;
import android.content.res.Configuration;
import android.media.CamcorderProfile;
import android.os.Bundle;
import android.util.Log;
import android.view.View;
import android.widget.Button;
import android.widget.RadioGroup;
import android.widget.TextView;

import com.voxelbusters.replaykit.interfaces.IReplayKitListener;
import com.voxelbusters.replaykitplugin.R;

public class MainActivity extends Activity implements IReplayKitListener
{
    public static MainActivity INSTANCE;

    private Button     isAvailable;
    private Button     startRecording;
    private Button     stopRecording;
    private Button     previewRecording;
    private Button     discardRecording;
    private Button     getRecordingPath;
    private RadioGroup qualitySelection;

    @Override
    public void onCreate(Bundle savedInstanceState)
    {
        super.onCreate(savedInstanceState);
        INSTANCE = this;
        setContentView(R.layout.activity_main);

        isAvailable = (Button) findViewById(R.id.IsAvailable);
        startRecording = (Button) findViewById(R.id.Start);
        stopRecording = (Button) findViewById(R.id.Stop);
        previewRecording = (Button) findViewById(R.id.PreviewRecording);
        discardRecording = (Button) findViewById(R.id.DiscardRecording);
        getRecordingPath = (Button) findViewById(R.id.GetRecordingPath);

        qualitySelection = (RadioGroup) findViewById(R.id.qualitySelection);

        // Changing to this listener
        ReplayKitHandler.getInstance().setListener(this);

        isAvailable.setOnClickListener(new View.OnClickListener()
        {
            public void onClick(View arg0)
            {
                boolean isAvailable = ReplayKitHandler.getInstance().isRecordingApiAvailable();
                Log.d("MainActivity", "isAvailable :" + isAvailable);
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

                ReplayKitHandler.getInstance().startRecording(true, selectedQuality, -1.0f, true);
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
    public void onRecordingStarted()
    {
        Log.d("MainActivity", "onRecordingStarted");
    }

    @Override
    public void onRecordingStopped(String filePath)
    {
        Log.d("MainActivity", "onRecordingStopped");
    }

    @Override
    public void onRecordingFailed(String error)
    {
        Log.d("MainActivity", "onRecordingFailed : " + error);
    }
}