namespace ZkUtils;

public static partial class Extensions
{
    extension<T>(ICollection<T> c)
    {
        public void RemoveAll(IEnumerable<T> e) =>
            e.ForEach(i => c.Remove(i));
    }
}
