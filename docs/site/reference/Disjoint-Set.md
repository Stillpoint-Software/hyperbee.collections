---
layout: default
title: DisjointSet Reference
description: "Signatures and rules for DisjointSet: TryAdd, Union, Find, FindGroup, AreConnected, and the union callback."
parent: Reference
nav_order: 4
---

# DisjointSet Reference

**Namespace:** `Hyperbee.Collections`

Guide: [Disjoint Set](../Disjoint-Set.html)

## DisjointSet&lt;T&gt;

```csharp
public class DisjointSet<T> : IDisjointSet<T>
```

Items can't be `null`.

### Constructors

```csharp
public DisjointSet( IEqualityComparer<T> comparer = null );
public DisjointSet( OnDisjointUnion onDisjointUnion, IEqualityComparer<T> comparer = null );
```

Without a comparer, the set uses `EqualityComparer<T>.Default`.

### OnDisjointUnion

```csharp
public delegate void OnDisjointUnion( T representative, T retired );
```

Called after two groups were joined. `representative` stands for the joined group. `retired` stood for the group that was merged into it. It is
not called for new items that `TryAdd( IEnumerable<T> )` adds to a group.

### Properties

```csharp
public int Count { get; }
public IEnumerable<T> Keys { get; }
```

`Count` is the number of items, not the number of groups. `Keys` returns all items.

### TryAdd

```csharp
public bool TryAdd( T item );
public bool TryAdd( IEnumerable<T> items );
```

The first overload adds an item as a group of its own. It returns `false` if the item is already in the set.

The second overload puts all items in one group. If some are already in the set, their groups are joined. It returns `true` if at least one item
was new. For a `null` or empty collection it returns `false`.

### Union

```csharp
public bool Union( T item1, T item2 );
```

Joins the groups of two items. The representative of the group of `item1` stays. Returns `false` if they were already in the same group.

### Find

```csharp
public T Find( T item );
```

Returns the representative of the group of an item. It also shortens the path to the representative, which makes later calls faster.

### FindGroup

```csharp
public IEnumerable<T> FindGroup( T item );
```

Returns all items in the same group, including the item itself. It checks every item in the set, each time you enumerate the result.

### AreConnected

```csharp
public bool AreConnected( T item1, T item2 );
```

Returns `true` if both items are in the same group.

### Clear and GetEnumerator

```csharp
public void Clear();
public IEnumerator<T> GetEnumerator();
```

`Clear` removes all items and groups. Enumerating the set returns all items.

### Exceptions

| Exception | When |
|-----------|------|
| `InvalidOperationException` | `Find`, `FindGroup`, `Union`, or `AreConnected` gets an item that isn't in the set |
| `ArgumentNullException` | An item is `null` |

## IDisjointSet&lt;T&gt;

```csharp
public interface IDisjointSet<T> : IReadOnlyCollection<T>
{
    IEnumerable<T> Keys { get; }

    bool AreConnected( T item1, T item2 );
    void Clear();
    bool TryAdd( T item );
    bool TryAdd( IEnumerable<T> items );
    T Find( T item );
    IEnumerable<T> FindGroup( T item );
    bool Union( T item1, T item2 );
}
```
