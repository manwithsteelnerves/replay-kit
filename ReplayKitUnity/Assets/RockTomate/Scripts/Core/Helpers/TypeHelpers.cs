using System;
using System.Collections;
using System.ComponentModel;
using HardCodeLab.RockTomate.Core.Converters;
using HardCodeLab.RockTomate.Core.Extensions;

namespace HardCodeLab.RockTomate.Core.Helpers
{
    public static class TypeHelpers
    {
        /// <summary>
        /// Tries to convert an object from one type to another.
        /// </summary>
        /// <param name="originalObject">Object to try to convert.</param>
        /// <param name="targetType">Type to convert the object to.</param>
        /// <param name="convertedObject">Converted object.</param>
        /// <returns>Returns true if conversion was a success.</returns>
        public static bool TryConvertObject(object originalObject, Type targetType, out object convertedObject)
        {
            // check if original object is not null before trying to run any conversions
            if (originalObject == null)
            {
                convertedObject = null;
                return true;
            }

            var originalObjectType = originalObject.GetType();
            var originalObjectConverter = TypeDescriptor.GetConverter(originalObjectType);

            // If original object can be assigned to an instance of the target type
            if (targetType.IsAssignableFrom(originalObjectType))
            {
                convertedObject = originalObject;
                return true;
            }

            var isTargetTypeCollection = targetType.IsCollectionArrayType();
            var isOriginalObjectTypeCollection = originalObjectType.IsCollectionArrayType();

            // If original object is not a collection
            if (!isOriginalObjectTypeCollection)
            {
                // check if original object is convertible to the target type directly
                if (originalObjectConverter.CanConvertTo(targetType))
                {
                    convertedObject = originalObjectConverter.ConvertTo(originalObject, targetType);
                    return true;
                }
            }

            var targetTypeConverter = TypeDescriptor.GetConverter(targetType);

            // If target type converter can convert from the original object type
            if (targetTypeConverter.CanConvertFrom(originalObjectType))
            {
                convertedObject = targetTypeConverter.ConvertFrom(originalObject);
                return true;
            }

            var listItemType = targetType.GetListItemType();

            // If both target and original object type are collections
            if (isTargetTypeCollection && isOriginalObjectTypeCollection)
            {
                if (EnumerableConverter.TryConvertCollection(originalObject, targetType, out convertedObject))
                    return true;

                convertedObject = null;
                return false;
            }

            // If target type is a collection of item types that are same as original object type
            if (isTargetTypeCollection)
            {
                object convertedItemObject;

                // try converting original object into list item type instead
                if (!TryConvertObject(originalObject, listItemType, out convertedItemObject))
                {
                    convertedObject = null;
                    return false;
                }

                // make an array item with a newly converted object in it
                var newList = listItemType.CreateListOfType();
                newList.Add(convertedItemObject);

                // try converting the new list into target collection type
                if (!TryConvertObject(newList, targetType, out convertedObject))
                {
                    return false;
                }

                return true;
            }

            // If original object type is a collection
            if (isOriginalObjectTypeCollection)
            {
                // get first item of the list
                var objectEnumerable = (IEnumerable)originalObject;
                var objectEnumerator = objectEnumerable.GetEnumerator();

                // check if IEnumerable has no items
                if (!objectEnumerator.MoveNext())
                {
                    // return default value as a converted object
                    convertedObject = targetType.MakeDefaultValue();
                    return true;
                }

                var firstItemObject = objectEnumerator.Current;

                // try converting the first item of the object into target type and return it
                if (TryConvertObject(firstItemObject, targetType, out convertedObject))
                {
                    return true;
                }
            }

            convertedObject = null;
            return false;
        }
    }
}