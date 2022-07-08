using System.IO;
using HardCodeLab.Libraries.OdinSerializer;

namespace HardCodeLab.RockTomate.Core.Helpers
{
    /// <summary>
    /// Responsible for serializing and deserializing various data.
    /// </summary>
    public static class SerializationHelpers
    {
        /// <summary>
        /// Data format which will be used for serializing and deserializing data.
        /// </summary>
        public const DataFormat TargetFormat = DataFormat.Binary;

        /// <summary>
        /// Saves the specified data into a binary format format.
        /// </summary>
        /// <typeparam name="TData">The type of the data.</typeparam>
        /// <param name="data">The data which will be serialized and saved.</param>
        /// <param name="filePath">The file path to which the file will be saved to.</param>
        public static void Save<TData>(TData data, string filePath)
        {
            var dirName = PathHelpers.GetDirectoryName(filePath);
            if (string.IsNullOrEmpty(dirName))
                return;

            // create a directory if it didn't exist before
            if (!Directory.Exists(dirName))
                Directory.CreateDirectory(dirName);

            var bytes = Serialize(data);
            File.WriteAllBytes(filePath, bytes);
        }

        /// <summary>
        /// Serializes an object and returns an array of bytes.
        /// </summary>
        /// <typeparam name="TData">The type of the data.</typeparam>
        /// <param name="data">Data which will be serialized.</param>
        /// <returns>An array of bytes representing serialized data.</returns>
        public static byte[] Serialize<TData>(TData data)
        {
            return SerializationUtility.SerializeValue(data, TargetFormat);
        }

        /// <summary>
        /// Loads the specified file and deserializes it into a target data type.
        /// </summary>
        /// <typeparam name="TData">The type of the data.</typeparam>
        /// <param name="filePath">The file path from which data will be loaded from.</param>
        /// <returns>Returns loaded data.</returns>
        public static TData Load<TData>(string filePath)
        {
            if (!File.Exists(filePath))
                return default(TData);

            var bytes = File.ReadAllBytes(filePath);
            return Deserialize<TData>(bytes);
        }

        /// <summary>
        /// Deserializes an array of bytes into object.
        /// </summary>
        /// <typeparam name="TData">The type of the data.</typeparam>
        /// <param name="bytes">An array of bytes which will let us deserialize data from.</param>
        /// <returns>Returns deserialized data.</returns>
        public static TData Deserialize<TData>(byte[] bytes)
        {
            return SerializationUtility.DeserializeValue<TData>(bytes, TargetFormat);
        }
    }
}