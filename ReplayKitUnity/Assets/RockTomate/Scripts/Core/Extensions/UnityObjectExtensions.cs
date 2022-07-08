using System;
using System.Reflection;
using UnityEditor;
using Object = UnityEngine.Object;

namespace HardCodeLab.RockTomate.Core.Extensions
{
    public static class UnityObjectExtensions
    {
        //Cached Value
        private static Func<int, bool> _isDirtyCallback;

        private static Func<int, bool> IsDirtyCallback
        {
            get
            {
                if (_isDirtyCallback == null)
                {
                    //Reflection
                    MethodInfo isDirtyMethod = typeof(EditorUtility).GetMethod("IsDirty", BindingFlags.NonPublic | BindingFlags.Static);
                    _isDirtyCallback = (Func<int, bool>)Delegate.CreateDelegate(typeof(Func<int, bool>), null, isDirtyMethod);
                }

                return _isDirtyCallback;
            }
        }

        public static bool IsDirty(this Object obj)
        {
            return IsDirtyCallback(obj.GetInstanceID());
        }
    }
}