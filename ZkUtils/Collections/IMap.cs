using System.Diagnostics.CodeAnalysis;

namespace ZkUtils.Collections;

// ReSharper disable once PossibleInterfaceMemberAmbiguity
public interface IMap<TKey, TValue> : IReadOnlyMap<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>> where TValue : class?
{
    [MaybeNull]
    new TValue this[TKey key] { get; set; }

    new ICollection<TKey> Keys { get; }
    new ICollection<TValue> Values { get; }

    TValue? Add(TKey key, TValue value);
    TValue? Remove(TKey key);
}
