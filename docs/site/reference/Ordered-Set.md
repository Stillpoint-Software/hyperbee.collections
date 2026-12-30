---
layout: default
title: OrderedSet Reference
description: "Signatures and rules for OrderedSet: Add, Insert, Remove, TryGetValue, the two indexers, and exceptions."
parent: Reference
nav_order: 8
---

# OrderedSet Reference

**Namespace:** `Hyperbee.Collections`

Guide: [Ordered Set](../Ordered-Set.html)

## OrderedSet&lt;T&gt;

```csharp
public class OrderedSet<T> : KeyedCollection<T, T>, IOrderedSet<T>
```

The item is its own key. Most members come from
[`KeyedCollection<TKey, TItem>`](https://learn.microsoft.com/dotnet/api/system.collections.objectmodel.keyedcollection-2) and `Collection<T>`.

### Constructor

```csharp
public OrderedSet();
```

Creates an empty set that uses the default comparer. No other constructor exists.

### Properties

| Property | Description |
|----------|-------------|
| `Count` | The number of items. |
| `Comparer` | The comparer for items. Always the default one. |

### Indexers

| Indexer | Description |
|---------|-------------|
| `T this[int index] { get; set; }` | Gets or replaces the item at a position. Throws an `ArgumentOutOfRangeException` for an index outside the set. |
| `T this[T key] { get; }` | Gets the stored item that equals `key`. Throws a `KeyNotFoundException` if there is none. |

For `OrderedSet<int>`, `set[1]` uses the second one. Cast to `IList<int>` to read by position.

### Methods

| Method | Description |
|--------|-------------|
| `void Add( T item )` | Adds an item at the end. |
| `void Insert( int index, T item )` | Inserts an item before `index`. |
| `bool Contains( T item )` | Checks whether the set has an item. |
| `bool TryGetValue( T key, out T item )` | Gets the stored item that equals `key`. |
| `int IndexOf( T item )` | Returns the position of an item, or `-1`. |
| `bool Remove( T item )` | Removes an item. Returns `false` if it isn't in the set. |
| `void RemoveAt( int index )` | Removes the item at a position. |
| `void Clear()` | Removes all items. |
| `void CopyTo( T[] array, int index )` | Copies the items to an array, in order. |

`Add`, `Insert`, and setting an item by position throw an `ArgumentException` if the item is already in the set.

### GetKeyForItem

```csharp
protected override T GetKeyForItem( T item );
```

Returns the item. `KeyedCollection` calls it to get the key.

## IOrderedSet&lt;T&gt;

```csharp
public interface IOrderedSet<T> : IList<T>
{
    bool TryGetValue( T key, out T item );
    IEqualityComparer<T> Comparer { get; }
    T this[T key] { get; }
}
```

It extends `IList<T>`, not `ISet<T>`, so there are no union or intersection methods.
