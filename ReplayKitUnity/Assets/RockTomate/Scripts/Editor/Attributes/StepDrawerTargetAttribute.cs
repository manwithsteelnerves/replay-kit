using System;

namespace HardCodeLab.RockTomate.Editor.Attributes
{
    public class StepDrawerTargetAttribute : Attribute
    {
        public readonly Type Target;

        public StepDrawerTargetAttribute(Type target)
        {
            Target = target;
        }
    }
}