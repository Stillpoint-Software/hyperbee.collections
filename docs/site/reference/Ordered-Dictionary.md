---
layout: default
title: OrderedDictionary Reference
description: "Signatures and rules for the netstandard2.1 OrderedDictionary: indexers, Insert, IndexOfKey, RemoveAt, and exceptions."
parent: Reference
nav_order: 7
---

# OrderedDictionary Reference

**Namespace:** `Hyperbee.Collections`

Guide: [Ordered Dictionary](../Ordered-Dictionary.html)

These types are only in the `netstandard2.1` build. On .NET 9 and later, use the built-in
[`System.Collections.Generic.OrderedDictionary<TKey, TValue>`](https://learn.microsoft.com/dotnet/api/system.collections.generic.ordereddictionary-2).

## OrderedDictionary&lt;TKey, TValue&gt;

```csharp
public class OrderedDictionary<TKey, TValue> : IOrderedDictionary<TKey, TValue>
```

### Constructors

```csharp
public OrderedDictionary();
public OrderedDictionary( int capacity );
public OrderedDictionary( IEqualityComparer<TKey> comparer );
public OrderedDictionary( int capacity, IEqualityComparer<TKey> comparer );
```

A negative capacity throws an `ArgumentOutOfRangeException`. A `null` comparer means the default one.

### Properties

```csharp
public int Count { get; }
public bool IsReadOnly { get; }
public ICollection<TKey> Keys { get; }
public ICollection<TValue> Values { get; }
```

The order of `Keys` and `Values` is not guaranteed. `IsReadOnly` is always `false`.

### Indexers

```csharp
public TValue this[TKey key] { get; set; }
public TValue this[int index] { get; set; }
```

By key: getting a key that doesn't exist throws a `KeyNotFoundException`. Setting one adds it at the end. Setting a key that exists keeps its
place.

By index: gets or sets the value at a position, and keeps the key. An index outside the dictionary throws an `ArgumentOutOfRangeException`.

When `TKey` is `int`, `dictionary[1]` uses the second one. Cast to `IDictionary<int, TValue>` to use the key.

### Add and Insert

```csharp
public void Add( TKey key, TValue value );
public void Insert( int index, TKey key, TValue value );
```

`Add` adds at the end. `Insert` adds before `index`. Both throw an `ArgumentException` if the key exists. `Insert` throws an
`ArgumentOutOfRangeException` if `index` is negative or more than `Count`.

### Remove, RemoveAt, and Clear

```csharp
public bool Remove( TKey key );
public void RemoveAt( int index );
public void Clear();
```

`Remove` returns `false` if the key doesn't exist. `RemoveAt` throws an `ArgumentOutOfRangeException` for an index outside the dictionary.

### Search

```csharp
public bool ContainsKey( TKey key );
public bool TryGetValue( TKey key, out TValue value );
public int IndexOfKey( TKey key );
```

`IndexOfKey` returns `-1` if the key doesn't exist. It checks the keys one by one.

### Enumerate

Enumerating the dictionary returns the items in order.

## IOrderedDictionary&lt;TKey, TValue&gt;

```csharp
public interface IOrderedDictionary<TKey, TValue> : IDictionary<TKey, TValue>
{
    TValue this[int index] { get; set; }

    void Insert( int index, TKey key, TValue value );
    int IndexOfKey( TKey key );
    void RemoveAt( int index );
}
```
