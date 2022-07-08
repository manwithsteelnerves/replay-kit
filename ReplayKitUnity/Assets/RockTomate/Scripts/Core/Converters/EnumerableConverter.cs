using System;
using System.Linq;
using System.Collections;
using HardCodeLab.RockTomate.Core.Helpers;
using HardCodeLab.RockTomate.Core.Extensions;

namespace HardCodeLab.RockTomate.Core.Converters
{
    public static class EnumerableConverter
    {
        /// <summary>
        /// Tries to convert any enumerable collection to another collection.
        /// </summary>
        /// <param name="originalCollection">Original collection that needs to be converted.</param>
        /// <param name="targetType">Destination type to convert to.</param>
        /// <param name="convertedCollection">Converted collection.</param>
        /// <returns>Returns true if conversion was a success.</returns>
        public static bool TryConvertCollection(object originalCollection, Type targetType, out object convertedCollection)
        {
            var originalType = originalCollection.GetType();

            // If both collections are of same type then nothing needs to be done
            if (originalType == targetType)
            {
                convertedCollection = originalCollection;
                return true;
            }   

            // If one of the types is not a collection then exit
            if (!originalType.IsCollectionArrayType() || !targetType.IsCollectionArrayType())
            {
                convertedCollection = null;
                return false;
            }

            // cast items to array
            var enumerableCollection = (IEnumerable)originalCollection;
            var collection = enumerableCollection as object[] ?? enumerableCollection.Cast<object>().ToArray();

            var targetElementType = targetType.GetListItemType();

            // If target type is an Array
            if (targetType.IsArray)
            {
                var interList = (Array)Activator.CreateInstance(targetType, collection.Length);

                for (int i = 0; i < collection.Length; i++)
                {
                    // try converting an object
                    object value;
                    if (!TypeHelpers.TryConvertObject(collection[i], targetElementType, out value))
                        value = null;

                    interList.SetValue(value, i);
                }

                convertedCollection = interList;
                return true;
            }

            // If target type is a List or derives from IEnumerable
            if (targetType.IsGenericList() || typeof(IEnumerable).IsAssignableFrom(targetType))
            {
                var interList = targetElementType.CreateListOfType();

                for (int i = 0; i < collection.Length; i++)
                {
                    // try converting an object
                    object value;
                    if (!TypeHelpers.TryConvertObject(collection[i], targetElementType, out value))
                        value = null;

                    interList.Add(value);
                }

                convertedCollection = interList;
                return true;
            }
            convertedCollection = null;
            return false;
        }
    }
}