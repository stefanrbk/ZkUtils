using System.Collections;
using System.Diagnostics.CodeAnalysis;

namespace ZkUtils.Collections;

public class Map<TKey, TValue> : IMap<TKey, TValue> where TKey : notnull where TValue : class?
{
    private readonly Dictionary<TKey, TValue> _dict;

    public Map() =>
        _dict = [];

    public Map(IDictionary<TKey, TValue> dictionary) =>
        _dict = [with(dictionary)];

    public Map(IEnumerable<KeyValuePair<TKey, TValue>> collection) =>
        _dict = [with(collection)];

    public Map(IEqualityComparer<TKey>? comparer) =>
        _dict = [with(comparer)];

    public Map(int capacity) =>
        _dict = [with(capacity)];

    public Map(IDictionary<TKey, TValue> dictionary, IEqualityComparer<TKey>? comparer) =>
        _dict = [with(dictionary, comparer)];

    public Map(IEnumerable<KeyValuePair<TKey, TValue>> collection, IEqualityComparer<TKey>? comparer) =>
        _dict = [with(collection, comparer)];

    public Map(int capacity, IEqualityComparer<TKey>? comparer) =>
        _dict = [with(capacity, comparer)];
    public int Count =>
                _dict.Count;

    [MaybeNull]
    public TValue this[TKey key]
    {
        get => _dict.GetValueOrDefault(key);
        set => _dict[key] = value;
    }

    public Dictionary<TKey, TValue>.KeyCollection Keys =>
        _dict.Keys;

    public Dictionary<TKey, TValue>.ValueCollection Values =>
        _dict.Values;

    public TValue? Add(TKey key, TValue value)
    {
        var result = this[key];
        this[key] = value;
        return result;
    }

    public TValue? Remove(TKey key)
    {
        var result = this[key];
        _dict.Remove(key);
        return result;
    }

    public bool ContainsKey(TKey key) =>
        _dict.ContainsKey(key);

    public void Clear() =>
        _dict.Clear();

    void ICollection<KeyValuePair<TKey, TValue>>.Add(KeyValuePair<TKey, TValue> item) =>
        _dict.Add(item.Key, item.Value);

    bool ICollection<KeyValuePair<TKey, TValue>>.Contains(KeyValuePair<TKey, TValue> item) =>
        _dict.Contains(item);

    void ICollection<KeyValuePair<TKey, TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex) =>
        ((ICollection<KeyValuePair<TKey, TValue>>)_dict).CopyTo(array, arrayIndex);

    bool ICollection<KeyValuePair<TKey, TValue>>.Remove(KeyValuePair<TKey, TValue> item) =>
        ((ICollection<KeyValuePair<TKey, TValue>>)_dict).Remove(item);

    bool ICollection<KeyValuePair<TKey, TValue>>.IsReadOnly =>
        ((ICollection<KeyValuePair<TKey, TValue>>)_dict).IsReadOnly;

    IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<TKey, TValue>>.GetEnumerator() =>
        _dict.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() =>
        _dict.GetEnumerator();

    ICollection<TKey> IMap<TKey, TValue>.Keys =>
        _dict.Keys;

    IEnumerable<TKey> IReadOnlyMap<TKey, TValue>.Keys =>
        _dict.Keys;

    ICollection<TValue> IMap<TKey, TValue>.Values =>
        _dict.Values;

    IEnumerable<TValue> IReadOnlyMap<TKey, TValue>.Values =>
        _dict.Values;
}
