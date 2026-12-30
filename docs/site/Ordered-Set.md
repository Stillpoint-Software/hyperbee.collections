---
layout: default
title: Ordered Set
description: "A set for .NET that keeps the order items were added and lets you read them by index."
nav_order: 10
---

# Ordered Set

`OrderedSet<T>` holds each item once and keeps the order in which you added them. You can also read items by index. It derives from
`KeyedCollection<T, T>`.

It is not thread-safe. For signatures, see the [OrderedSet reference](reference/Ordered-Set.html).

## Add items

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

## Use the index

```csharp
using Hyperbee.Collections;

var set = new OrderedSet<int> { 30, 10, 20 };
set.Insert( 0, 40 );
set.RemoveAt( 1 );

Console.WriteLine( string.Join( ", ", set ) ); // 40, 10, 20
Console.WriteLine( set.IndexOf( 20 ) );        // 2
```

`Contains` stays fast in a large set. `IndexOf`, `Insert`, and `Remove` take longer as the set grows.

## Read a set of int by index

For `OrderedSet<int>`, `set[1]` means the item that equals `1`, not the second item. Cast to `IList<int>` to read by index:

```csharp
using Hyperbee.Collections;

var set = new OrderedSet<int> { 30, 1, 20 };

Console.WriteLine( set[1] );                   // 1
Console.WriteLine( ( (IList<int>) set )[2] );  // 20
```

Other item types don't have this problem. `set[1]` on an `OrderedSet<string>` is the second item.

## Compare items your own way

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
