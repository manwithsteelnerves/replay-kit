using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace VoxelBusters.ScreenRecorderKit
{
    public class VideoRecorderRuntimeSettingsOption
    {
        #region Properties

        public ScreenRecorderOptionType OptionType { get; private set; }

        public bool? EnableMicrophone { get; private set; }

        public bool? ShowControls { get; private set; }

        #endregion

        #region Constructors

        private VideoRecorderRuntimeSettingsOption(ScreenRecorderOptionType optionType, bool? enableMicrophone = null,
            bool? showControls = null)
        {
            // Set properties
            OptionType          = optionType;
            EnableMicrophone    = enableMicrophone;
            ShowControls        = showControls;
        }

        #endregion

        #region Static methods

        public VideoRecorderRuntimeSettingsOption Microphone(bool enabled) => new VideoRecorderRuntimeSettingsOption(
            optionType: ScreenRecorderOptionType.EnableMicrophone,
            enableMicrophone: enabled);

        public VideoRecorderRuntimeSettingsOption Controls(bool show) => new VideoRecorderRuntimeSettingsOption(
            optionType: ScreenRecorderOptionType.ShowControls,
            showControls: show);

        #endregion

        #region Nested types

        public enum ScreenRecorderOptionType
        {
            EnableMicrophone = 1,

            ShowControls,
        }

        #endregion
    }
}