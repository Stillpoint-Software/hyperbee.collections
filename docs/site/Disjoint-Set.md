---
layout: default
title: Disjoint Set
description: "Track which items belong to the same group with DisjointSet, a generic union-find structure for .NET. Useful for connected components."
nav_order: 6
---

# Disjoint Set

`DisjointSet<T>` tracks which items belong to the same group. You join groups, and ask whether two items are in the same one. It is also
called a [union-find](https://en.wikipedia.org/wiki/Disjoint-set_data_structure) structure. Use it for connected components, clustering, and
Kruskal's minimum spanning tree.

It is not thread-safe, not even for reading, because `Find` updates the structure. For signatures, see the
[DisjointSet reference](reference/Disjoint-Set.html).

## Join groups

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

## Find the representative of a group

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

## Add a whole group

Pass a collection to `TryAdd` to add its items as one group. If an item is already in the set, its group joins too:

```csharp
using Hyperbee.Collections;

var set = new DisjointSet<string>();
set.TryAdd( ["a", "b"] );
set.TryAdd( ["b", "c"] );

Console.WriteLine( set.AreConnected( "a", "c" ) ); // True
```

The return value only says whether a new item was added. Groups can be joined even when it is `false`.

## List the groups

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

## Find connected components in a graph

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

## React when groups join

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

## Choose how items are compared

```csharp
using Hyperbee.Collections;

var set = new DisjointSet<string>( StringComparer.OrdinalIgnoreCase );

Console.WriteLine( set.TryAdd( "A" ) ); // True
Console.WriteLine( set.TryAdd( "a" ) ); // False
```
