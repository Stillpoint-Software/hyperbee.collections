---
layout: default
title: Getting Started
description: "Install Hyperbee.Collections, find the right namespace, and choose the collection type that fits your problem."
nav_order: 2
---

# Getting Started

## Install

```bash
dotnet add package Hyperbee.Collections
```

The package targets `net11.0`, `net10.0`, and `netstandard2.1`. Projects on .NET 8 and .NET 9 get the `netstandard2.1` build.

## Namespaces

| Namespace | What is in it |
|-----------|---------------|
| `Hyperbee.Collections` | Every collection type except the pooled ones. |
| `Hyperbee.Collections.ArrayPool` | `PooledArray<T>` and `PooledStack<T>`. |
| `Hyperbee.Collections.Extensions` | [Extension methods](Extension-Methods.html), such as `Enter` for a `LinkedDictionary`. |

## Write your first example

This program keeps default settings in one layer, and masks one of them for a while:

```csharp
using Hyperbee.Collections;
using Hyperbee.Collections.Extensions;

var settings = new LinkedDictionary<string, string>();

settings.Push( "defaults", new Dictionary<string, string>
{
    ["host"] = "localhost",
    ["port"] = "5432"
} );

using ( settings.Enter( new Dictionary<string, string> { ["host"] = "prod-db" } ) )
{
    Console.WriteLine( settings["host"] ); // prod-db
    Console.WriteLine( settings["port"] ); // 5432
}

Console.WriteLine( settings["host"] ); // localhost
```

## Choose a type

| You want to | Use |
|-------------|-----|
| Find many phrases in a text at once | [`AhoCorasickTrie<TTag>`](AhoCorasick-Trie.html) |
| Share a set between threads | [`ConcurrentSet<T>`](Concurrent-Set.html) |
| Add and remove at both ends of a list | [`Deque<T>`](Deque.html) |
| Know whether two items belong to the same group | [`DisjointSet<T>`](Disjoint-Set.html) |
| Read dictionary values as properties | [`DynamicDictionary`](Dynamic-Dictionary-Base.html) |
| Mask values for a while, then restore them | [`LinkedDictionary<TKey, TValue>`](Linked-Dictionary.html) |
| Keep a dictionary in insertion order before .NET 9 | [`OrderedDictionary<TKey, TValue>`](Ordered-Dictionary.html) |
| Keep a set in insertion order | [`OrderedSet<T>`](Ordered-Set.html) |
| Build a temporary list without allocating an array | [`PooledArray<T>`](Pooled-Array.html) |
| Use a temporary stack without allocating an array | [`PooledStack<T>`](Pooled-Stack.html) |

## Thread safety

| Type | Can threads share it? |
|------|-----------------------|
| `ConcurrentSet<T>` | Yes. |
| `LinkedDictionary<TKey, TValue>` | Single calls are safe. All threads share the same layers, so a layer that one thread pushes masks values for every thread. |
| `AhoCorasickTrie<TTag>` | Yes, for searching, after the [first search has finished](AhoCorasick-Trie.html#search-from-several-threads). |
| All other types | No. Use a lock. |

## Next steps

- Read the guide for the type you chose. Each one shows how to do common tasks.
- Look up signatures and exceptions in the [reference](Reference.html).
