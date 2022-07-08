using System;
using System.Text;
using System.ComponentModel;
using UnityEngine;
using HardCodeLab.RockTomate.Core.Converters;
using HardCodeLab.RockTomate.Core.Extensions;

namespace HardCodeLab.RockTomate.Core.Data
{
    /// <summary>
    /// Represents a version in semantic format (MAJOR.MINOR.PATCH.BUILD).
    /// </summary>
    [Serializable]
    [TypeConverter(typeof(VersionConverter))]
    public class Version
    {
        [SerializeField]
        private string _displayText = string.Empty;

        public int Major;
        public int Minor;
        public int Patch;
        public int Build;

        public Version()
        {
            GenerateReadableString();
        }

        public Version(string str)
        {
            Set(str);
            GenerateReadableString();
        }

        public Version(int major, int minor, int patch, int build = -1)
        {
            Major = major;
            Minor = minor;
            Patch = patch;
            Build = build;
            GenerateReadableString();
        }

        /// <summary>
        /// Parses and updates semantic version.
        /// </summary>
        /// <param name="versionStr">New version.</param>
        public void Set(string versionStr)
        {
            int major;
            int minor;
            int patch;
            int build;

            if (TryParse(versionStr, out major, out minor, out patch, out build))
                Set(major, minor, patch, build);
        }

        public void Set(int major, int minor, int patch, int build = -1)
        {
            Major = major;
            Minor = minor;
            Patch = patch;
            Build = build;
            GenerateReadableString();
        }

        public static bool TryParse(string versionStr, out Version version)
        {
            int major;
            int minor;
            int patch;
            int build;

            if (!TryParse(versionStr, out major, out minor, out patch, out build))
            {
                version = null;
                return false;
            }

            version = new Version(major, minor, patch, build);
            return true;
        }

        public static bool TryParse(string versionStr, out int major, out int minor, out int patch, out int build)
        {
            major = 0;
            minor = 0;
            patch = 0;
            build = -1;

            if (versionStr.IsNullOrWhiteSpace())
                return false;

            var valStrings = versionStr.Split('.');

            for (var i = 0; i < valStrings.Length; i++)
            {
                int val;
                if (!int.TryParse(valStrings[i], out val))
                    return false;

                switch (i)
                {
                    case 0:
                        major = val;
                        break;

                    case 1:
                        minor = val;
                        break;

                    case 2:
                        patch = val;
                        break;

                    case 3:
                        build = val;
                        break;
                }
            }

            return true;
        }

        public static implicit operator string(Version version)
        {
            return version.ToString();
        }

        public static Version operator +(Version a, Version b)
        {
            return new Version(
                a.Major + b.Major,
                a.Minor + b.Minor,
                a.Patch + b.Patch,
                a.Build + b.Build
            );
        }

        public static Version operator -(Version a, Version b)
        {
            return new Version(
                a.Major - b.Major,
                a.Minor - b.Minor,
                a.Patch - b.Patch,
                a.Build - b.Build
            );
        }

        private void GenerateReadableString()
        {
            var stringBuilder = new StringBuilder();

            stringBuilder.Append(Major);
            stringBuilder.AppendFormat(".{0}", Minor);
            stringBuilder.AppendFormat(".{0}", Patch);

            if (Build > -1)
                stringBuilder.AppendFormat(".{0}", Build);

            _displayText = stringBuilder.ToString();
        }

        /// <inheritdoc />
        public override string ToString()
        {
            return _displayText;
        }
    }
}