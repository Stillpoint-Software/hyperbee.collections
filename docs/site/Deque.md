---
layout: default
title: Deque
description: "A double-ended queue for .NET that adds and removes items at both ends and implements IList, so items can also be read by index."
nav_order: 5
---

# Deque

`Deque<T>` is a [double-ended queue](https://en.wikipedia.org/wiki/Double-ended_queue): a list where adding and removing at either end is
fast. It implements `IList<T>`, so you can also read and change items by index.

It is not thread-safe. For signatures, see the [Deque reference](reference/Deque.html).

## Add and remove at both ends

```csharp
using Hyperbee.Collections;

var deque = new Deque<string>();
deque.AddLast( "b" );
deque.AddLast( "c" );
deque.AddFirst( "a" );

Console.WriteLine( string.Join( ", ", deque ) ); // a, b, c
Console.WriteLine( deque.RemoveFirst() );        // a
Console.WriteLine( deque.RemoveLast() );         // c
Console.WriteLine( deque.Count );                // 1
```

`RemoveFirst` and `RemoveLast` throw an `InvalidOperationException` when the deque is empty. Check `IsEmpty` first.

## Look at the ends without removing them

There is no peek method. Read the first and last index:

```csharp
using Hyperbee.Collections;

var deque = new Deque<int>( [1, 2, 3] );

if ( !deque.IsEmpty )
{
    Console.WriteLine( deque[0] );  // 1
    Console.WriteLine( deque[^1] ); // 3
}
```

Check `IsEmpty` before you use `deque[^1]`. On an empty deque it is the index `-1`, which is not checked.

## Use it as a queue or a stack

| You want | Add with | Remove with |
|----------|----------|-------------|
| A queue (first in, first out) | `AddLast` | `RemoveFirst` |
| A stack (last in, first out) | `AddLast` | `RemoveLast` |

If you only need one of these, use the built-in `Queue<T>` or `Stack<T>`.

## Keep the last few items

```csharp
using Hyperbee.Collections;

var recent = new Deque<int>();

for ( var i = 1; i <= 10; i++ )
{
    if ( recent.Count == 3 )
        recent.RemoveFirst();

    recent.AddLast( i );
}

Console.WriteLine( string.Join( ", ", recent ) ); // 8, 9, 10
```

## Add several items

`AddRangeFirst` and `AddRangeLast` both keep the order of the items you pass:

```csharp
using Hyperbee.Collections;

var deque = new Deque<int>( [3, 4] );
deque.AddRangeFirst( [1, 2] );
deque.AddRangeLast( [5, 6] );

Console.WriteLine( string.Join( ", ", deque ) ); // 1, 2, 3, 4, 5, 6
```

These methods read the collection more than once. Pass a list or an array, not a query that is expensive to run.

## Change items in the middle

```csharp
using Hyperbee.Collections;

var deque = new Deque<string>( ["a", "b", "d"] );
deque.Insert( 2, "c" );
deque[0] = "A";

Console.WriteLine( string.Join( ", ", deque ) ); // A, b, c, d
```

`Insert`, `InsertRange`, `RemoveAt`, and `RemoveRange` move the items on the shorter side of the change, so they take longer in a large deque
than changes at the ends.

## Set the capacity

The deque grows when it is full. If you know how many items you will add, set the capacity to avoid copying. It is rounded up to a power of
two.

```csharp
using Hyperbee.Collections;

var deque = new Deque<int>( 1000 );

Console.WriteLine( deque.Capacity ); // 1024
```
