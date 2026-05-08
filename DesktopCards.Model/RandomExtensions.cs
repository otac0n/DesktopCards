namespace DesktopCards.Model
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    /// <summary>
    /// Provides extension methods for instance of the <see cref="Random"/> class.
    /// </summary>
    public static class RandomExtensions
    {
        /// <summary>
        /// Returns a random floating point number with the specified normal distribution.
        /// </summary>
        /// <param name="instance">An underlying <see cref="Random"/> instance to use for generation of values.</param>
        /// <param name="mean">The mean value of the distribution.</param>
        /// <param name="variance">The variance of the distribution.</param>
        /// <returns>A double precision floating point number from the specified normal distribution.</returns>
        public static double NextDoubleNormal(this Random instance, double mean, double variance)
        {
            var value = instance.NextDoubleNormal();
            return value * variance + mean;
        }

        /// <summary>
        /// Returns a random floating point number with a standard normal distribution.
        /// </summary>
        /// <param name="instance">An underlying <see cref="Random"/> instance to use for generation of values.</param>
        /// <returns>A double precision floating point number from the standard normal distribution.</returns>
        public static double NextDoubleNormal(this Random instance)
        {
            double u1, u2;
            do
            {
                u1 = instance.NextDouble();
                u2 = instance.NextDouble();
            }
            while (u1 <= double.Epsilon);

            return Math.Sqrt(-2 * Math.Log(u1)) * Math.Cos(2 * Math.PI * u2);
        }

        /// <summary>
        /// Shuffles a collection.
        /// </summary>
        /// <typeparam name="T">The type of elements in the collection.</typeparam>
        /// <param name="source">The items to shuffle.</param>
        /// <param name="instance">An instance of <see cref="Random"/> to use.</param>
        /// <returns>A new list containing the original items in a new order.</returns>
        public static List<T> Shuffle<T>(this IEnumerable<T> source, Random? instance = null)
        {
            ArgumentNullException.ThrowIfNull(source);

            var copy = source.ToList();
            copy.ShuffleInPlace(instance);
            return copy;
        }

        /// <summary>
        /// Shuffles a collection in place.
        /// </summary>
        /// <typeparam name="T">The type of elements in the collection.</typeparam>
        /// <param name="source">The items to shuffle.</param>
        /// <param name="instance">An instance of <see cref="Random"/> to use.</param>
        public static void ShuffleInPlace<T>(this IList<T> source, Random? instance = null)
        {
            ArgumentNullException.ThrowIfNull(source);
            instance ??= Random.Shared;

            for (var i = source.Count - 1; i >= 1; i--)
            {
                var j = instance.Next(i + 1);
                (source[i], source[j]) = (source[j], source[i]);
            }
        }
    }
}
