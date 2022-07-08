using System;

namespace HardCodeLab.RockTomate.Core.Data
{
    /// <summary>
    /// A simplistic Tuple class which is used to carry a set of data together
    /// </summary>
    /// <typeparam name="T1">The type of the first item of tuple.</typeparam>
    /// <typeparam name="T2">The type of a second item of tuple.</typeparam>
    [Serializable]
    public class Tuple<T1, T2>
    {
        public T1 Item1;
        public T2 Item2;

        internal Tuple(T1 item1, T2 item2)
        {
            Item1 = item1;
            Item2 = item2;
        }
    }

    /// <summary>
    /// A static implementation of tuple for type interference
    /// </summary>
    public static class Tuple
    {
        public static Tuple<T1, T2> Create<T1, T2>()
        {
            return new Tuple<T1, T2>(default(T1), default(T2));
        }

        public static Tuple<T1, T2> Create<T1, T2>(T1 first, T2 second)
        {
            var tuple = new Tuple<T1, T2>(first, second);
            return tuple;
        }
    }
}