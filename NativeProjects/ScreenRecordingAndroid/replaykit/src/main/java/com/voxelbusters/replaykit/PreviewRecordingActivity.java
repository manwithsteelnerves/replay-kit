package com.voxelbusters.replaykit;

import android.app.Activity;
import android.content.Intent;
import android.content.res.Configuration;
import android.graphics.SurfaceTexture;
import android.media.AudioManager;
import android.media.MediaPlayer;
import android.net.Uri;
import android.os.Bundle;
import android.support.v4.content.FileProvider;
import android.util.Log;
import android.view.Surface;
import android.view.TextureView;
import android.view.View;
import android.view.Window;
import android.view.WindowManager;
import android.widget.Button;
import android.widget.ImageButton;
import android.widget.MediaController;
import android.widget.ProgressBar;
import android.widget.Toast;
import android.widget.VideoView;

import com.voxelbusters.replaykit.utils.Helper;
import com.voxelbusters.replaykitplugin.R;

import java.io.File;
import java.io.IOException;

import static android.view.View.SYSTEM_UI_FLAG_FULLSCREEN;
import static android.view.View.SYSTEM_UI_FLAG_HIDE_NAVIGATION;

public class PreviewRecordingActivity extends Activity //Don't change this to fragment as Unity WONT support drawing in their view in future.
{
    VideoView   videoView   = null;
    ProgressBar progressBar = null;
    String      videoPath   = null;

    @Override
    protected void onCreate(Bundle savedInstanceState)
    {
        super.onCreate(savedInstanceState);

        if (savedInstanceState == null)
        {
            Intent intent     = getIntent();
            Bundle bundleInfo = intent.getExtras();

            String path = bundleInfo.getString("path");
            videoPath = path;

            setFullScreen();
            setContentView(R.layout.activity_preview_recording);

            progressBar = findViewById(R.id.progress_bar_layout);
            videoView = findViewById(R.id.video_view);

            ImageButton cancel = (ImageButton) findViewById(R.id.cancel);
            cancel.setOnClickListener(new View.OnClickListener()
            {
                @Override
                public void onClick(View v)
                {
                    close();
                    finish();
                }
            });

            ImageButton share = (ImageButton) findViewById(R.id.share);
            share.setOnClickListener(new View.OnClickListener()
            {
                @Override
                public void onClick(View v)
                {
                    Intent sharingIntent = new Intent(Intent.ACTION_SEND);
                    sharingIntent.setType("video/mp4");
                    File fileToShare = new File(videoPath);
                    Uri  uri         = FileProvider.getUriForFile(PreviewRecordingActivity.this, Helper.getFileProviderAuthoityName(), fileToShare);
                    sharingIntent.putExtra(Intent.EXTRA_STREAM, uri);
                    sharingIntent.setFlags(Intent.FLAG_GRANT_READ_URI_PERMISSION | Intent.FLAG_GRANT_WRITE_URI_PERMISSION);
                    startActivity(Intent.createChooser(sharingIntent, "Share Replay"));
                }
            });

            hideProgressSpinner();
            playVideoWithPath(path);
        }
    }

    @Override
    public void onWindowFocusChanged(boolean hasFocus)
    {
        super.onWindowFocusChanged(hasFocus);
        if (hasFocus)
        {
            setFullScreenFlags(getFullScreenFlags());
        }
    }

    @Override
    public void onConfigurationChanged(Configuration newConfig)
    {
        super.onConfigurationChanged(newConfig);
    }

    private int getFullScreenFlags()
    {
        final int flags = View.SYSTEM_UI_FLAG_LAYOUT_STABLE
                | View.SYSTEM_UI_FLAG_LAYOUT_HIDE_NAVIGATION
                | View.SYSTEM_UI_FLAG_LAYOUT_FULLSCREEN
                | View.SYSTEM_UI_FLAG_FULLSCREEN
                | View.SYSTEM_UI_FLAG_HIDE_NAVIGATION
                | View.SYSTEM_UI_FLAG_IMMERSIVE_STICKY;

        return flags;
    }

    private void setFullScreenFlags(int flags)
    {
        getWindow().getDecorView().setSystemUiVisibility(flags);
    }

    private void setFullScreen()
    {

        requestWindowFeature(Window.FEATURE_NO_TITLE);
        getWindow().setFlags(WindowManager.LayoutParams.FLAG_FULLSCREEN, WindowManager.LayoutParams.FLAG_FULLSCREEN);

        final int flags = getFullScreenFlags();
        setFullScreenFlags(flags);
        final View decorView = getWindow().getDecorView();
        decorView.setOnSystemUiVisibilityChangeListener(new View.OnSystemUiVisibilityChangeListener()
        {
            @Override
            public void onSystemUiVisibilityChange(int visibility)
            {
                if ((visibility & View.SYSTEM_UI_FLAG_FULLSCREEN) == 0)
                {
                    decorView.setSystemUiVisibility(flags);
                }
            }
        });

    }

    void showProgressSpinner()
    {
        progressBar.setVisibility(View.VISIBLE);
    }

    void hideProgressSpinner()
    {
        progressBar.setVisibility(View.GONE);
    }

    void playVideoWithPath(final String urlPath)
    {
        showProgressSpinner();

        if (urlPath == null || urlPath == "")
        {
            Log.e("ReplayKit", "Url path is null!");
            onVideoPlayError("Url path is null!");
            return;
        }

        videoView.setVideoURI(Uri.parse("file://" + urlPath));
        videoView.setOnPreparedListener(new MediaPlayer.OnPreparedListener()
        {

            @Override
            public void onPrepared(MediaPlayer mp)
            {
                hideProgressSpinner();
            }
        });

        videoView.setOnCompletionListener(new MediaPlayer.OnCompletionListener()
        {

            @Override
            public void onCompletion(MediaPlayer mp)
            {
                Log.e("ReplayKit", "Completed playing video");
                onVideoPlayEnded();
            }
        });

        videoView.setOnErrorListener(new MediaPlayer.OnErrorListener()
        {
            @Override
            public boolean onError(MediaPlayer mp, int what, int extra)
            {
                Log.e("ReplayKit", "Error occured while playing video!!!" + what + " " + extra);

                onVideoPlayError("Error occured while playing video!!!" + what + " " + extra);
                return true;//we are handling the error
            }
        });

        //Add media controller
        MediaController mediaController = new MediaController(this);
        videoView.setMediaController(mediaController);
        mediaController.setAnchorView(videoView);
        videoView.requestFocus();
        videoView.setSystemUiVisibility(SYSTEM_UI_FLAG_FULLSCREEN | SYSTEM_UI_FLAG_HIDE_NAVIGATION);

        videoView.seekTo(1);
    }

    @Override
    protected void onDestroy()
    {
        if (videoView != null)
        {
            videoView.stopPlayback();
        }

        close();
        super.onDestroy();
    }

    @Override
    protected void onResume()
    {
        super.onResume();

        if (videoView != null)
        {
            videoView.resume();
        }

    }

    @Override
    protected void onPause()
    {
        super.onPause();

        if (videoView != null)
        {
            videoView.pause();
        }
    }

    @Override
    public void onBackPressed()
    {
        super.onBackPressed();

        close();
        finish();
    }

    void close()
    {
        if (videoView != null)
        {
            onVideoPlayUserExited();
        }
    }

    void cleanup()
    {
        if (videoView != null)
        {
            videoView.stopPlayback();
            videoView = null;
        }
    }

    public void onVideoPlayEnded()
    {
    }

    public void onVideoPlayPaused()
    {

    }

    public void onVideoPlayError(String description)
    {
    }

    public void onVideoPlayUserExited()
    {
        cleanup();

    }
}
