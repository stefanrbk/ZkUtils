using System.Collections;

namespace ZkUtils.Collections;

/// <summary>
/// Represents a dictionary that returns a default value when a key is not present.
/// </summary>
/// <remarks>
/// Looking up a missing key does not add it to the dictionary.
/// </remarks>
/// <typeparam name="TKey">The key type.</typeparam>
/// <typeparam name="TValue">The value type.</typeparam>
public class DefaultDictionary<TKey, TValue> : IDictionary<TKey, TValue>, IReadOnlyDictionary<TKey, TValue>  where TKey : notnull where TValue : notnull
{
    private readonly Dictionary<TKey, TValue> _dict;
    private readonly TValue _default;

    /// <summary>
    /// Initializes an empty dictionary using the default value and key comparer.
    /// </summary>
    /// <param name="defaultValue">The value returned for missing keys.</param>
    public DefaultDictionary(TValue defaultValue) {
        _dict = new();
        _default = defaultValue;
    }

    /// <summary>
    /// Initializes a dictionary containing entries copied from another dictionary.
    /// </summary>
    /// <param name="defaultValue">The value returned for missing keys.</param>
    /// <param name="dictionary">The dictionary whose entries are copied.</param>
    public DefaultDictionary(TValue defaultValue, IDictionary<TKey, TValue> dictionary) {
        _dict = new(dictionary);
                _default = defaultValue;
    }

    /// <summary>
    /// Initializes a dictionary containing entries copied from a collection.
    /// </summary>
    /// <param name="defaultValue">The value returned for missing keys.</param>
    /// <param name="collection">The key-value pairs to copy.</param>
    public DefaultDictionary(TValue defaultValue, IEnumerable<KeyValuePair<TKey,TValue>> collection) {
        _dict = new(collection);
                _default = defaultValue;
        }

    /// <summary>
    /// Initializes an empty dictionary using the specified default value and key comparer.
    /// </summary>
    /// <param name="defaultValue">The value returned for missing keys.</param>
    /// <param name="comparer">The comparer to use for keys, or <see langword="null"/> to use the default comparer.</param>
    public DefaultDictionary(TValue defaultValue, IEqualityComparer<TKey>? comparer) {
        _dict = new(comparer);
                _default = defaultValue;
        }

    /// <summary>
    /// Initializes an empty dictionary with the specified default value and initial capacity.
    /// </summary>
    /// <param name="defaultValue">The value returned for missing keys.</param>
    /// <param name="capacity">The initial number of entries the dictionary can contain.</param>
    public DefaultDictionary(TValue defaultValue, int capacity) {
        _dict = new(capacity);
                _default = defaultValue;
        }

    /// <summary>
    /// Initializes a dictionary containing copied entries and using the specified key comparer.
    /// </summary>
    /// <param name="defaultValue">The value returned for missing keys.</param>
    /// <param name="dictionary">The dictionary whose entries are copied.</param>
    /// <param name="comparer">The comparer to use for keys, or <see langword="null"/> to use the default comparer.</param>
    public DefaultDictionary(TValue defaultValue, IDictionary<TKey, TValue> dictionary, IEqualityComparer<TKey>? comparer) {
        _dict = new(dictionary, comparer);
                _default = defaultValue;
        }

    /// <summary>
    /// Initializes a dictionary containing copied collection entries and using the specified key comparer.
    /// </summary>
    /// <param name="defaultValue">The value returned for missing keys.</param>
    /// <param name="collection">The key-value pairs to copy.</param>
    /// <param name="comparer">The comparer to use for keys, or <see langword="null"/> to use the default comparer.</param>
    public DefaultDictionary(TValue defaultValue, IEnumerable<KeyValuePair<TKey,TValue>> collection, IEqualityComparer<TKey>? comparer) {
        _dict = new(collection, comparer);
                _default = defaultValue;
        }

    /// <summary>
    /// Initializes an empty dictionary with the specified default value, capacity, and key comparer.
    /// </summary>
    /// <param name="defaultValue">The value returned for missing keys.</param>
    /// <param name="capacity">The initial number of entries the dictionary can contain.</param>
    /// <param name="comparer">The comparer to use for keys, or <see langword="null"/> to use the default comparer.</param>
    public DefaultDictionary(TValue defaultValue, int capacity, IEqualityComparer<TKey>? comparer) {
        _dict = new(capacity, comparer);
                _default = defaultValue;
        }

    /// <summary>
    /// Gets the number of entries in the dictionary.
    /// </summary>
    public int Count =>
        _dict.Count;

    /// <summary>
    /// Gets or sets the value associated with a key.
    /// </summary>
    /// <param name="key">The key whose value is accessed.</param>
    /// <returns>The associated value, or the default value if the key is not present.</returns>
    public TValue this[TKey key] {
        get => _dict.GetValueOrDefault(key, _default);
        set => _dict[key] = value;
    }

    /// <summary>
    /// Gets a collection containing the keys in the dictionary.
    /// </summary>
    public Dictionary<TKey, TValue>.KeyCollection Keys =>
        _dict.Keys;

    /// <summary>
    /// Gets a collection containing the values in the dictionary.
    /// </summary>
    public Dictionary<TKey, TValue>.ValueCollection Values =>
        _dict.Values;

    /// <summary>
    /// Adds a key and value to the dictionary.
    /// </summary>
    /// <param name="key">The key to add.</param>
    /// <param name="value">The value to associate with the key.</param>
    public void Add(TKey key, TValue value) =>
        _dict.Add(key, value);

    /// <summary>
    /// Removes the entry with the specified key.
    /// </summary>
    /// <param name="key">The key to remove.</param>
    /// <returns><see langword="true"/> if the key was found and removed; otherwise, <see langword="false"/>.</returns>
    public bool Remove(TKey key) =>
        _dict.Remove(key);

    /// <summary>
    /// Gets the value associated with the specified key.
    /// </summary>
    /// <param name="key">The key to locate.</param>
    /// <param name="value">The associated value, or the default value if the key is not present.</param>
    /// <returns><see langword="true"/> if the key exists; otherwise, <see langword="false"/>.</returns>
    public bool TryGetValue(TKey key, out TValue value) {
        if (_dict.TryGetValue(key, out var rawValue)) {
            value = rawValue;
            return true;
        }
        value = _default;
        return false;
    }

    /// <summary>
    /// Determines whether the dictionary contains the specified key.
    /// </summary>
    /// <param name="key">The key to locate.</param>
    /// <returns><see langword="true"/> if the key exists; otherwise, <see langword="false"/>.</returns>
    public bool ContainsKey(TKey key) =>
        _dict.ContainsKey(key);

    /// <summary>
    /// Removes all entries from the dictionary.
    /// </summary>
    public void Clear() =>
        _dict.Clear();

    void ICollection<KeyValuePair<TKey, TValue>>.Add(KeyValuePair<TKey, TValue> item) =>
        ((ICollection<KeyValuePair<TKey, TValue>>)_dict).Add(item);

    bool ICollection<KeyValuePair<TKey, TValue>>.Contains(KeyValuePair<TKey, TValue> item) =>
        ((ICollection<KeyValuePair<TKey, TValue>>)_dict).Contains(item);

    void ICollection<KeyValuePair<TKey, TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int index) =>
        ((ICollection<KeyValuePair<TKey, TValue>>)_dict).CopyTo(array, index);

    bool ICollection<KeyValuePair<TKey, TValue>>.Remove(KeyValuePair<TKey, TValue> item) =>
        ((ICollection<KeyValuePair<TKey, TValue>>)_dict).Remove(item);

    bool ICollection<KeyValuePair<TKey, TValue>>.IsReadOnly => false;

    IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<TKey, TValue>>.GetEnumerator() =>
        ((IEnumerable<KeyValuePair<TKey, TValue>>)_dict).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() =>
        ((IEnumerable)_dict).GetEnumerator();

    ICollection<TKey> IDictionary<TKey, TValue>.Keys =>
        Keys;

    IEnumerable<TKey> IReadOnlyDictionary<TKey, TValue>.Keys =>
        Keys;

    ICollection<TValue> IDictionary<TKey, TValue>.Values =>
        Values;

    IEnumerable<TValue> IReadOnlyDictionary<TKey, TValue>.Values =>
        Values;
}