namespace ZkUtils;

public static partial class Extensions
{
    extension<T>(IList<T> list)
    {
        public void RemoveAt(Index idx) =>
            list.RemoveAt(idx.GetOffset(list.Count));

        public void RemoveAt(Range range)
        {
            var (start, len) = range.GetOffsetAndLength(list.Count);
            for (var i = 0; i < len; i++)
                list.RemoveAt(start);
        }

        public void RemoveLast() =>
            list.RemoveAt(^1);
    }
}