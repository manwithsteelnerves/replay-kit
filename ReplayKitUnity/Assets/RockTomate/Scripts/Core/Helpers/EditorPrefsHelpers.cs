using UnityEditor;

namespace HardCodeLab.RockTomate.Core.Extensions
{
    public static class EditorPrefsHelpers
    {
        public static void SetValue<TValue>(string key, TValue value)
        {
            var valType = typeof(TValue);

            if (valType == typeof(string))
            {
                var newValue = (string)(object)value;
                EditorPrefs.SetString(key, newValue);
            }
            else if (valType == typeof(bool))
            {
                var newValue = (bool)(object)value;
                EditorPrefs.SetBool(key, newValue);
            }
            else if (valType == typeof(int))
            {
                var newValue = (int)(object)value;
                EditorPrefs.SetInt(key, newValue);
            }
            else if (valType == typeof(float))
            {
                var newValue = (float)(object)value;
                EditorPrefs.SetFloat(key, newValue);
            }
        }

        public static TValue GetValue<TValue>(string key)
        {
            var result = default(TValue);
            var valType = typeof(TValue);

            if (valType == typeof(string))
            {
                result = (TValue)(object)EditorPrefs.GetString(key, string.Empty);
            }
            else if (valType == typeof(bool))
            {
                result = (TValue)(object)EditorPrefs.GetBool(key, false);
            }
            else if (valType == typeof(int))
            {
                result = (TValue)(object)EditorPrefs.GetInt(key, 0);
            }
            else if (valType == typeof(float))
            {
                result = (TValue)(object)EditorPrefs.GetFloat(key, 0f);
            }

            return result;
        }
    }
}