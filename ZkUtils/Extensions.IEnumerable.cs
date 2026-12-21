namespace ZkUtils;

public static partial class Extensions
{
    extension<T>(IEnumerable<T> e)
    {
        /// <summary>
        /// Executes an action for each item in the sequence.
        /// </summary>
        /// <param name="action">The action to execute for each item.</param>
        public void ForEach(Action<T> action)
        {
            foreach (var i in e)
                action(i);
        }

        /// <summary>
        /// Executes an action for each item and its zero-based index in the sequence.
        /// </summary>
        /// <param name="action">The action to execute. The first argument is the item index and the second is the item.</param>
        public void ForEach(Action<int, T> action)
        {
            foreach (var (idx, item) in e.Index())
                action(idx, item);
        }

        /// <summary>
        /// Returns the items in the sequence except for the specified item.
        /// </summary>
        /// <param name="omittedItem">The item to omit.</param>
        /// <returns>A sequence that excludes <paramref name="omittedItem"/>.</returns>
        public IEnumerable<T> Except(T omittedItem) =>
            e.Where(item => !item?.Equals(omittedItem) ?? omittedItem is not null);

        /// <summary>
        /// Pairs items from this sequence with items from another sequence in enumeration order.
        /// </summary>
        /// <typeparam name="TOther">The type of items in the other sequence.</typeparam>
        /// <param name="other">The sequence to pair with this sequence.</param>
        /// <returns>Pairs containing items up to the length of the shorter sequence.</returns>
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
        /// <summary>
        /// Returns the non-null items from the sequence.
        /// </summary>
        /// <returns>A sequence containing only non-null items.</returns>
        public IEnumerable<T> ExceptNulls() =>
            e.OfType<T>();
    }
}
