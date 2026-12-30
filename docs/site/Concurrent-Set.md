---
layout: default
title: Concurrent Set
description: "A thread-safe set for .NET built on ConcurrentDictionary, with TryAdd, TryRemove, Contains, and custom equality comparers."
nav_order: 4
---

# Concurrent Set

`ConcurrentSet<T>` is a set that several threads can use at the same time without a lock. It is based on `ConcurrentDictionary`.

It implements `ICollection<T>`, not `ISet<T>`, so it has no union or intersection methods. For signatures, see the
[ConcurrentSet reference](reference/Concurrent-Set.html).

## Add and remove items

`TryAdd` and `TryRemove` return `false` when there is nothing to do:

```csharp
using Hyperbee.Collections;

var set = new ConcurrentSet<string>();

Console.WriteLine( set.TryAdd( "a" ) );      // True
Console.WriteLine( set.TryAdd( "a" ) );      // False
Console.WriteLine( set.Contains( "a" ) );    // True
Console.WriteLine( set.TryRemove( "a" ) );   // True
Console.WriteLine( set.TryRemove( "a" ) );   // False
Console.WriteLine( set.IsEmpty );            // True
```

`Add` does not throw when the item is already there. Items can't be `null`.

## Do something once for each item

Exactly one thread gets `true` for each item. Use that to process an item once, even when several threads find it:

```csharp
using Hyperbee.Collections;

var seen = new ConcurrentSet<int>();
var processed = 0;

Parallel.For( 0, 1000, i =>
{
    if ( seen.TryAdd( i % 10 ) )
        Interlocked.Increment( ref processed );
} );

Console.WriteLine( processed ); // 10
```

Don't call `Contains` and then `TryAdd` for this. Another thread can add the item between the two calls.

## Choose how items are compared

```csharp
using Hyperbee.Collections;

var set = new ConcurrentSet<string>( StringComparer.OrdinalIgnoreCase );
set.TryAdd( "Host" );

Console.WriteLine( set.Contains( "HOST" ) ); // True
```

## Start from a collection

Repeated items are added once:

```csharp
using Hyperbee.Collections;

var set = new ConcurrentSet<int>( [1, 2, 2, 3] );

Console.WriteLine( set.Count ); // 3
```

## Enumerate the items

You can enumerate the set while other threads change it. The order is not guaranteed. The items are the ones that were in the set when you
started.

```csharp
using Hyperbee.Collections;

var set = new ConcurrentSet<int>( [1, 2, 3] );

foreach ( var item in set )
    set.TryRemove( item );

Console.WriteLine( set.Count ); // 0
```
