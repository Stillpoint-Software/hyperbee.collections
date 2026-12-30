---
layout: default
title: PooledArray Reference
description: "Signatures and rules for PooledArray: Add, Insert, Remove, Resize, Sort, CopyTo, AsSpan, Dispose, and exceptions."
parent: Reference
nav_order: 9
---

# PooledArray Reference

**Namespace:** `Hyperbee.Collections.ArrayPool`

Guide: [Pooled Array](../Pooled-Array.html)

## PooledArray&lt;T&gt;

```csharp
public class PooledArray<T> : IDisposable, IReadOnlyList<T>
```

After `Dispose`, every other member throws an `ObjectDisposedException`.

### Constructor

```csharp
public PooledArray( int initialCapacity = 16 );
```

Rents storage for at least `initialCapacity` items from `ArrayPool<T>.Shared`. A negative capacity throws an `ArgumentOutOfRangeException`.

### Count

```csharp
public int Count { get; }
```

The number of items, not the size of the rented storage.

### Indexer

```csharp
public T this[int index] { get; set; }
```

Getting an index outside the array throws an `ArgumentOutOfRangeException`. Setting an index of `Count` or more grows the array, so that `index`
is the last item. The items in between get the default value of `T`.

### Add and Insert

```csharp
public void Add( T item );
public void Insert( int index, T item );
```

`Insert` throws an `ArgumentOutOfRangeException` if `index` is negative or more than `Count`.

### Remove

```csharp
public void Remove( int index );
public void Remove( Func<T, bool> predicate );
public void Remove( Func<T, int, bool> predicate );
```

The first overload removes the item at an index, and throws an `ArgumentOutOfRangeException` for an index outside the array. The others remove
every item for which the predicate returns `true`.

The `int` that the third overload gets is not the old index of the item. It is the number of items kept so far, which is the index the item gets
if it stays.

### Resize

```csharp
public void Resize( int newSize );
```

Sets `Count`. A smaller size removes items from the end. With a larger one, the new items get the default value
of `T`. A negative size throws an `ArgumentOutOfRangeException`.

### Sort

```csharp
public void Sort( Comparison<T> comparison );
```

Sorts the items in place. Items that compare as equal can change their order.

### AsSpan and AsReadOnlySpan

```csharp
public Span<T> AsSpan();
public Span<T> AsSpan( int start, int count );

public ReadOnlySpan<T> AsReadOnlySpan();
public ReadOnlySpan<T> AsReadOnlySpan( int start, int count );
```

Return the items without copying them. If `count` is more than the items that are left after `start`, the span ends at the last item. A `start` that
is negative or more than `Count` throws an `ArgumentOutOfRangeException`.

A span is only valid until the array grows or is disposed.

### CopyTo

```csharp
public PooledArray<T> CopyTo( Func<T, bool> predicate );
```

Returns a new array with the items for which the predicate returns `true`. Dispose it too.

```csharp
public void CopyTo( PooledArray<T> destination, int sourceIndex, int destinationIndex, int count );
public void CopyTo( T[] destination, int sourceIndex, int destinationIndex, int count );
```

Copy a range. A pooled destination doesn't grow, so its `Count` must already be large enough. With an array as destination, a negative `count`
copies everything from `sourceIndex` to the end. A `count` of `0` does nothing.

| Exception | When |
|-----------|------|
| `ArgumentNullException` | `destination` is `null` |
| `ArgumentOutOfRangeException` | `sourceIndex` is outside the array |
| `ArgumentOutOfRangeException` | `count` is negative (pooled destination), or goes past the last item (array destination) |
| `ArgumentException` | `count` goes past the last item (pooled destination), or the destination is too small |

### GetEnumerator

```csharp
public IEnumerator<T> GetEnumerator();
```

Returns the items in order.

### Dispose

```csharp
public void Dispose();
```

Clears the storage and returns it to the pool. Calling it again does nothing.
