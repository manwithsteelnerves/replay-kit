using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VoxelBusters.CoreLibrary;

namespace VoxelBusters.RecorderKit
{
    public interface IGifRecorderInterface
    {
        #region Properties

        GifRecorderState State { get; }

        float EstimatedMemoryUse { get; }

        #endregion

        #region Methods

        void Init(GifRecorderSettings settings);

        void SetCallbacks(Callback onPreProcessingComplete, Callback<GifRecorderInterfaceSaveOperationData> onSaveProgress,
            Callback<GifRecorderInterfaceSaveOperationData> onSaveComplete);

        void Record();

        void Pause();

        void Save(string fileName);

        void Flush();

        #endregion
    }
}