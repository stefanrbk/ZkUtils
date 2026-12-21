using System.Collections;
using System.Diagnostics.CodeAnalysis;

namespace ZkUtils.Collections;

/// <summary>
/// Provides a dictionary-backed implementation of a key-to-value map.
/// </summary>
/// <typeparam name="TKey">The key type.</typeparam>
/// <typeparam name="TValue">The value type.</typeparam>
public class Map<TKey, TValue> : IMap<TKey, TValue> where TKey : notnull where TValue : class?
{
    private readonly Dictionary<TKey, TValue> _dict;

    /// <summary>
    /// Initializes an empty map using the default key comparer.
    /// </summary>
    public Map() =>
        _dict = [];

    /// <summary>
    /// Initializes a map containing the entries from an existing dictionary.
    /// </summary>
    /// <param name="dictionary">The dictionary whose entries are copied.</param>
    public Map(IDictionary<TKey, TValue> dictionary) =>
        _dict = new(dictionary);

    /// <summary>
    /// Initializes a map containing entries from a collection.
    /// </summary>
    /// <param name="collection">The key-value pairs to copy.</param>
    public Map(IEnumerable<KeyValuePair<TKey, TValue>> collection) =>
        _dict = new(collection);

    /// <summary>
    /// Initializes an empty map using the specified key comparer.
    /// </summary>
    /// <param name="comparer">The comparer to use for keys, or <see langword="null"/> to use the default comparer.</param>
    public Map(IEqualityComparer<TKey>? comparer) =>
        _dict = new(comparer);

    /// <summary>
    /// Initializes an empty map with the specified initial capacity.
    /// </summary>
    /// <param name="capacity">The initial number of entries the map can contain.</param>
    public Map(int capacity) =>
        _dict = new(capacity);

    /// <summary>
    /// Initializes a map containing dictionary entries and using the specified key comparer.
    /// </summary>
    /// <param name="dictionary">The dictionary whose entries are copied.</param>
    /// <param name="comparer">The comparer to use for keys, or <see langword="null"/> to use the default comparer.</param>
    public Map(IDictionary<TKey, TValue> dictionary, IEqualityComparer<TKey>? comparer) =>
        _dict = new(dictionary, comparer);

    /// <summary>
    /// Initializes a map containing collection entries and using the specified key comparer.
    /// </summary>
    /// <param name="collection">The key-value pairs to copy.</param>
    /// <param name="comparer">The comparer to use for keys, or <see langword="null"/> to use the default comparer.</param>
    public Map(IEnumerable<KeyValuePair<TKey, TValue>> collection, IEqualityComparer<TKey>? comparer) =>
        _dict = new(collection, comparer);

    /// <summary>
    /// Initializes an empty map with the specified capacity and key comparer.
    /// </summary>
    /// <param name="capacity">The initial number of entries the map can contain.</param>
    /// <param name="comparer">The comparer to use for keys, or <see langword="null"/> to use the default comparer.</param>
    public Map(int capacity, IEqualityComparer<TKey>? comparer) =>
        _dict = new(capacity, comparer);

    /// <summary>
    /// Gets the number of entries in the map.
    /// </summary>
    public int Count =>
                _dict.Count;

    /// <summary>
    /// Gets or sets the value associated with a key.
    /// </summary>
    /// <param name="key">The key whose value is accessed.</param>
    /// <returns>The associated value, or <see langword="null"/> when the key is not present.</returns>
    [MaybeNull]
    public TValue this[TKey key]
    {
        get => _dict.GetValueOrDefault(key);
        set => _dict[key] = value;
    }

    /// <summary>
    /// Gets a collection containing the keys in the map.
    /// </summary>
    public Dictionary<TKey, TValue>.KeyCollection Keys =>
        _dict.Keys;

    /// <summary>
    /// Gets a collection containing the values in the map.
    /// </summary>
    public Dictionary<TKey, TValue>.ValueCollection Values =>
        _dict.Values;

    /// <summary>
    /// Adds or replaces a key-value pair.
    /// </summary>
    /// <param name="key">The key to add or update.</param>
    /// <param name="value">The value to associate with the key.</param>
    /// <returns>The previous value, or <see langword="null"/> if the key was not present.</returns>
    public TValue? Add(TKey key, TValue value)
    {
        var result = this[key];
        this[key] = value;
        return result;
    }

    /// <summary>
    /// Removes the value associated with a key.
    /// </summary>
    /// <param name="key">The key to remove.</param>
    /// <returns>The removed value, or <see langword="null"/> if the key was not present.</returns>
    public TValue? Remove(TKey key)
    {
        var result = this[key];
        _dict.Remove(key);
        return result;
    }

    /// <summary>
    /// Determines whether the map contains the specified key.
    /// </summary>
    /// <param name="key">The key to locate.</param>
    /// <returns><see langword="true"/> if the key exists; otherwise, <see langword="false"/>.</returns>
    public bool ContainsKey(TKey key) =>
        _dict.ContainsKey(key);

    /// <summary>
    /// Removes all entries from the map.
    /// </summary>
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
