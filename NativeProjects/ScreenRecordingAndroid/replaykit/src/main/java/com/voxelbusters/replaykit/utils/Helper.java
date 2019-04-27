package com.voxelbusters.replaykit.utils;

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
import android.support.v4.app.ActivityCompat;
import android.util.DisplayMetrics;
import android.util.Log;
import android.view.Display;
import android.view.WindowManager;

import com.unity3d.player.UnityPlayer;
//import com.voxelbusters.replaykit.MainActivity;

import java.io.File;
import java.io.IOException;

import static android.content.res.Configuration.ORIENTATION_LANDSCAPE;

/**
 * Created by ayyappa on 06/07/18.
 */

public class Helper
{

    public static Context getCurrentContext()
    {
        //return MainActivity.INSTANCE;
        return (Context) UnityPlayer.currentActivity;
    }

    public static PackageManager getPackageManager()
    {
        PackageManager packageManager = getCurrentContext().getPackageManager();
        return packageManager;
    }

    public static void scanMedia(String path)
    {
        File file = new File(path);
        Uri  uri  = Uri.fromFile(file);
        Intent scanFileIntent = new Intent(
                Intent.ACTION_MEDIA_SCANNER_SCAN_FILE, uri);
        getCurrentContext().sendBroadcast(scanFileIntent);
    }

    public static String getRecordingsFolder(boolean useExternalStorage)
    {
        if (useExternalStorage)
        {
            return Environment.getExternalStorageDirectory() + "/" + getApplicationName();
        }
        else
        {
            return getCurrentContext().getFilesDir() + "/ReplayKit";
        }
    }

    public static Point getRawScreenSize()
    {
        WindowManager wm      = (WindowManager) getCurrentContext().getSystemService(Context.WINDOW_SERVICE);
        Display       display = wm.getDefaultDisplay();
        Point         size    = new Point();
        display.getRealSize(size);
        return size;
    }

    public static int getDensityDpi()
    {
        WindowManager  wm             = (WindowManager) getCurrentContext().getSystemService(Context.WINDOW_SERVICE);
        Display        display        = wm.getDefaultDisplay();
        DisplayMetrics displayMetrics = new DisplayMetrics();
        display.getMetrics(displayMetrics);
        return displayMetrics.densityDpi;
    }

    public static boolean isLandscape()
    {
        Configuration config = getCurrentContext().getResources().getConfiguration();
        return (config.orientation == ORIENTATION_LANDSCAPE);
    }

    public static boolean hasPermissions(String... permissions)
    {
        Context context = getCurrentContext();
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

    public static String getPackageName()
    {
        Context context     = getCurrentContext();
        String  packageName = context.getPackageName();

        return packageName;
    }

    public static String getFileProviderAuthoityName()
    {
        String authorityName = getPackageName() + ".replaykit.fileprovider";
        return authorityName;
    }

    public static ApplicationInfo getApplicationInfo()
    {
        Context         context        = getCurrentContext();
        PackageManager  packageManager = context.getPackageManager();
        ApplicationInfo appInfo        = null;
        try
        {
            appInfo = packageManager.getApplicationInfo(getPackageName(), 0);
        }
        catch (PackageManager.NameNotFoundException e)
        {
            e.printStackTrace();
            Log.e("Helper", "Package name not found!");
        }
        return appInfo;
    }

    public static String getApplicationName()
    {
        Context         context        = getCurrentContext();
        ApplicationInfo appInfo        = getApplicationInfo();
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

    public static void deleteFileFromMediaStore(final File file)
    {
        final ContentResolver contentResolver = getCurrentContext().getContentResolver();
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
}
