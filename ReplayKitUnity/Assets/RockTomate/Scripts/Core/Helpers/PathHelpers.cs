using System.IO;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using HardCodeLab.RockTomate.Core.Extensions;
using HardCodeLab.RockTomate.Core.Definitions;

namespace HardCodeLab.RockTomate.Core.Helpers
{
    /// <summary>
    /// Path-related helper methods.
    /// </summary>
    public static class PathHelpers
    {
        /// <summary>
        /// Resolves the paths based on a wildcard path.
        /// </summary>
        /// <param name="path">The path with wildcard pattern.</param>
        /// <param name="convertToRelative">Is true, all paths will be converted</param>
        /// <returns>Returns an array of paths resolved from a wildcard pattern.</returns>
        public static string[] ResolvePaths(string path, bool convertToRelative = false)
        {
            if (string.IsNullOrEmpty(path))
                return new string[0];

            path = path.Trim();

            string[] resultPaths;
            var wildcardPattern = GetFileName(path);

            // determine whether this path contains a wildcard or not
            if (!string.IsNullOrEmpty(wildcardPattern) && RegexDefinitions.WildcardRegex.IsMatch(wildcardPattern))
            {
                var relayDirectory = path.Substring(0, path.Length - wildcardPattern.Length);
                var absolutePath = GetFullPath(relayDirectory);

                // check if the extracted file name is actually a wildcard pattern
                if (!RegexDefinitions.WildcardRegex.IsMatch(wildcardPattern))
                {
                    resultPaths = new[] { path };
                }
                else
                {
                    resultPaths = Directory.GetFiles(absolutePath, wildcardPattern, SearchOption.AllDirectories);
                }
            }
            else
            {
                resultPaths = new[] { path };
            }

            // fix slashes and convert path to relative if requested
            for (var i = 0; i < resultPaths.Length; i++)
            {
                resultPaths[i] = convertToRelative
                    ? ConvertToAssetsPath(resultPaths[i])
                    : FixSlashes(resultPaths[i]);
            }

            return resultPaths;
        }

        public static string ConvertToAssetsPath(string fullPath)
        {
            fullPath = FixSlashes(fullPath);
            if (fullPath.StartsWith(Application.dataPath))
                fullPath = fullPath.Replace(Application.dataPath, "Assets");

            return fullPath;
        }

        public static string GetFullPath(string path)
        {
            return FixSlashes(Path.GetFullPath(path));
        }

        public static string GetFileName(string path)
        {
            return FixSlashes(Path.GetFileName(path));
        }

        public static string GetDirectoryName(string path)
        {
            return FixSlashes(Path.GetDirectoryName(path));
        }

        public static bool IsDirectoryEmpty(string path)
        {
#if NET_4_6 || NET_STANDARD_2_0
            return !Directory.EnumerateFileSystemEntries(path).Any();
#else
            return !Directory.GetFileSystemEntries(path).Any();
#endif
        }
        
        /// <summary>
        /// Deletes a directory and its contents.
        /// Unlike <see cref="Directory.Delete(string, bool)"/>, it individually sets file attributes to normal, marking them safe for removal.
        /// </summary>
        /// <param name="directoryPath">Path of a directory that will be deleted.</param>
        public static void DeleteDirectory(string directoryPath)
        {
            // get all files and directories in this directory
            var files = Directory.GetFiles(directoryPath);
            var directories = Directory.GetDirectories(directoryPath);

            // set attributes of each file to normal and delete it
            foreach (var filePath in files)
            {
                File.SetAttributes(filePath, FileAttributes.Normal);
                File.Delete(filePath);
            }

            // delete each directory
            foreach (var dirPath in directories)
            {
                DeleteDirectory(dirPath);
            }

            // finally, delete this directory
            Directory.Delete(directoryPath, false);
        }

        /// <summary>
        /// Applies Path. Combine operation but also applies <see cref="FixSlashes"/> operation.
        /// </summary>
        /// <param name="path1">The first path</param>
        /// <param name="path2">The second path</param>
        /// <returns>Combined path</returns>
        public static string Combine(string path1, string path2)
        {
            return FixSlashes(Path.Combine(path1, path2));
        }

        /// <summary>
        /// Ensures that a file path has consistent forward slashes.
        /// </summary>
        /// <param name="path">Path which will be fixed.</param>
        /// <returns>Returns a fixed path.</returns>
        public static string FixSlashes(string path)
        {
            return path.Replace('\\', '/');
        }

        /// <summary>
        /// Ensures that file paths have consistent forward slashes.
        /// </summary>
        /// <param name="paths">Collection of paths that will be fixed.</param>
        /// <returns>Returns a collection of fixed paths.</returns>
        public static IEnumerable<string> FixSlashes(IEnumerable<string> paths)
        {
            return paths.ForEach(path => FixSlashes(path));
        }
    }
}