using System;
using System.Collections.Generic;

namespace HardCodeLab.RockTomate.Core.Comparers
{
    /// <inheritdoc />
    /// <summary>
    /// Used to check not only the equality of Types but also determine if one type is derives from another.
    /// </summary>
    /// <seealso cref="!:System.Collections.Generic.IEqualityComparer{System.Type}" />
    public class MacroTypeComparer : IEqualityComparer<Type>
    {
        public bool Equals(Type x, Type y)
        {
            if (x == y)
                return true;

            if (x == null || y == null)
                return true;

            if (x.IsSubclassOf(y) || y.IsSubclassOf(x))
                return true;

            return false;
        }

        public int GetHashCode(Type obj)
        {
            return 1;
        }
    }
}