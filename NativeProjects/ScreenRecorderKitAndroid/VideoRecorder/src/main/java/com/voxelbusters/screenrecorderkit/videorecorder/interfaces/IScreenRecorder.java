package com.voxelbusters.screenrecorderkit.videorecorder.interfaces;

public interface IScreenRecorder {
    boolean canRecord();

    boolean isRecording();

    void prepareRecording(IActionCompleteListener listener);

    void startRecording(IActionCompleteListener listener);

    void pauseRecording(IActionCompleteListener listener);
    void resumeRecording(IActionCompleteListener listener);

    void stopRecording(IActionCompleteListener listener);

    void discardRecording(IActionCompleteListener listener);

    void saveRecording(String fileName, ISaveRecordingListener listener);

    void openRecording(IActionCompleteListener listener);

    void shareRecording(String text, String subject, IActionCompleteListener listener);

    void setAvailabilityListener(IRecordingAvailabilityListener listener);

    void setStateChangeListener(IRecorderStateChangeListener listener);
    void setOnErrorListener(IRecorderErrorListener listener);

    void flush();
}
