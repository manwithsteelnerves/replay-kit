using System;
using System.Collections;
using HardCodeLab.RockTomate.Core.Extensions;
using HardCodeLab.RockTomate.Editor.Controls;

namespace HardCodeLab.RockTomate.Editor
{
    /// <summary>
    /// Responsible for resolving field GUI
    /// </summary>
    public static class EditorDrawerResolver
    {
        public static FieldDrawer GetFieldDrawer(Type returnType)
        {
            if (returnType == null)
                return null;

            if (returnType.IsCollectionArrayType())
            {
                var collectionDrawer = EditorDrawerDefinitions.FieldDrawers[typeof(IEnumerable)];
                collectionDrawer.ReturnType = returnType;
                return collectionDrawer;
            }

            FieldDrawer fieldDrawer;
            if (EditorDrawerDefinitions.FieldDrawers.TryGetValue(returnType, out fieldDrawer))
                return fieldDrawer;

            return returnType.BaseType != null
                ? GetFieldDrawer(returnType.BaseType)
                : null;
        }

        /// <summary>
        /// Tries to find a step drawer for a step. If there is no custom step drawer, a default is used instead.
        /// </summary>
        /// <param name="stepType">Step type which will be inspected</param>
        /// <returns>Returns a step drawer.</returns>
        public static StepDrawer GetStepDrawer(Type stepType)
        {
            if (stepType == null)
                return null;

            StepDrawer stepDrawer;
            if (EditorDrawerDefinitions.StepDrawers.TryGetValue(stepType, out stepDrawer))
                return stepDrawer;

            return StepDrawer.Default;
        }
    }
}