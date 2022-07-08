using System;

namespace HardCodeLab.RockTomate.Editor.Attributes
{
    /// <summary>
    /// Used to specify which type a field drawer is for.
    /// </summary>
    public class FieldDrawerTargetAttribute : Attribute
    {
        public readonly Type Target;

        public FieldDrawerTargetAttribute(Type target)
        {
            Target = target;
        }
    }
}