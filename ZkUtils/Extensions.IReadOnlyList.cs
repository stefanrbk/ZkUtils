namespace ZkUtils;

public static partial class Extensions
{
    extension<T>(IReadOnlyList<T> list)
    {
        public int IndexOf(T value)
        {
            for (var i = 0; i < list.Count; i++)
            {
                var item = list[i];
                if (item?.Equals(value) ?? (item is null && value is null))
                    return i;
            }

            return -1;
        }
    }
}