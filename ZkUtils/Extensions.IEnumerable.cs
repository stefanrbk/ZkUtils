namespace ZkUtils;

public static partial class Extensions
{
    extension<T>(IEnumerable<T> e)
    {
        public void ForEach(Action<T> action)
        {
            foreach (var i in e)
                action(i);
        }

        public void ForEach(Action<int, T> action)
        {
            foreach (var (idx, item) in e.Index())
                action(idx, item);
        }

        public IEnumerable<T> Except(T omittedItem) =>
            e.Where(item => !item?.Equals(omittedItem) ?? omittedItem is not null);

        public IEnumerable<(T, TOther)> PairWith<TOther>(IEnumerable<TOther> other)
        {
            using var first = e.GetEnumerator();
            using var second = other.GetEnumerator();

            while (true)
            {
                if (!first.MoveNext() || !second.MoveNext())
                    yield break;
                yield return (first.Current, second.Current);
            }
        }
    }

    extension<T>(IEnumerable<T?> e)
    {
        public IEnumerable<T> ExceptNulls() =>
            e.OfType<T>();
    }
}
