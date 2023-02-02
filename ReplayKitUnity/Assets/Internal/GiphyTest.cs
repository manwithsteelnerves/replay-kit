using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VoxelBusters.CoreLibrary;
using VoxelBusters.ScreenRecorderKit;

public class GiphyTest : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        string path = "Assets/Internal/Test.gif";
        var data = IOServices.ReadFileData(path);
        GiphyService.Upload(
            new Asset(data, MimeType.kGIFImage, "test.gif"),
            onSuccess: (remoteUrl) =>
            {
                Debug.Log(remoteUrl);
            },
            onError: (error) =>
            {
                Debug.Log(error);
            });
    }
}
