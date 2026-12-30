---
layout: default
title: DisjointSet
description: "Track which items belong to the same group with DisjointSet, a generic union-find structure for .NET. Useful for connected components."
parent: Reference
nav_order: 4
---

# DisjointSet

`DisjointSet<T>` tracks which items belong to the same group. You join groups, and ask whether two items are in the same one. It is also
called a [union-find](https://en.wikipedia.org/wiki/Disjoint-set_data_structure) structure. Use it for connected components, clustering, and
Kruskal's minimum spanning tree.

It is not thread-safe, not even for reading, because `Find` updates the structure.

**Namespace:** `Hyperbee.Collections`

## Usage examples

### Join groups

Add each item first. It starts as a group of its own. Then join groups with `Union`:

```csharp
using Hyperbee.Collections;

var set = new DisjointSet<int>();
set.TryAdd( 1 );
set.TryAdd( 2 );
set.TryAdd( 3 );

set.Union( 1, 2 );

Console.WriteLine( set.AreConnected( 1, 2 ) ); // True
Console.WriteLine( set.AreConnected( 1, 3 ) ); // False
```

`Union`, `Find`, `FindGroup`, and `AreConnected` throw an `InvalidOperationException` for an item that you didn't add.

You can't remove an item or split a group. `Clear` removes everything.

### Find the representative of a group

Each group has one item that stands for it. Two items are in the same group when they have the same representative.

```csharp
using Hyperbee.Collections;

var set = new DisjointSet<string>();
set.TryAdd( "a" );
set.TryAdd( "b" );
set.TryAdd( "c" );

set.Union( "b", "a" );
set.Union( "c", "b" );

Console.WriteLine( set.Find( "a" ) ); // c
```

`Union( item1, item2 )` keeps the representative of the group of `item1`.

### Add a whole group

Pass a collection to `TryAdd` to add its items as one group. If an item is already in the set, its group joins too:

```csharp
using Hyperbee.Collections;

var set = new DisjointSet<string>();
set.TryAdd( ["a", "b"] );
set.TryAdd( ["b", "c"] );

Console.WriteLine( set.AreConnected( "a", "c" ) ); // True
```

The return value only says whether a new item was added. Groups can be joined even when it is `false`.

### List the groups

`FindGroup` returns the members of one group. It checks every item in the set. To list all groups, group the items by their representative
instead:

```csharp
using Hyperbee.Collections;

var set = new DisjointSet<int>();

foreach ( var item in Enumerable.Range( 1, 5 ) )
    set.TryAdd( item );

set.Union( 1, 2 );
set.Union( 4, 5 );

Console.WriteLine( string.Join( ", ", set.FindGroup( 1 ) ) ); // 1, 2

foreach ( var group in set.Keys.ToList().GroupBy( set.Find ) )
    Console.WriteLine( $"group {group.Key}: {string.Join( ", ", group )}" );

// Output:
// group 1: 1, 2
// group 3: 3
// group 4: 4, 5
```

### Find connected components in a graph

```csharp
using Hyperbee.Collections;

var edges = new[] { ("a", "b"), ("b", "c"), ("x", "y") };
var set = new DisjointSet<string>();

foreach ( var (from, to) in edges )
{
    set.TryAdd( from );
    set.TryAdd( to );
    set.Union( from, to );
}

Console.WriteLine( set.AreConnected( "a", "c" ) ); // True
Console.WriteLine( set.AreConnected( "a", "x" ) ); // False
```

`Union` returns `false` when both items were already in the same group. In a graph, that means the edge closes a cycle.

### React when groups join

Pass a delegate to keep data for each group up to date. It gets the representative that stays and the one that is no longer used:

```csharp
using Hyperbee.Collections;

var sizes = new Dictionary<string, int> { ["x"] = 1, ["y"] = 1 };

var set = new DisjointSet<string>( ( representative, retired ) =>
{
    sizes[representative] += sizes[retired];
    sizes.Remove( retired );
} );

set.TryAdd( "x" );
set.TryAdd( "y" );
set.Union( "x", "y" );

Console.WriteLine( sizes["x"] ); // 2
```

### Choose how items are compared

```csharp
using Hyperbee.Collections;

var set = new DisjointSet<string>( StringComparer.OrdinalIgnoreCase );

Console.WriteLine( set.TryAdd( "A" ) ); // True
Console.WriteLine( set.TryAdd( "a" ) ); // False
```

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
