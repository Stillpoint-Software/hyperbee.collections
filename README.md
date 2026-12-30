# Hyperbee.Collections

`Hyperbee.Collections` adds collection types that .NET does not include, such as a scoped dictionary, a double-ended queue,
multi-phrase text search, and union-find.

```
dotnet add package Hyperbee.Collections
```

```csharp
using Hyperbee.Collections;

var trie = new AhoCorasickTrie<string>( ignoreCase: true );
trie.Add( "error", "alert" );
trie.Add( "timeout", "network" );

foreach ( var match in trie.Find( "Error: connection timeout" ) )
    Console.WriteLine( $"{match.Tag} at {match.Index}" );

// alert at 0
// network at 18
```

Targets `net11.0`, `net10.0`, and `netstandard2.1`. MIT licensed. [Get started](https://stillpoint-software.github.io/hyperbee.collections/Getting-Started.html), or open the
[reference](https://stillpoint-software.github.io/hyperbee.collections/Reference.html).

## When to use it

**Use Hyperbee.Collections when:**

- You search text for many phrases at once and need to know which phrase matched, and where.
- You need scoped values that can be masked and restored, such as settings or variables.
- You need a double-ended queue, a union-find structure, or a concurrent set, which .NET does not include.

**Use something else when:**

- **You only need to know where the first of several phrases occurs.** Use [`SearchValues<string>`](https://learn.microsoft.com/dotnet/api/system.buffers.searchvalues) on .NET 9 or later.
- **You add at one end only.** Use the built-in `Queue<T>` or `Stack<T>`.
- **You need union or intersection on a set shared between threads.** Use a `HashSet<T>` with a lock. `ConcurrentSet<T>` does not implement `ISet<T>`.

## What is included

| Type | What it does |
|------|--------------|
| [`AhoCorasickTrie<TTag>`](https://stillpoint-software.github.io/hyperbee.collections/AhoCorasick-Trie.html) | Finds every occurrence of many phrases in a text, in one pass. |
| [`ConcurrentSet<T>`](https://stillpoint-software.github.io/hyperbee.collections/Concurrent-Set.html) | A thread-safe set, based on `ConcurrentDictionary`. |
| [`Deque<T>`](https://stillpoint-software.github.io/hyperbee.collections/Deque.html) | A [double-ended queue](https://en.wikipedia.org/wiki/Double-ended_queue) that implements `IList<T>`, so items can also be read by index. |
| [`DisjointSet<T>`](https://stillpoint-software.github.io/hyperbee.collections/Disjoint-Set.html) | A [union-find](https://en.wikipedia.org/wiki/Disjoint-set_data_structure) structure that tracks which items belong to the same group. |
| [`DynamicDictionary`](https://stillpoint-software.github.io/hyperbee.collections/Dynamic-Dictionary-Base.html) | A dictionary whose values can be read and written as dynamic properties. Derive from `DynamicDictionaryBase<TValue>` for one value type. |
| [`LinkedDictionary<TKey, TValue>`](https://stillpoint-software.github.io/hyperbee.collections/Linked-Dictionary.html) | A stack of dictionaries. Push a scope to mask earlier values, and pop it to restore them. |
| [`OrderedDictionary<TKey, TValue>`](https://stillpoint-software.github.io/hyperbee.collections/Ordered-Dictionary.html) | A dictionary that keeps insertion order. Only for projects that use the `netstandard2.1` build. |
| [`OrderedSet<T>`](https://stillpoint-software.github.io/hyperbee.collections/Ordered-Set.html) | A set that keeps insertion order, based on `KeyedCollection`. |
| [`PooledArray<T>`](https://stillpoint-software.github.io/hyperbee.collections/Pooled-Array.html) | A growable array that rents its storage from `ArrayPool`. |
| [`PooledStack<T>`](https://stillpoint-software.github.io/hyperbee.collections/Pooled-Stack.html) | A stack that rents its storage from `ArrayPool`. |

`PooledArray<T>` and `PooledStack<T>` are in the `Hyperbee.Collections.ArrayPool` namespace. The other types are in `Hyperbee.Collections`.

There are also [extension methods](https://stillpoint-software.github.io/hyperbee.collections/Extension-Methods.html) for common .NET types, such as
`ParallelEachAsync` and `ToExpando`.

`OrderedDictionary<TKey, TValue>` is only in the `netstandard2.1` build. On .NET 10 and later, use the built-in type with the same name in
`System.Collections.Generic`. A .NET 9 project sees both types, so write the full namespace of the one you want.

## Examples

### ConcurrentSet

```csharp
var set = new ConcurrentSet<int>();
set.TryAdd(1);
Console.WriteLine(set.Contains(1)); // True
set.TryRemove(1);
```

### Deque

```csharp
var deque = new Deque<int>();
deque.AddFirst(1);
deque.AddLast(2);

Console.WriteLine(deque.RemoveFirst()); // 1
```

### DisjointSet

```csharp
var set = new DisjointSet<int>();

// Add elements to the set
set.TryAdd(1);
set.TryAdd(2);
set.TryAdd(3);

// Union two elements
set.Union(1, 2);

// Find the representative of a group
Console.WriteLine(set.Find(1)); // Outputs: 1
Console.WriteLine(set.Find(2)); // Outputs: 1 (same group as 1)

// Check if two elements are in the same group
Console.WriteLine(set.AreConnected(1, 2)); // Outputs: True
```

### DynamicDictionary

```csharp
dynamic dict = new DynamicDictionary();
dict.Name = "Hyperbee";
Console.WriteLine(dict.Name); // Hyperbee
```

### LinkedDictionary

```csharp
var linked = new LinkedDictionary<string, string>();

// push an initial set of keys
linked.Push( new Dictionary<string, string>
{
    ["first"] = "default_first",
    ["last"] = "default_last",
    ["suffix"] = "",
} );

linked.Push( new Dictionary<string, string>
{
    ["first"] = "Tim",            // new scope masks original values
    ["last"] = "Jones",           // new scope masks original values
    ["address"] = "123 Main St."  // New key
} );

Console.WriteLine( linked["first"] ); // Tim

linked.Pop();

Console.WriteLine( linked["first"] ); // default_first
```

### OrderedSet

```csharp
var orderedSet = new OrderedSet<string> { "b", "a", "c" };
Console.WriteLine(orderedSet[0]); // b
```

### PooledArray and PooledStack

Both types rent their storage from `ArrayPool`. Dispose them to return the array to the pool.

```csharp
using (var pooledArray = new PooledArray<int>(10))
{
    pooledArray.Add(42);
    Console.WriteLine(pooledArray[0]); // 42
}

using (var stack = new PooledStack<int>())
{
    stack.Push(42);
    Console.WriteLine(stack.Pop()); // 42
}
```

## Target frameworks

`net11.0`, `net10.0`, `netstandard2.1`.

`net8.0` and `net9.0` both reached end of support on 2026-11-10 and are no longer built
directly. `netstandard2.1` takes their place, so a `net8.0` or `net9.0` project resolves
that asset and keeps working. Building this repository requires the .NET 11 SDK; the
older targeting packs come from NuGet, so one SDK covers every target.

## Credits

Special thanks to:

- Tom Jacques - for the original [deque implementation](https://github.com/tejacques/Deque).
- Peteris Nikiforovs - for the original [AhoCorasick implementation](https://github.com/pdonald/aho-corasick).
- [Starlight](https://starlight.astro.build/) for the documentation theme.

## Contributing

We welcome contributions! Please see our [Contributing Guide](https://github.com/Stillpoint-Software/.github/blob/main/.github/CONTRIBUTING.md) 
for more details.

## Status

| Branch     | Action                                                                                                                                                                                                                      |
|------------|-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `main`     | [![Build status](https://github.com/Stillpoint-Software/Hyperbee.Collections/actions/workflows/manage_package.yml/badge.svg?event=release)](https://github.com/Stillpoint-Software/Hyperbee.Collections/actions/workflows/manage_package.yml)                 |

## Benchmarks

See [Benchmarks](https://github.com/Stillpoint-Software/Hyperbee.Collections/blob/main/test/Hyperbee.Collections.Benchmark/benchmark/results/Hyperbee.Collections.Benchmark.CollectionsBenchmark-report-github.md)
