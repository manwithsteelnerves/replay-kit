using System;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using HardCodeLab.RockTomate.Editor.Controls;
using HardCodeLab.RockTomate.Core.Extensions;
using HardCodeLab.RockTomate.Editor.Attributes;

namespace HardCodeLab.RockTomate.Editor
{
    /// <summary>
    /// Used to store all common editor fields
    /// </summary>
    public static class EditorDrawerDefinitions
    {
        private static Dictionary<Type, FieldDrawer> _fieldDrawers;
        private static Dictionary<Type, StepDrawer> _stepDrawers;

        public static Dictionary<Type, FieldDrawer> FieldDrawers
        {
            get
            {
                if (_fieldDrawers == null)
                    GetFieldDrawers();

                return _fieldDrawers;
            }
        }

        public static Dictionary<Type, StepDrawer> StepDrawers
        {
            get
            {
                if (_stepDrawers == null)
                    GetStepDrawers();

                return _stepDrawers;
            }
        }

        private static void GetStepDrawers()
        {
            _stepDrawers = new Dictionary<Type, StepDrawer>();
            var stepDrawerTypes = typeof(StepDrawer).GetDerivedFrom(t => !t.IsAbstract);

            foreach (var stepDrawerType in stepDrawerTypes)
            {
                Type stepDrawerTargetType = null;

                StepDrawerTargetAttribute stepDrawerAttribute;
                if (stepDrawerType.TryGetAttribute(out stepDrawerAttribute))
                {
                    stepDrawerTargetType = stepDrawerAttribute.Target;
                }
                else
                {
                    if (stepDrawerType.BaseType != null)
                        stepDrawerTargetType = stepDrawerType.BaseType.GetGenericArguments().FirstOrDefault();
                }

                if (stepDrawerTargetType == null)
                    continue;

                var stepDrawerInstance = (StepDrawer) Activator.CreateInstance(stepDrawerType);
                _stepDrawers.Add(stepDrawerTargetType, stepDrawerInstance);
            }
        }

        private static void GetFieldDrawers()
        {
            _fieldDrawers = new Dictionary<Type, FieldDrawer>();

            var fieldDrawerTypes = Assembly.GetAssembly(typeof(FieldDrawer)).GetTypes()
                .Where(myType => myType.IsClass && !myType.IsAbstract && myType.IsSubclassOf(typeof(FieldDrawer)));

            foreach (var fieldDrawerType in fieldDrawerTypes)
            {
                Type fieldDrawerTargetType = null;

                FieldDrawerTargetAttribute fieldDrawerAttribute;
                if (fieldDrawerType.TryGetAttribute(out fieldDrawerAttribute))
                {
                    fieldDrawerTargetType = fieldDrawerAttribute.Target;
                }
                else
                {
                    if (fieldDrawerType.BaseType != null)
                        fieldDrawerTargetType = fieldDrawerType.BaseType.GetGenericArguments().FirstOrDefault();
                }

                if (fieldDrawerTargetType == null)
                    continue;

                var fieldDrawerInstance = (FieldDrawer) Activator.CreateInstance(fieldDrawerType);
                _fieldDrawers.Add(fieldDrawerTargetType, fieldDrawerInstance);
            }
        }
    }
}