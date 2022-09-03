using System.Collections;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using VoxelBusters.CoreLibrary;

namespace VoxelBusters.ScreenRecorderKit.GifRecorderCore
{
    public class GifConverter
    {
        public static void ConvertFramesToGifAsync(RenderTexture[] frames, string name,
            int width, int height,
            int fps, int repeat,
            int quality, EventCallback<GifTexture> callback)
        {
            var     coroutine   = ConvertRenderTexturesToTextures(
                frames: frames,
                width: width,
                height: height,
                format: TextureFormat.RGBA32,
                callback: (textures, error) =>
                {
                    if (error == null)
                    {
                        // Create gif object with specified properties
                        var     gifTexture  = new GifTexture(textures, width, height, fps, repeat, quality);
                        callback?.Invoke(gifTexture, null);
                    }
                    else
                    {
                        callback?.Invoke(null, error);
                    }
                });
            SurrogateCoroutine.StartCoroutine(coroutine);
        }

        private static IEnumerator ConvertRenderTexturesToTextures(RenderTexture[] frames, int width,
            int height, TextureFormat format,
            EventCallback<Texture2D[]> callback)
        {
            // Convert render textures to frames
            int     frameCount          = frames.Length;
            var     convertedTextures   = new Texture2D[frameCount];
            if (SystemInfo.supportsAsyncGPUReadback)
            {
                var     nativeArray         = new NativeArray<byte>(width * height * 4, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
                for (int fIter = 0; fIter < frameCount; fIter++)
                {
                    var     request         = AsyncGPUReadback.Request(frames[fIter], 0, format);
                    yield return request;

                    // add texture to the array
                    using (var imageBytes = request.GetData<byte>())
                    {
                        var     newTexture          = CreateTexture(width, height, format);
                        newTexture.LoadRawTextureData(imageBytes);
                        convertedTextures[fIter]    = newTexture;
                    }
                }
                nativeArray.Dispose();
            }
            else
            {
                for (int fIter = 0; fIter < frameCount; fIter++)
                {
                    var     newTexture          = CreateTexture(width, height, format);

                    // copy texture data
                    RenderTexture.active        = frames[fIter];
			        newTexture.ReadPixels(new Rect(0, 0, width, height), 0, 0);
			        newTexture.Apply();
			        RenderTexture.active        = null;

                    // update array item
                    convertedTextures[fIter]    = newTexture;

                    yield return null;
                }
            }

            // send response
            callback(convertedTextures, null);
        }

        private static Texture2D CreateTexture(int width, int height, TextureFormat format)
        {
            return new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                wrapMode    = TextureWrapMode.Clamp,
			    filterMode  = FilterMode.Bilinear,
                anisoLevel  = 0,
                hideFlags   = HideFlags.HideAndDontSave,
            };
        }
    }
}