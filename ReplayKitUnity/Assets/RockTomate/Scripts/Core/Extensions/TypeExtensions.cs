using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;

namespace HardCodeLab.RockTomate.Core.Extensions
{
    public static class TypeExtensions
    {
        /// <summary>
        /// Determines whether a given type is an array, list or a collection.
        /// </summary>
        /// <param name="type">The type that will be checked.</param>
        /// <returns>
        /// Returns true if a given type is either an array, list or a collectible.
        /// </returns>
        public static bool IsCollectionArrayType(this Type type)
        {
            if (type.IsArray)
                return true;

            if (type == typeof(IEnumerable))
                return true;

            if (type == typeof(IList))
                return true;

            if (type == typeof(ICollection<>))
                return true;

            if (!type.IsGenericType)
                return false;

            return true;
        }

        /// <summary>
        /// Checks whether a given type is a List.
        /// </summary>
        /// <param name="type">Type to check against.</param>
        /// <returns>Returns true if the type is a List.</returns>
        public static bool IsGenericList(this Type type)
        {
            return type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>);
        }

        /// <summary>
        /// Creates a List which holds a specific Type of object.
        /// </summary>
        /// <param name="type">Type of items the list will contain.</param>
        /// <returns>Returns an object representing a list.</returns>
        public static IList CreateListOfType(this Type type)
        {
            var listType = typeof(List<>);
            var constructedListType = listType.MakeGenericType(type);

            return (IList) Activator.CreateInstance(constructedListType);
        }

        /// <summary>
        /// Gets a default value for this type.
        /// </summary>
        /// <param name="type">Type for which default value will be created.</param>
        /// <returns>Returns instance of a type representing a default value.</returns>
        public static object MakeDefaultValue(this Type type)
        {
            if (type == typeof(string))
                return string.Empty;

            if (type.IsArray && type.HasElementType)
                return Array.CreateInstance(type.GetElementType(), 0);

            if (type == typeof(IEnumerable))
                return new object[0];

            return Activator.CreateInstance(type);
        }

        /// <summary>
        /// Gets an element type of a collection, list or array.
        /// </summary>
        /// <param name="type">The type of a collection.</param>
        /// <returns>Type of the item of a list.</returns>
        public static Type GetListItemType(this Type type)
        {
            if (type.IsGenericType && typeof(IEnumerable).IsAssignableFrom(type))
                return type.GetGenericArguments()[0];

            if (type.HasElementType)
                return type.GetElementType();

            return typeof(object);
        }

        /// <summary>
        /// Gets all types that derive from a given type.
        /// </summary>
        /// <param name="baseType">Base type which subclasses will be collected.</param>
        /// <param name="conditions">Additional conditions that sub-classes must fulfill.</param>
        /// <param name="ignoredAssemblies">Array of names of assemblies that will be ignored.</param>
        /// <returns>Returns a list of types deriving off the base type.</returns>
        public static List<Type> GetDerivedFrom(this Type baseType, Func<Type, bool> conditions = null, string[] ignoredAssemblies = null)
        {
            var derivedTypes = new List<Type>();
            var assemblies = AppDomain.CurrentDomain.GetAssemblies();

            foreach (var assembly in assemblies)
            {
                // skip ignored assemblies (if any)
                if (ignoredAssemblies != null && ignoredAssemblies.Any(n => assembly.FullName.Contains(n)))
                    continue;

                foreach (var assemblyType in assembly.GetTypes())
                {
                    // skip assemblies that are not a sub-class of the base type
                    if (!assemblyType.IsSubclassOf(baseType))
                        continue;

                    // skip this type if it fails additional conditions (if any)
                    if (conditions != null && !conditions(assemblyType))
                        continue;
                    
                    derivedTypes.Add(assemblyType);
                }
            }

            return derivedTypes;
        }
    }
}