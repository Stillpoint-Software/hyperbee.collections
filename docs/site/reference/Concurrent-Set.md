---
layout: default
title: ConcurrentSet Reference
description: "Signatures and rules for ConcurrentSet: constructors, Add, TryAdd, Remove, TryRemove, Contains, CopyTo, and Count."
parent: Reference
nav_order: 2
---

# ConcurrentSet Reference

**Namespace:** `Hyperbee.Collections`

Guide: [Concurrent Set](../Concurrent-Set.html)

## ConcurrentSet&lt;T&gt;

```csharp
public class ConcurrentSet<T> : IConcurrentSet<T>
```

All members are thread-safe. Items can't be `null`.

### Constructors

```csharp
public ConcurrentSet();
public ConcurrentSet( IEnumerable<T> collection );
public ConcurrentSet( IEqualityComparer<T> comparer );
public ConcurrentSet( IEnumerable<T> collection, IEqualityComparer<T> comparer );
```

A `null` collection or comparer throws an `ArgumentNullException`.

### Properties

```csharp
public int Count { get; }
public bool IsEmpty { get; }
public bool IsReadOnly { get; }
```

`Count` locks the whole set for a moment. To check for an empty set, use `IsEmpty`. `IsReadOnly` is always `false`.

### Add and TryAdd

```csharp
public void Add( T item );
public bool TryAdd( T item );
```

Add an item. `TryAdd` returns `false` if the set already contains it. `Add` does nothing in that case, and doesn't throw.

### Remove and TryRemove

```csharp
public bool Remove( T item );
public bool TryRemove( T item );
```

Remove an item. Both return `false` if the set doesn't contain it.

### Contains

```csharp
public bool Contains( T item );
```

Returns `false` for `null`.

### Clear

```csharp
public void Clear();
```

Removes all items.

### CopyTo

```csharp
public void CopyTo( T[] array, int arrayIndex );
```

Copies the items into `array`, starting at `arrayIndex`. The order is not guaranteed.

| Exception | When |
|-----------|------|
| `ArgumentNullException` | `array` is `null` |
| `ArgumentOutOfRangeException` | `arrayIndex` is negative or past the end of the array |
| `ArgumentException` | The items don't fit |

### GetEnumerator

```csharp
public IEnumerator<T> GetEnumerator();
```

Enumerates a copy of the items, made when the enumeration starts. The order is not guaranteed.

## IConcurrentSet&lt;T&gt;

```csharp
public interface IConcurrentSet<T> : ICollection<T>
{
    bool IsEmpty { get; }
    bool TryAdd( T item );
    bool TryRemove( T item );
}
```
