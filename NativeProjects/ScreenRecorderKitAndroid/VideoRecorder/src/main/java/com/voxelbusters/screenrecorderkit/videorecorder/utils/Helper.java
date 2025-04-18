package com.voxelbusters.screenrecorderkit.videorecorder.utils;

import android.app.Activity;
import android.content.ContentResolver;
import android.content.Context;
import android.content.Intent;
import android.content.pm.ApplicationInfo;
import android.content.pm.PackageManager;
import android.content.res.Configuration;
import android.graphics.Point;
import android.net.Uri;
import android.os.Build;
import android.os.Environment;
import android.provider.MediaStore;
import android.util.DisplayMetrics;
import android.util.Log;
import android.view.Display;
import android.view.WindowManager;

import com.voxelbusters.screenrecorderkit.videorecorder.interfaces.IActionCompleteListener;
import com.voxelbusters.screenrecorderkit.videorecorder.interfaces.IPermissionRequestCallback;
import com.voxelbusters.screenrecorderkit.videorecorder.internal.PermissionRequestFragment;

import java.io.File;
import java.io.FileInputStream;
import java.io.FileOutputStream;
import java.io.IOException;
import java.util.ArrayList;

import androidx.core.content.FileProvider;

import static android.content.res.Configuration.ORIENTATION_LANDSCAPE;

/**
 * Created by ayyappa on 06/07/18.
 */

public class Helper
{
    public static PackageManager getPackageManager(Context context)
    {
        PackageManager packageManager = context.getPackageManager();
        return packageManager;
    }

    public static void scanMedia(Context context, String path)
    {
        File file = new File(path);
        Uri  uri  = Uri.fromFile(file);
        Intent scanFileIntent = new Intent(
                Intent.ACTION_MEDIA_SCANNER_SCAN_FILE, uri);
        context.sendBroadcast(scanFileIntent);
    }

    public static String getRecordingsFolder(Context context, boolean useExternalStorage)
    {
        if (useExternalStorage)
        {
            return Environment.getExternalStorageDirectory() + "/" + getApplicationName(context);
        }
        else
        {
            return context.getFilesDir() + "/ScreenRecorderKit";
        }
    }

    public static Point getRawScreenSize(Context context)
    {
        WindowManager wm      = (WindowManager) context.getSystemService(Context.WINDOW_SERVICE);
        Display       display = wm.getDefaultDisplay();
        Point         size    = new Point();
        /*display.getRealSize(size);
        return size;*/

        DisplayMetrics realMetrics = new DisplayMetrics();
        display.getRealMetrics(realMetrics);
        size.x = realMetrics.widthPixels;
        size.y = realMetrics.heightPixels;

        Point size1  = new Point();
        display.getRealSize(size1);

        Log.d("SIZE Real", size1.x + " " + size1.y);
        Log.d("SIZE Metrics", size.x + " " + size.y);
        return size;
    }

    public static int getDensityDpi(Context context)
    {
        WindowManager  wm             = (WindowManager) context.getSystemService(Context.WINDOW_SERVICE);
        Display        display        = wm.getDefaultDisplay();
        DisplayMetrics displayMetrics = new DisplayMetrics();
        display.getMetrics(displayMetrics);
        return displayMetrics.densityDpi;
    }

    public static boolean isLandscape(Context context)
    {
        return (getOrientation(context) == ORIENTATION_LANDSCAPE);
    }

    public static int getOrientation(Context context)
    {
        WindowManager wm = (WindowManager) context.getSystemService(Context.WINDOW_SERVICE);

        Display display = wm.getDefaultDisplay();
        Point   size    = new Point();

        display.getSize(size);
        int width  = size.x;
        int height = size.y;

        //Log.d("Replaykit Helper", "width : " + width + " height : " + height);

        if (width > height)
        {
            return Configuration.ORIENTATION_LANDSCAPE;
        }
        else
        {
            return Configuration.ORIENTATION_PORTRAIT;
        }
    }

    public static boolean hasPermissions(Context context, String... permissions)
    {
        if (android.os.Build.VERSION.SDK_INT >= Build.VERSION_CODES.M && context != null && permissions != null)
        {
            for (String permission : permissions)
            {
                if (context.checkSelfPermission(permission) != PackageManager.PERMISSION_GRANTED)
                {
                    return false;
                }
            }
        }
        return true;
    }

    public static void makePathValid(String filePath)
    {
        File file = new File(filePath);
        file.getParentFile().mkdirs();
    }

    public static String getPackageName(Context context)
    {
        String  packageName = context.getPackageName();
        return packageName;
    }

    public static String getFileProviderAuthoityName(Context context)
    {
        String authorityName = getPackageName(context) + ".screenrecorderkit.fileprovider";
        return authorityName;
    }

    public static ApplicationInfo getApplicationInfo(Context context)
    {
        PackageManager  packageManager = context.getPackageManager();
        ApplicationInfo appInfo        = null;
        try
        {
            appInfo = packageManager.getApplicationInfo(getPackageName(context), 0);
        }
        catch (PackageManager.NameNotFoundException e)
        {
            e.printStackTrace();
            Log.e("Helper", "Package name not found!");
        }
        return appInfo;
    }

    public static String getApplicationName(Context context)
    {
        ApplicationInfo appInfo        = getApplicationInfo(context);
        PackageManager  packageManager = context.getPackageManager();
        String          name           = packageManager.getApplicationLabel(appInfo).toString();

        return name;
    }

    public static void deleteFolder(String folderPath)
    {
        File dir = new File(folderPath);
        if (dir.isDirectory())
        {
            String[] children = dir.list();
            for (int i = 0; i < children.length; i++)
            {
                File file = new File(dir, children[i]);
                file.delete();
            }
        }
        dir.delete();
    }

    public static void deleteFileFromMediaStore(Context context, final File file)
    {
        final ContentResolver contentResolver = context.getContentResolver();
        String                canonicalPath;
        try
        {
            canonicalPath = file.getCanonicalPath();
        }
        catch (IOException e)
        {
            canonicalPath = file.getAbsolutePath();
        }
        final Uri uri = MediaStore.Files.getContentUri("external");
        final int result = contentResolver.delete(uri,
                MediaStore.Files.FileColumns.DATA + "=?", new String[]{canonicalPath});
        if (result == 0)
        {
            final String absolutePath = file.getAbsolutePath();
            if (!absolutePath.equals(canonicalPath))
            {
                contentResolver.delete(uri,
                        MediaStore.Files.FileColumns.DATA + "=?", new String[]{absolutePath});
            }
        }
    }

    public static void requestPermission(Context context, String permission, String infoMessage, IPermissionRequestCallback callback)
    {
        ArrayList<String> arrayList = new ArrayList<String>();
        arrayList.add(permission);
        requestPermissions(context, arrayList, infoMessage, callback);
    }

    public static void copyFile(File src, File dest)
    {
        try
        {
            dest.createNewFile();
            FileInputStream  inputStream  = new FileInputStream(src);
            FileOutputStream outputStream = new FileOutputStream(dest);

            // Transfer bytes from in to out
            byte[] buf = new byte[1024];
            int    len;
            while ((len = inputStream.read(buf)) > 0)
            {
                outputStream.write(buf, 0, len);
            }
            inputStream.close();
            outputStream.close();
        }
        catch (IOException e)
        {
            e.printStackTrace();
        }
    }

    public static void requestPermissions(Context context, ArrayList<String> permissions, String infoMessage, IPermissionRequestCallback callback)
    {
        PermissionRequestFragment.requestPermissions(context, permissions, callback);
    }

    public static boolean verifyPermissions(int[] grantResults)
    {
        // At least one result must be checked.
        if (grantResults.length < 1)
        {
            return false;
        }

        // Verify that each required permission has been granted, otherwise return false.
        for (int result : grantResults)
        {
            if (result != PackageManager.PERMISSION_GRANTED)
            {
                return false;
            }
        }
        return true;
    }

    public static void shareVideo(Context context, String filePath, String title, String message)
    {
        File file = new File(filePath);
        if (file.exists())
        {
            final Intent sharingIntent = new Intent(android.content.Intent.ACTION_SEND);
            sharingIntent.setType("video/mp4");
            if (title != null)
            {
                sharingIntent.putExtra(Intent.EXTRA_TEXT, message);
            }

            if (message != null)
            {
                sharingIntent.putExtra(android.content.Intent.EXTRA_SUBJECT, title);
            }
            Uri fileUri = FileProvider.getUriForFile(context, Helper.getFileProviderAuthoityName(context), file);

            sharingIntent.addFlags(Intent.FLAG_GRANT_WRITE_URI_PERMISSION | Intent.FLAG_GRANT_READ_URI_PERMISSION);
            sharingIntent.putExtra(Intent.EXTRA_STREAM, fileUri);

            final Activity activity = (Activity) context;
            activity.runOnUiThread(new Runnable()
            {
                @Override
                public void run()
                {
                    activity.startActivity(Intent.createChooser(sharingIntent, "Share via"));
                }
            });
        }
    }
}
