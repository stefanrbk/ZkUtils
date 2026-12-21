using System.Numerics;

namespace ZkUtils;

public static partial class Extensions
{
    extension<T>(T value) where T : IComparisonOperators<T, T, bool>
    {
        public bool IsWithin(T min, T max) =>
            value >= min && value <= max;

        public bool IsWithinExclusiveMax(T min, T max) =>
            value >= min && value < max;

        public bool IsWithinExclusive(T min, T max) =>
            value >= min && value <= max;
    }

    extension<TIn>(TIn obj) where TIn : notnull
    {
        public TOut Let<TOut>(Func<TIn, TOut> func) =>
            func(obj);

        public void Let(Action<TIn> func) =>
            func(obj);
    }
}
