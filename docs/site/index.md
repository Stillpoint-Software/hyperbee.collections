---
layout: default
title: Collection types for .NET
description: "Collection types for .NET: scoped dictionaries, a double-ended queue, multi-phrase text search, union-find, a concurrent set, and pooled arrays."
nav_order: 1
tableOfContents: false
hero:
  title: The collections .NET leaves out
  tagline: Scoped dictionaries, double-ended queues, multi-phrase search, union-find, and pooled arrays in one small package.
  image:
    alt: Hyperbee logo
    light: ../starlight/src/assets/hyperbee-light.svg
    dark: ../starlight/src/assets/hyperbee-dark.svg
  actions:
    - text: Get started
      link: Getting-Started.html
      icon: right-arrow
    - text: Open the reference
      link: Reference.html
      icon: open-book
      variant: secondary
    - text: View on GitHub
      link: https://github.com/Stillpoint-Software/hyperbee.collections
      icon: external
      variant: minimal
---

```bash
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

## What's included

| Type | What it does |
|------|--------------|
| [`AhoCorasickTrie<TTag>`](AhoCorasick-Trie.html) | Finds every occurrence of many phrases in a text, in one pass. |
| [`ConcurrentSet<T>`](Concurrent-Set.html) | A thread-safe set, based on `ConcurrentDictionary`. |
| [`Deque<T>`](Deque.html) | A [double-ended queue](https://en.wikipedia.org/wiki/Double-ended_queue) that implements `IList<T>`, so items can also be read by index. |
| [`DisjointSet<T>`](Disjoint-Set.html) | A [union-find](https://en.wikipedia.org/wiki/Disjoint-set_data_structure) structure that tracks which items belong to the same group. |
| [`DynamicDictionary`](Dynamic-Dictionary-Base.html) | A dictionary whose values can be read and written as dynamic properties. Derive from `DynamicDictionaryBase<TValue>` for one value type. |
| [`LinkedDictionary<TKey, TValue>`](Linked-Dictionary.html) | A stack of dictionaries. Push a scope to mask earlier values, and pop it to restore them. |
| [`OrderedDictionary<TKey, TValue>`](Ordered-Dictionary.html) | A dictionary that keeps insertion order. Only for projects that use the `netstandard2.1` build. |
| [`OrderedSet<T>`](Ordered-Set.html) | A set that keeps insertion order, based on `KeyedCollection`. |
| [`PooledArray<T>`](Pooled-Array.html) | A growable array that rents its storage from `ArrayPool`. |
| [`PooledStack<T>`](Pooled-Stack.html) | A stack that rents its storage from `ArrayPool`. |

`PooledArray<T>` and `PooledStack<T>` are in the `Hyperbee.Collections.ArrayPool` namespace. The other types are in `Hyperbee.Collections`.

There are also [extension methods](Extension-Methods.html) for common .NET types, such as `ParallelEachAsync` and `ToExpando`.

`OrderedDictionary<TKey, TValue>` is only in the `netstandard2.1` build. On .NET 10 and later, use the built-in type with the same name in
`System.Collections.Generic`. A .NET 9 project sees both types, so write the full namespace of the one you want.

## When to use it

**Use Hyperbee.Collections when:**

- You search text for many phrases at once and need to know which phrase matched, and where.
- You need scoped values that can be masked and restored, such as settings or variables.
- You need a double-ended queue, a union-find structure, or a concurrent set, which .NET does not include.

**Use something else when:**

- **You only need to know where the first of several phrases occurs.** Use [`SearchValues<string>`](https://learn.microsoft.com/dotnet/api/system.buffers.searchvalues) on .NET 9 or later.
- **You add at one end only.** Use the built-in `Queue<T>` or `Stack<T>`.
- **You need union or intersection on a set shared between threads.** Use a `HashSet<T>` with a lock. `ConcurrentSet<T>` does not implement `ISet<T>`.

## Credits

- Tom Jacques, for the original [deque implementation](https://github.com/tejacques/Deque).
- Peteris Nikiforovs, for the original [AhoCorasick implementation](https://github.com/pdonald/aho-corasick).
- [Starlight](https://starlight.astro.build/) for the documentation theme.
