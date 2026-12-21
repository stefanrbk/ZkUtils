using System.Diagnostics.CodeAnalysis;

namespace ZkUtils.Collections;

// ReSharper disable once PossibleInterfaceMemberAmbiguity
/// <summary>
/// Represents a mutable key-to-value map.
/// </summary>
/// <typeparam name="TKey">The key type.</typeparam>
/// <typeparam name="TValue">The value type.</typeparam>
public interface IMap<TKey, TValue> : IReadOnlyMap<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>> where TValue : class?
{
    /// <summary>
    /// Gets or sets the value associated with a key.
    /// </summary>
    /// <param name="key">The key whose value is accessed.</param>
    /// <returns>The associated value, or <see langword="null"/> when the key is not present.</returns>
    [MaybeNull]
    new TValue this[TKey key] { get; set; }

    /// <summary>
    /// Gets a collection containing the keys in the map.
    /// </summary>
    new ICollection<TKey> Keys { get; }

    /// <summary>
    /// Gets a collection containing the values in the map.
    /// </summary>
    new ICollection<TValue> Values { get; }

    /// <summary>
    /// Adds or replaces a key-value pair.
    /// </summary>
    /// <param name="key">The key to add or update.</param>
    /// <param name="value">The value to associate with the key.</param>
    /// <returns>The previous value, or <see langword="null"/> if the key was not present.</returns>
    TValue? Add(TKey key, TValue value);

    /// <summary>
    /// Removes the value associated with a key.
    /// </summary>
    /// <param name="key">The key to remove.</param>
    /// <returns>The removed value, or <see langword="null"/> if the key was not present.</returns>
    TValue? Remove(TKey key);
}
