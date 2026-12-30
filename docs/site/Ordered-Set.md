---
layout: default
title: OrderedSet
description: "A set for .NET that keeps the order items were added and lets you read them by index."
parent: Reference
nav_order: 8
---

# OrderedSet

`OrderedSet<T>` holds each item once and keeps the order in which you added them. You can also read items by index. It derives from
`KeyedCollection<T, T>`.

It is not thread-safe.

**Namespace:** `Hyperbee.Collections`

## Usage examples

### Add items

```csharp
using Hyperbee.Collections;

var set = new OrderedSet<string> { "b", "a", "c" };

Console.WriteLine( string.Join( ", ", set ) ); // b, a, c
Console.WriteLine( set.Contains( "a" ) );      // True
```

Unlike `HashSet<T>`, `Add` throws an `ArgumentException` when the item is already there. Check first if that can happen:

```csharp
using Hyperbee.Collections;

var set = new OrderedSet<string>();

foreach ( var word in "to be or not to be".Split( ' ' ) )
{
    if ( !set.Contains( word ) )
        set.Add( word );
}

Console.WriteLine( string.Join( " ", set ) ); // to be or not
```

### Use the index

```csharp
using Hyperbee.Collections;

var set = new OrderedSet<int> { 30, 10, 20 };
set.Insert( 0, 40 );
set.RemoveAt( 1 );

Console.WriteLine( string.Join( ", ", set ) ); // 40, 10, 20
Console.WriteLine( set.IndexOf( 20 ) );        // 2
```

`Contains` stays fast in a large set. `IndexOf`, `Insert`, and `Remove` take longer as the set grows.

### Read a set of int by index

For `OrderedSet<int>`, `set[1]` means the item that equals `1`, not the second item. Cast to `IList<int>` to read by index:

```csharp
using Hyperbee.Collections;

var set = new OrderedSet<int> { 30, 1, 20 };

Console.WriteLine( set[1] );                   // 1
Console.WriteLine( ( (IList<int>) set )[2] );  // 20
```

Other item types don't have this problem. `set[1]` on an `OrderedSet<string>` is the second item.

### Compare items your own way

`OrderedSet<T>` always uses the default comparer. For another one, derive from `KeyedCollection<T, T>` yourself:

```csharp
using System.Collections.ObjectModel;

var set = new IgnoreCaseSet { "Host" };

Console.WriteLine( set.Contains( "HOST" ) ); // True

class IgnoreCaseSet() : KeyedCollection<string, string>( StringComparer.OrdinalIgnoreCase )
{
    protected override string GetKeyForItem( string item ) => item;
}
```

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
