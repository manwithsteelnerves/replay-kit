using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using VoxelBusters.CoreLibrary;

namespace VoxelBusters.ScreenRecorderKit.GifRecorderCore
{
    public class GiphyApi
    {
        #region Properties

        public string ApiKey { get; private set; }

        private string DefaultUsername { get; set; }

        #endregion

        #region Constructors

        public GiphyApi(string apiKey, string defaultUsername)
        {
            this.ApiKey             = apiKey;
            this.DefaultUsername    = defaultUsername;
        }

        #endregion

        #region Public methods

        public void Upload(UploadRequestBody body, SuccessCallback<MetaObject> onSuccess = null, ErrorCallback onError = null)
        {
            // Validate the data
            Assert.IsArgNotNull(body, nameof(body));

            // Create request
            var     formData        = new List<IMultipartFormSection>
            {
                new MultipartFormFileSection("api_key", ApiKey),
                new MultipartFormFileSection("tags", string.Join(",", body.Tags)),
                new MultipartFormFileSection("source_post_url", body.SourceUrl),
                new MultipartFormFileSection("username", body.Username),
                new MultipartFormFileSection("file", body.Asset.Data, body.Asset.Name, "application/octet-stream"),
            };
            string  path            = $"https://upload.giphy.com/v1/gifs?api_key={ApiKey}";
            var     request         = UnityWebRequest.Post(RestClient.EscapeUrl(path), formData);
            request.downloadHandler = new DownloadHandlerBuffer();
            RestClient.SharedInstance.StartWebRequest<MetaObject>(
                request,
                onSuccess: (result) => onSuccess?.Invoke(result),
                onError: (error) => onError?.Invoke(new Error(error)));
        }

        #endregion
    }
}