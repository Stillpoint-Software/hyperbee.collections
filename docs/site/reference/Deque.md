---
layout: default
title: Deque Reference
description: "Signatures and rules for Deque: AddFirst, AddLast, RemoveFirst, RemoveLast, ranges, indexers, capacity, and exceptions."
parent: Reference
nav_order: 3
---

# Deque Reference

**Namespace:** `Hyperbee.Collections`

Guide: [Deque](../Deque.html)

## Deque&lt;T&gt;

```csharp
public class Deque<T> : IList<T>
```

### Constructors

```csharp
public Deque();
public Deque( int capacity );
public Deque( IEnumerable<T> collection );
```

The default capacity is 16. A negative capacity throws an `ArgumentOutOfRangeException`.

### Properties

```csharp
public int Count { get; }
public bool IsEmpty { get; }
public int Capacity { get; set; }
public bool IsReadOnly { get; }
```

`Capacity` is how many items fit before the deque grows. A value that you set is rounded up to a power of two. A negative value throws an
`ArgumentOutOfRangeException`, and a value below `Count` throws an `InvalidOperationException`. `IsReadOnly` is always `false`.

### Read and set by index

```csharp
public T this[int index] { get; set; }

public T GetAt( int index );
public void SetAt( int index, T item );
```

The front is index `0`. `GetAt` and `SetAt` do the same as the indexer. An index outside the deque throws an
`IndexOutOfRangeException`.

### Add at an end

```csharp
public void AddFirst( T item );
public void AddLast( T item );
public void Add( T item );
```

`Add` does the same as `AddLast`.

### Remove at an end

```csharp
public T RemoveFirst();
public T RemoveLast();
```

Remove an item and return it. Both throw an `InvalidOperationException` if the deque is empty.

### Add a range

```csharp
public void AddRange( IEnumerable<T> collection );

public void AddRangeFirst( IEnumerable<T> collection );
public void AddRangeFirst( IEnumerable<T> collection, int fromIndex, int count );

public void AddRangeLast( IEnumerable<T> collection );
public void AddRangeLast( IEnumerable<T> collection, int fromIndex, int count );
```

Add items in the order of the collection. `AddRange` does the same as `AddRangeLast`. `fromIndex` and `count` select a part of the collection.

These methods enumerate the collection more than once.

### Insert

```csharp
public void Insert( int index, T item );

public void InsertRange( int index, IEnumerable<T> collection );
public void InsertRange( int index, IEnumerable<T> collection, int fromIndex, int count );
```

Insert before the item at `index`. Use `Count` to insert at the end.

| Exception | When |
|-----------|------|
| `IndexOutOfRangeException` | `index` is negative or more than `Count` |
| `ArgumentOutOfRangeException` | `fromIndex` is outside the collection |

If `count` is more than the items that are left in the collection, the rest is added.

### Remove

```csharp
public bool Remove( T item );
public void RemoveAt( int index );
public void RemoveRange( int index, int count );
```

`Remove` removes the first item that is equal, and returns `false` if there is none.

| Exception | When |
|-----------|------|
| `InvalidOperationException` | The deque is empty (`RemoveAt`, `RemoveRange`) |
| `IndexOutOfRangeException` | `index` is negative, or the range goes past the end |
| `ArgumentOutOfRangeException` | `count` is negative (`RemoveRange`) |

### Search

```csharp
public bool Contains( T item );
public int IndexOf( T item );
```

`IndexOf` returns `-1` if the item isn't found. Items are compared with `EqualityComparer<T>.Default`.

### Clear, CopyTo, and GetEnumerator

```csharp
public void Clear();
public void CopyTo( T[] array, int arrayIndex );
public IEnumerator<T> GetEnumerator();
```

`Clear` keeps the capacity. `CopyTo` throws an `ArgumentNullException` for a `null` array, an `ArgumentOutOfRangeException` for a negative
index, and an `ArgumentException` if the items don't fit. Enumeration goes from front to back. Don't change the deque while you enumerate it.
