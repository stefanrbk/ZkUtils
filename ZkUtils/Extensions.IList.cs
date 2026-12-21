namespace ZkUtils;

public static partial class Extensions
{
    extension<T>(IList<T> list)
    {
        /// <summary>
        /// Removes the item at the specified index.
        /// </summary>
        /// <param name="idx">The index of the item to remove.</param>
        public void RemoveAt(Index idx) =>
            list.RemoveAt(idx.GetOffset(list.Count));

        /// <summary>
        /// Removes all items in the specified range.
        /// </summary>
        /// <param name="range">The range of items to remove.</param>
        public void RemoveAt(Range range)
        {
            var (start, len) = range.GetOffsetAndLength(list.Count);
            for (var i = 0; i < len; i++)
                list.RemoveAt(start);
        }

        /// <summary>
        /// Removes the last item from the list.
        /// </summary>
        public void RemoveLast() =>
            list.RemoveAt(^1);
    }
}