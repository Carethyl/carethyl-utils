// Description : Extension methods to do with Enums.
// Author : Carethyl

using System;

namespace Carethyl.Utils
{
    public static class EnumExtensions
    {
        /// <summary>
        /// Get next value of a defined enum.
        /// </summary>
        /// <typeparam name="T">Enum type</typeparam>
        /// <param name="_source">Source enum.</param>
        /// <returns>Next value as typed enum.</returns>
        public static T Next<T>(this T _source) where T : struct, Enum
        {
            // Get values of enum
            T[] values = (T[])Enum.GetValues(typeof(T));

            // Get source value as an an index
            int index = Array.IndexOf(values, _source);

            // Return next enum option in sequence
            return values[(index + 1) % values.Length];
        }

        /// <summary>
        /// Get previous value of a defined enum.
        /// </summary>
        /// <typeparam name="T">Enum type</typeparam>
        /// <param name="_source">Source enum.</param>
        /// <returns>Previous value as typed enum.</returns>
        public static T Previous<T>(this T _source) where T : struct, Enum
        {
            // Get values of enum
            T[] values = (T[])Enum.GetValues(typeof(T));

            // Get source value as an an index
            int index = Array.IndexOf(values, _source);

            // Return previous enum option in sequence
            return values[(index - 1 + values.Length) % values.Length];
        }

        /// <summary>
        /// Create an cached array of an enums types.
        /// </summary>
        /// <typeparam name="T">Enum type.</typeparam>
        static class Cache<T> where T : struct, Enum
        {
            public static readonly T[] Values = (T[])Enum.GetValues(typeof(T));
        }

        /// <summary>
        /// Get values of enum as an array.
        /// </summary>
        /// <typeparam name="T">Enum type.</typeparam>
        /// <returns>Array of enum values</returns>
        public static T[] GetValues<T>() where T : struct, Enum => Cache<T>.Values;

        /// <summary>
        /// Foreach value of an enum, perform the same action.
        /// </summary>
        /// <typeparam name="T">Enum type.</typeparam>
        /// <param name="_action">Action to perform.</param>
        public static void ForEach<T>(Action<T> _action) where T : struct, Enum
        {
            // NRE
            if (_action == null) return;
            
            // Foreach implementation
            foreach (T value in Cache<T>.Values) _action(value);
        }
    }
}