namespace ZkUtils.Collections;

public interface IReadOnlyMap<TKey, TValue> : IReadOnlyCollection<KeyValuePair<TKey, TValue>> where TValue : class?
{
    bool ContainsKey(TKey key);

    TValue? this[TKey key] { get; }
    IEnumerable<TKey> Keys { get; }
    IEnumerable<TValue> Values { get; }
}
