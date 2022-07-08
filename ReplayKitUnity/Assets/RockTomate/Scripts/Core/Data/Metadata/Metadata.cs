using System;
using System.IO;
using System.Collections.Generic;
using HardCodeLab.RockTomate.Core.Helpers;
using HardCodeLab.RockTomate.Core.Metadata;
using HardCodeLab.RockTomate.Core.Definitions;

namespace HardCodeLab.RockTomate.Core.Data
{
    /// <summary>
    /// Stores metadata for all actions and their fields.
    /// </summary>
    [Serializable]
    public class Metadata
    {
        /// <summary>
        /// The metadata extension of the file.
        /// </summary>
        private const string MetadataExtension = "DAT";

        /// <summary>
        /// Returns the name of the metadata file.
        /// </summary>
        private static string MetadataFileName
        {
            get { return string.Format("metadata.{0}", MetadataExtension); }
        }

        /// <summary>
        /// Gets the metadata path.
        /// </summary>
        private static string MetadataPath
        {
            get { return PathHelpers.Combine(RockTomateDefinitions.DirInfo.CacheDirectoryPath, MetadataFileName); }
        }

        /// <summary>
        /// Stores the metadata of RockAction.
        /// Key - action's full namespace name.
        /// Value - RockAction's metadata.
        /// </summary>
        public Dictionary<string, StepMetadata> ActionData 
            = new Dictionary<string, StepMetadata>();

        /// <summary>
        /// The instance of metadata.
        /// </summary>
        private static Metadata _instance;

        /// <summary>
        /// Gets the instance of metadata by loading it from file.
        /// </summary>
        public static Metadata Instance
        {
            get
            {
                if (_instance == null)
                {
                    if (File.Exists(MetadataPath))
                    {
                        _instance = SerializationHelpers.Load<Metadata>(MetadataPath);
                    }
                    else
                    {
                        _instance = new Metadata();
                        SerializationHelpers.Save(_instance, MetadataPath);
                    }
                }

                return _instance;
            }
        }
    }
}