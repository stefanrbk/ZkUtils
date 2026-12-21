# ZkUtils

ZkUtils is a small .NET utility library for everyday C# collection and validation tasks. It provides collection interfaces and implementations, LINQ-style helpers, range and bounds extensions, list utilities, and caller-aware validation helpers.

## Features

- **Map types**: Use `IMap<TKey, TValue>` and `IReadOnlyMap<TKey, TValue>` for map operations, or `Map<TKey, TValue>` as a dictionary-backed implementation.
- **Default dictionaries**: `DefaultDictionary<TKey, TValue>` returns a configured value for missing keys without adding entries to the dictionary.
- **Enumerable helpers**: Iterate with `ForEach`, remove a specific item with `Except`, pair sequences with `PairWith`, and filter null values with `ExceptNulls`.
- **Collection and list helpers**: Remove multiple items, work with `Index` and `Range`, remove the final item, and find values in read-only lists.
- **Bounds helpers**: Check inclusive and exclusive numeric bounds with `IsWithin`, `IsWithinExclusiveMax`, and `IsWithinExclusive`.
- **Validation helpers**: Throw argument, range, and state exceptions with caller and expression details.

## Requirements

ZkUtils targets `.NET 11.0` and uses C# extension blocks.

## Examples

```csharp
using ZkUtils;
using ZkUtils.Collections;

// Map with explicit add/remove return values
IMap<string, int> counts = new Map<string, int>();
counts.Add("apples", 3);
counts.Remove("apples");

// Missing keys return a default value
var scores = new DefaultDictionary<string, int>(0);
int score = scores["missing"]; // 0

// Collection, sequence, and bounds helpers
numbers.ForEach(Console.WriteLine);
bool inRange = 5.IsWithin(1, 10);

// Validation with caller information
Validate.Argument(input is not null);
Validate.ArgumentRange(value.IsWithin(1, 100));
Validate.State(resource.IsReady);
```