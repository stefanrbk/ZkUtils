namespace ZkUtils;

public static partial class Extensions
{
    extension<T>(IReadOnlyList<T> list)
    {
        /// <summary>
        /// Finds the zero-based index of the first occurrence of a value.
        /// </summary>
        /// <param name="value">The value to locate.</param>
        /// <returns>The first matching index, or -1 if the value is not found.</returns>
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