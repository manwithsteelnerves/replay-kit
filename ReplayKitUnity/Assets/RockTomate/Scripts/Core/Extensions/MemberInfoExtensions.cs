using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace HardCodeLab.RockTomate.Core.Extensions
{
    public static class MemberInfoExtensions
    {
        /// <summary>
        /// Gets the value contained in a given <see cref="MemberInfo"/>. Currently only <see cref="FieldInfo"/> and <see cref="PropertyInfo"/> is supported.
        /// </summary>
        /// <param name="member">The <see cref="MemberInfo"/> to get the value of.</param>
        /// <param name="obj">The instance to get the value from.</param>
        /// <returns>The value contained in the given <see cref="MemberInfo"/>.</returns>
        /// <exception cref="ArgumentException">Can't get the value of the given <see cref="MemberInfo"/> type.</exception>
        public static object GetMemberValue(this MemberInfo member, object obj)
        {
            if (member is FieldInfo)
            {
                return (member as FieldInfo).GetValue(obj);
            }
            else if (member is PropertyInfo)
            {
                return (member as PropertyInfo).GetGetMethod(true).Invoke(obj, null);
            }
            else
            {
                throw new ArgumentException(string.Format("Can't get the value of a {0}", member.GetType().Name));
            }
        }

        /// <summary>
        /// Sets the value of a given MemberInfo. Currently only <see cref="FieldInfo"/> and <see cref="PropertyInfo"/> is supported.
        /// </summary>
        /// <param name="member">The <see cref="MemberInfo"/> to set the value of.</param>
        /// <param name="obj">The object to set the value on.</param>
        /// <param name="value">The value to set.</param>
        /// <exception cref="ArgumentException">
        /// Property has no setter
        /// or
        /// Can't set the value of the given <see cref="MemberInfo"/> type.
        /// </exception>
        public static void SetMemberValue(this MemberInfo member, object obj, object value)
        {
            if (member is FieldInfo)
            {
                (member as FieldInfo).SetValue(obj, value);
            }
            else if (member is PropertyInfo)
            {
                var method = (member as PropertyInfo).GetSetMethod(true);

                if (method != null)
                {
                    method.Invoke(obj, new[] { value });
                }
                else
                {
                    throw new ArgumentException(string.Format("Property {0} has no setter", member.Name));
                }
            }
            else
            {
                throw new ArgumentException(string.Format("Can't set the value of a {0}", member.GetType().Name));
            }
        }

        /// <summary>
        /// Determines whether a specified member has an attribute of type. If it does then output that attribute.
        /// If you want to check if an attribute exists and want to access its properties, then this is more efficient as it does everything in one call.
        /// </summary>
        /// <param name="member">The member which will be checked.</param>
        /// <param name="output">Output of the attribute object if it exists</param>
        /// <returns>
        /// Returns true if a specified member has a given attribute
        /// </returns>
        public static bool TryGetAttribute<TAttribute>(this MemberInfo member, out TAttribute output)
        {
            var attributes = member.GetCustomAttributes(typeof(TAttribute), false);
            output = (TAttribute)attributes.FirstOrDefault();

            return attributes.Length > 0;
        }

        /// <summary>
        /// Returns an array of attributes of type
        /// </summary>
        /// <param name="member">Member from which to extract attributes from.</param>
        /// <typeparam name="TAttribute">Attribute type.</typeparam>
        /// <returns>An array of all attributes of requested type.</returns>
        public static IEnumerable<TAttribute> GetAttributes<TAttribute>(this MemberInfo member)
        {
            var attributes = member.GetCustomAttributes(typeof(TAttribute), false)
                .Cast<TAttribute>();

            return attributes;
        }
        
        /// <summary>
        /// Determines whether a specified member has an attribute of type
        /// </summary>
        /// <param name="member">The member which will be checked.</param>
        /// <returns>
        /// Returns true if a specified member has a given attribute
        /// </returns>
        public static bool HasAttribute<TAttribute>(this MemberInfo member)
        {
            return member.GetCustomAttributes(typeof(TAttribute), false).Length > 0; 
        }

        public static bool HasAttribute<TAttribute>(this ICustomAttributeProvider attr)
        {
            return attr.GetCustomAttributes(true).Any(x => x.GetType() == typeof(TAttribute));
        }
    }
}