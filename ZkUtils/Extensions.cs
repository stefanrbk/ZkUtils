using System.Numerics;

namespace ZkUtils;

public static partial class Extensions
{
    extension<T>(T value) where T : IComparisonOperators<T, T, bool>
    {
        /// <summary>
        /// Determines whether the value is within the inclusive minimum and maximum bounds.
        /// </summary>
        /// <param name="min">The inclusive minimum bound.</param>
        /// <param name="max">The inclusive maximum bound.</param>
        /// <returns><see langword="true"/> if the value is within the bounds; otherwise, <see langword="false"/>.</returns>
        public bool IsWithin(T min, T max) =>
            value >= min && value <= max;

        /// <summary>
        /// Determines whether the value is within the inclusive minimum and exclusive maximum bounds.
        /// </summary>
        /// <param name="min">The inclusive minimum bound.</param>
        /// <param name="max">The exclusive maximum bound.</param>
        /// <returns><see langword="true"/> if the value is within the bounds; otherwise, <see langword="false"/>.</returns>
        public bool IsWithinExclusiveMax(T min, T max) =>
            value >= min && value < max;

        /// <summary>
        /// Determines whether the value is within the exclusive minimum and maximum bounds.
        /// </summary>
        /// <param name="min">The exclusive minimum bound.</param>
        /// <param name="max">The exclusive maximum bound.</param>
        /// <returns><see langword="true"/> if the value is within the bounds; otherwise, <see langword="false"/>.</returns>
        public bool IsWithinExclusive(T min, T max) =>
            value > min && value < max;
    }

    extension<TIn>(TIn obj) where TIn : notnull
    {
        /// <summary>
        /// Applies a function to the value and returns the function result.
        /// </summary>
        /// <typeparam name="TOut">The result type.</typeparam>
        /// <param name="func">The function to apply.</param>
        /// <returns>The result of <paramref name="func"/>.</returns>
        public TOut Let<TOut>(Func<TIn, TOut> func) =>
            func(obj);

        /// <summary>
        /// Applies an action to the value.
        /// </summary>
        /// <param name="func">The action to apply.</param>
        public void Let(Action<TIn> func) =>
            func(obj);
    }
}
