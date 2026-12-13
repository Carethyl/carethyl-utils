// Description : Extension methods to do with Enums.
// Author : Kieran Bishop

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
    }
}