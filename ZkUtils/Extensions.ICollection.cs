namespace ZkUtils;

public static partial class Extensions
{
    extension<T>(ICollection<T> c)
    {
        /// <summary>
        /// Removes every item in <paramref name="e"/> that is present in the collection.
        /// </summary>
        /// <param name="e">The items to remove.</param>
        public void RemoveAll(IEnumerable<T> e) =>
            e.ForEach(i => c.Remove(i));
    }
}
