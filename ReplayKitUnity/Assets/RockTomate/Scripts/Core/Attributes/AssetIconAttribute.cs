using System;

namespace HardCodeLab.RockTomate.Core.Attributes
{
    [AttributeUsage(AttributeTargets.Class)]
    public class AssetIconAttribute : Attribute
    {
        public string IconPath { get; private set; }

        public AssetIconAttribute(string iconPath)
        {
            IconPath = iconPath;
        }
    }
}