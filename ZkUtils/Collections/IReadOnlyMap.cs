namespace ZkUtils.Collections;

/// <summary>
/// Represents a read-only key-to-value map.
/// </summary>
/// <typeparam name="TKey">The key type.</typeparam>
/// <typeparam name="TValue">The value type.</typeparam>
public interface IReadOnlyMap<TKey, TValue> : IReadOnlyCollection<KeyValuePair<TKey, TValue>> where TValue : class?
{
    /// <summary>
    /// Determines whether the map contains the specified key.
    /// </summary>
    /// <param name="key">The key to locate.</param>
    /// <returns><see langword="true"/> if the key exists; otherwise, <see langword="false"/>.</returns>
    bool ContainsKey(TKey key);

    /// <summary>
    /// Gets the value associated with a key.
    /// </summary>
    /// <param name="key">The key whose value is retrieved.</param>
    /// <returns>The associated value, or <see langword="null"/> when the key is not present.</returns>
    TValue? this[TKey key] { get; }

    /// <summary>
    /// Gets a sequence containing the keys in the map.
    /// </summary>
    IEnumerable<TKey> Keys { get; }

    /// <summary>
    /// Gets a sequence containing the values in the map.
    /// </summary>
    IEnumerable<TValue> Values { get; }
}
